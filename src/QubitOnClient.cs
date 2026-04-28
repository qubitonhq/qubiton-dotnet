using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Qubiton.Sdk.Models;

namespace Qubiton.Sdk
{
    /// <summary>
    /// Default <see cref="IQubitOnClient"/> implementation. Thread-safe, owns or borrows an
    /// <see cref="HttpClient"/>, automatically retries transient failures (408/429/5xx) with
    /// exponential backoff + jitter, and refreshes OAuth tokens on demand.
    /// </summary>
    public sealed class QubitOnClient : IQubitOnClient, IDisposable
#if NET6_0_OR_GREATER
        , IAsyncDisposable
#endif
    {
        private const string DefaultBaseUrl = "https://api.qubiton.com";
        private const int RequestedByClientMaxLength = 350;
        private static readonly TimeSpan MaxBackoffCap = TimeSpan.FromSeconds(30);

        // Shared static options.
        // NumberHandling = AllowReadingFromString ONLY: read tolerance lets us parse the API's
        // CustomLongToStringJsonConverter output (longs arrive as strings) while we continue to
        // serialize numbers as numbers on the wire. WriteAsString MUST NOT be added — the server
        // does not enable AllowReadingFromString globally, so sending an int field as a quoted
        // string ("50") triggers a 400 model-binding failure on every numeric body.
        // DictionaryKeyPolicy is set for parity but is effectively write-only — System.Text.Json
        // does not apply DictionaryKeyPolicy when DESERIALIZING dictionary keys.
        internal static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
        };

        private static readonly string SdkVersion = ResolveAssemblyVersion();
        private static readonly string DefaultUserAgent = "qubiton-dotnet-sdk/" + SdkVersion;

        private readonly QubitOnClientOptions _options;
        private readonly HttpClient _http;
        private readonly bool _ownsHttp;
        private readonly OAuth2TokenManager? _oauth;
        private readonly string _baseUrl;
        private readonly string _userAgent;
        private readonly ProductInfoHeaderValue _userAgentHeader;
        private readonly string _requestedByClient;
        private readonly string? _idempotencyKey;
        private readonly bool _generateIdempotencyKeyPerRequest;
        private readonly int _maxAttempts;
        private readonly TimeSpan _maxBackoff;
        private readonly TimeSpan _requestTimeout;

#if NET6_0_OR_GREATER
        // Use Random.Shared on net6+ — it's allocation-free and thread-safe, eliminating the
        // ThreadStatic dance below.
#else
        // Per-thread RNG for jitter on netstandard2.0 where Random.Shared is unavailable.
        [ThreadStatic] private static Random? _rng;
        private static Random Rng => _rng ??= new Random(unchecked(Environment.TickCount * 31 + Thread.CurrentThread.ManagedThreadId));
#endif

        private int _disposed; // 0 = live, 1 = disposed

        /// <summary>Construct a client owning a freshly-built <see cref="HttpClient"/>.</summary>
        /// <param name="options">Client options. Required.</param>
        public QubitOnClient(QubitOnClientOptions options) : this(options, null) { }

        /// <summary>
        /// Construct a client. When <paramref name="httpClient"/> is null the SDK creates and
        /// owns an HttpClient with sane defaults (pooled connections, 2-min idle lifetime, 100 max
        /// per server). When provided, the SDK uses it as-is and does NOT mutate its global properties.
        /// </summary>
        public QubitOnClient(QubitOnClientOptions options, HttpClient? httpClient)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            ValidateOptions(_options);

            _baseUrl = (string.IsNullOrWhiteSpace(_options.BaseUrl) ? DefaultBaseUrl : _options.BaseUrl!).TrimEnd('/');
            _userAgent = DefaultUserAgent;
            _userAgentHeader = ProductInfoHeaderValue.Parse(_userAgent);
            // Truncate caller-supplied RequestedByClient to the server's MaxLength=350 — sending
            // longer values triggers a model-validation 400 instead of a useful error.
            var rbc = string.IsNullOrWhiteSpace(_options.RequestedByClient) ? _userAgent : _options.RequestedByClient!;
            _requestedByClient = rbc.Length > RequestedByClientMaxLength ? rbc.Substring(0, RequestedByClientMaxLength) : rbc;
            _idempotencyKey = string.IsNullOrWhiteSpace(_options.IdempotencyKey) ? null : _options.IdempotencyKey;
            _generateIdempotencyKeyPerRequest = _options.GenerateIdempotencyKeyPerRequest;
            _maxAttempts = _options.MaxRetries < 1 ? 1 : _options.MaxRetries;
            // Clamp MaxBackoff so callers can't bypass the 30s cap.
            var requestedMax = _options.MaxBackoff > TimeSpan.Zero ? _options.MaxBackoff : MaxBackoffCap;
            _maxBackoff = requestedMax > MaxBackoffCap ? MaxBackoffCap : requestedMax;
            _requestTimeout = _options.Timeout > TimeSpan.Zero ? _options.Timeout : TimeSpan.FromSeconds(30);

            if (httpClient is null)
            {
                _http = BuildOwnedHttpClient(_requestTimeout, _userAgentHeader, _options.MaxConnectionsPerServer);
                _ownsHttp = true;
            }
            else
            {
                _http = httpClient;
                _ownsHttp = false;
            }

            // ApiKey takes precedence — only initialize the OAuth manager when ApiKey
            // is NOT configured (matching the Authorization-header logic in BuildRequestAsync).
            bool wantsOAuth = string.IsNullOrEmpty(_options.ApiKey)
                              && !string.IsNullOrEmpty(_options.ClientId)
                              && !string.IsNullOrEmpty(_options.ClientSecret);
            if (wantsOAuth)
            {
                var tokenUrl = string.IsNullOrWhiteSpace(_options.TokenUrl)
                    ? _baseUrl + "/api/oauth/token"
                    : _options.TokenUrl!;
                // Refuse to ship credentials over plaintext HTTP. The legacy default URL is HTTPS;
                // this only triggers when a caller has explicitly overridden TokenUrl.
                if (!Uri.TryCreate(tokenUrl, UriKind.Absolute, out var parsed) ||
                    !string.Equals(parsed.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        $"OAuth TokenUrl must use HTTPS. Got: {tokenUrl}",
                        nameof(options));
                }
                _oauth = new OAuth2TokenManager(_options.ClientId!, _options.ClientSecret!, tokenUrl, _http, _requestTimeout, _options.OAuth2TokenSkew, JsonOptions);
            }
        }

        // Latch so the "both auth modes configured" warning is emitted exactly once per
        // process even if multiple QubitOnClient instances are created with the same options.
        private static int s_dualAuthWarned;

        private static void ValidateOptions(QubitOnClientOptions options)
        {
            bool hasApiKey = !string.IsNullOrEmpty(options.ApiKey);
            bool hasOAuth = !string.IsNullOrEmpty(options.ClientId) && !string.IsNullOrEmpty(options.ClientSecret);

            if (!hasApiKey && !hasOAuth)
            {
                throw new ArgumentException(
                    "Either ApiKey OR ClientId+ClientSecret must be configured.",
                    nameof(options));
            }
            // Both configured? ApiKey wins (it's the cheapest path). We used to fail-hard here
            // but that is too strict — config-bound options classes routinely surface both when
            // an environment is in transition. Emit a single debug-channel warning instead.
            if (hasApiKey && hasOAuth && Interlocked.Exchange(ref s_dualAuthWarned, 1) == 0)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Qubiton.Sdk: both ApiKey and ClientId+ClientSecret are configured. ApiKey will take precedence.");
            }
        }

        private static HttpClient BuildOwnedHttpClient(TimeSpan timeout, ProductInfoHeaderValue userAgent, int maxConnectionsPerServer)
        {
            HttpMessageHandler handler;
#if NET6_0_OR_GREATER
            handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                MaxConnectionsPerServer = maxConnectionsPerServer > 0 ? maxConnectionsPerServer : 100,
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            };
#else
            // SocketsHttpHandler.MaxConnectionsPerServer doesn't exist on netstandard2.0 — leave the
            // platform default in place. Callers who need pool tuning should target net6+ or supply
            // their own HttpMessageHandler. We log a debug-channel notice when a non-default value
            // was provided so misconfiguration is at least visible in attached debuggers.
            if (maxConnectionsPerServer > 0 && maxConnectionsPerServer != 100)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Qubiton.Sdk: MaxConnectionsPerServer is ignored on netstandard2.0; supply a custom HttpMessageHandler or target net6+.");
            }
            handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            };
#endif
            HttpClient client;
            try
            {
                client = new HttpClient(handler, disposeHandler: true)
                {
                    // The owned client uses an "infinite" timeout because per-request timeouts
                    // are enforced inside SendAsync via a linked CancellationTokenSource. This
                    // keeps behaviour identical between owned and caller-supplied HttpClients.
                    Timeout = System.Threading.Timeout.InfiniteTimeSpan,
                };
            }
            catch
            {
                // HttpClient ctor failed — dispose the handler we'd otherwise leak. We must
                // rethrow the ORIGINAL exception (not anything raised by handler.Dispose()),
                // so wrap the dispose in a try/catch that swallows secondary failures rather
                // than masking the actual root cause.
                try
                {
                    handler.Dispose();
                }
                catch (Exception disposeEx)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Qubiton.Sdk: handler.Dispose() failed during HttpClient construction recovery: " + disposeEx);
                }
                throw;
            }
            client.DefaultRequestHeaders.UserAgent.Add(userAgent);
            return client;
        }

        private static string ResolveAssemblyVersion()
        {
            // Called exactly once via the static field initializer (`SdkVersion`). Any exception
            // thrown by reflection here is logged once, with the actual exception included so
            // operators can diagnose the root cause (locked assembly, AOT trimmer stripped
            // metadata, etc.) rather than silently degrading to "0.0.0" with no breadcrumb.
            try
            {
                var asm = typeof(QubitOnClient).GetTypeInfo().Assembly;
                var info = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
                if (!string.IsNullOrWhiteSpace(info))
                {
                    // Keep the full SemVer 2.0 informational string INCLUDING the SourceLink-injected
                    // +sha build metadata when present. Surfacing the commit hash in the user-agent
                    // makes server-side log correlation reliable across pre-release builds. The
                    // ProductInfoHeaderValue parser accepts the "+" segment as part of the version.
                    var idx = info!.IndexOf('+');
                    if (idx <= 0) return info;
                    // ProductInfoHeaderValue tolerates many characters but requires the build
                    // metadata to follow SemVer's [0-9A-Za-z.-] alphabet. Sanitise defensively to
                    // avoid breaking the User-Agent header on exotic build IDs.
                    var build = info.Substring(idx + 1);
                    if (IsAllowedBuildMetadata(build)) return info;
                    return info.Substring(0, idx);
                }
                var ver = asm.GetName().Version?.ToString();
                return string.IsNullOrWhiteSpace(ver) ? "0.0.0" : ver!;
            }
            catch (Exception ex)
            {
                // Single-shot log: the static initializer runs once per process so this Debug
                // line is emitted at most once, with the full exception (type + message + stack)
                // attached. Falls back to a sentinel version that still parses as ProductInfoHeaderValue.
                System.Diagnostics.Debug.WriteLine(
                    "Qubiton.Sdk: failed to resolve assembly version at construction (falling back to '0.0.0'): " + ex);
                return "0.0.0";
            }
        }

        private static bool IsAllowedBuildMetadata(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool ok = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '.' || c == '-';
                if (!ok) return false;
            }
            return true;
        }

        // ──────────────────────────────────────────────────────────────────
        // Public API
        // ──────────────────────────────────────────────────────────────────

        /// <inheritdoc />
        public Task<AddressResponse> ValidateAddressAsync(AddressRequest request, CancellationToken cancellationToken = default)
            => SendAsync<AddressRequest, AddressResponse>(HttpMethod.Post, "/api/address/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<TaxResponse> ValidateTaxAsync(TaxRequest request, CancellationToken cancellationToken = default)
            => SendAsync<TaxRequest, TaxResponse>(HttpMethod.Post, "/api/tax/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<TaxFormatResponse> ValidateTaxFormatAsync(TaxFormatRequest request, CancellationToken cancellationToken = default)
            => SendAsync<TaxFormatRequest, TaxFormatResponse>(HttpMethod.Post, "/api/tax/format-validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<BankResponse> ValidateBankAccountAsync(BankRequest request, CancellationToken cancellationToken = default)
            => SendAsync<BankRequest, BankResponse>(HttpMethod.Post, "/api/bank/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<BankProResponse> ValidateBankProAsync(BankProRequest request, CancellationToken cancellationToken = default)
            => SendAsync<BankProRequest, BankProResponse>(HttpMethod.Post, "/api/bankaccount/pro/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<EmailResponse> ValidateEmailAsync(EmailRequest request, CancellationToken cancellationToken = default)
            => SendAsync<EmailRequest, EmailResponse>(HttpMethod.Post, "/api/email/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<PhoneResponse> ValidatePhoneAsync(PhoneRequest request, CancellationToken cancellationToken = default)
            => SendAsync<PhoneRequest, PhoneResponse>(HttpMethod.Post, "/api/phone/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<BusinessRegistrationResponse>> LookupBusinessRegistrationAsync(BusinessRegistrationRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<BusinessRegistrationRequest, BusinessRegistrationResponse>(HttpMethod.Post, "/api/businessregistration/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<PeppolResponse> ValidatePeppolAsync(PeppolRequest request, CancellationToken cancellationToken = default)
            => SendAsync<PeppolRequest, PeppolResponse>(HttpMethod.Post, "/api/peppol/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<PeppolScheme>> GetPeppolSchemesAsync(CancellationToken cancellationToken = default)
            => SendListAsync<object?, PeppolScheme>(HttpMethod.Get, "/api/peppol/schemes", null, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<SanctionsResponse>> CheckSanctionsAsync(SanctionsRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<SanctionsRequest, SanctionsResponse>(HttpMethod.Post, "/api/prohibited/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<PepResponse>> ScreenPepAsync(PepRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<PepRequest, PepResponse>(HttpMethod.Post, "/api/pep/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<DirectorsResponse> CheckDirectorsAsync(DirectorsRequest request, CancellationToken cancellationToken = default)
            => SendAsync<DirectorsRequest, DirectorsResponse>(HttpMethod.Post, "/api/disqualifieddirectors/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<EpaResponse>> CheckEpaProsecutionAsync(EpaRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<EpaRequest, EpaResponse>(HttpMethod.Post, "/api/criminalprosecution/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<EpaLookupResponse> LookupEpaProsecutionAsync(EpaRequest request, CancellationToken cancellationToken = default)
            => SendAsync<EpaRequest, EpaLookupResponse>(HttpMethod.Post, "/api/criminalprosecution/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<HealthcareExclusionResponse>> CheckHealthcareExclusionAsync(HealthcareExclusionRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<HealthcareExclusionRequest, HealthcareExclusionResponse>(HttpMethod.Post, "/api/providerexclusion/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<HealthcareExclusionLookupResponse> LookupHealthcareExclusionAsync(HealthcareExclusionRequest request, CancellationToken cancellationToken = default)
            => SendAsync<HealthcareExclusionRequest, HealthcareExclusionLookupResponse>(HttpMethod.Post, "/api/providerexclusion/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<HealthcareExclusionResponse> LookupHealthcareAsync(HealthcareLookupRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            // Server requires NetworkEntityId (18 chars). Surface the precondition before the round-trip.
            if (string.IsNullOrWhiteSpace(request.NetworkEntityId))
            {
                throw new ArgumentException("NetworkEntityId is required.", nameof(request));
            }
            return SendAsync<HealthcareLookupRequest, HealthcareExclusionResponse>(HttpMethod.Post, "/api/healthcare/lookup", request, cancellationToken);
        }

        /// <inheritdoc />
        public Task<RiskControlResponse> CheckBankruptcyRiskAsync(BankruptcyRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            // The /api/risk/lookup endpoint validates Category and only accepts Social/Governance/Environmental.
            // Bankruptcy/Credit Score/Fail Rate are accepted by /api/risk/riskcontrol — route them there.
            // The endpoint returns a single RiskControlResponse, NOT a list.
            var apiReq = BuildRiskRequest(request.CompanyName, request.Country, "Bankruptcy");
            return SendAsync<RiskLookupRequest, RiskControlResponse>(HttpMethod.Post, "/api/risk/riskcontrol", apiReq, cancellationToken);
        }

        /// <inheritdoc />
        public Task<RiskControlResponse> LookupCreditScoreAsync(CreditScoreRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            var apiReq = BuildRiskRequest(request.CompanyName, request.Country, "Credit Score");
            return SendAsync<RiskLookupRequest, RiskControlResponse>(HttpMethod.Post, "/api/risk/riskcontrol", apiReq, cancellationToken);
        }

        /// <inheritdoc />
        public Task<RiskControlResponse> LookupFailRateAsync(FailRateRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            var apiReq = BuildRiskRequest(request.CompanyName, request.Country, "Fail Rate");
            return SendAsync<RiskLookupRequest, RiskControlResponse>(HttpMethod.Post, "/api/risk/riskcontrol", apiReq, cancellationToken);
        }

        /// <inheritdoc />
        public Task<EntityRiskResponse> AssessEntityRiskAsync(EntityRiskRequest request, CancellationToken cancellationToken = default)
            => SendAsync<EntityRiskRequest, EntityRiskResponse>(HttpMethod.Post, "/api/entity/fraud/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<CreditAnalysisResponse>> LookupCreditAnalysisAsync(CreditAnalysisRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<CreditAnalysisRequest, CreditAnalysisResponse>(HttpMethod.Post, "/api/creditanalysis/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<EsgResponse>> LookupEsgScoreAsync(EsgRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            // Server signature: POST /api/esg/Scores body:{ESGId,CompanyName} + ?country=&domain= query params.
            var path = "/api/esg/Scores" + BuildEsgQueryString(request.Country, request.Domain);
            var body = new EsgScoresApiRequest { CompanyName = request.CompanyName, ESGId = request.ESGId };
            return SendListAsync<EsgScoresApiRequest, EsgResponse>(HttpMethod.Post, path, body, cancellationToken);
        }

        /// <inheritdoc />
        public Task<DomainSecurityResponse> DomainSecurityReportAsync(DomainSecurityRequest request, CancellationToken cancellationToken = default)
            => SendAsync<DomainSecurityRequest, DomainSecurityResponse>(HttpMethod.Post, "/api/itsecurity/domainreport", request, cancellationToken);

        /// <inheritdoc />
        public Task<IpQualityResponse> CheckIpQualityAsync(IpQualityRequest request, CancellationToken cancellationToken = default)
            => SendAsync<IpQualityRequest, IpQualityResponse>(HttpMethod.Post, "/api/ipquality/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<BeneficialOwnershipResponse>> LookupBeneficialOwnershipAsync(BeneficialOwnershipRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<BeneficialOwnershipRequest, BeneficialOwnershipResponse>(HttpMethod.Post, "/api/beneficialownership/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<CorporateHierarchyResponse>> LookupCorporateHierarchyAsync(CorporateHierarchyRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<CorporateHierarchyRequest, CorporateHierarchyResponse>(HttpMethod.Post, "/api/corporatehierarchy/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<DunsResponse>> LookupDunsAsync(DunsRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<DunsRequest, DunsResponse>(HttpMethod.Post, "/api/duns-number-lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<HierarchyResponse> LookupHierarchyAsync(HierarchyRequest request, CancellationToken cancellationToken = default)
            => SendAsync<HierarchyRequest, HierarchyResponse>(HttpMethod.Post, "/api/company/hierarchy/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<NpiResponse> ValidateNpiAsync(NpiRequest request, CancellationToken cancellationToken = default)
            => SendAsync<NpiRequest, NpiResponse>(HttpMethod.Post, "/api/nationalprovideridentifier/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<MedpassResponse> ValidateMedpassAsync(MedpassRequest request, CancellationToken cancellationToken = default)
            => SendAsync<MedpassRequest, MedpassResponse>(HttpMethod.Post, "/api/medpass/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<DotCarrierResponse>> LookupDotCarrierAsync(DotCarrierRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<DotCarrierRequest, DotCarrierResponse>(HttpMethod.Post, "/api/dot/fmcsa/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IndiaIdentityResponse> ValidateIndiaIdentityAsync(IndiaIdentityRequest request, CancellationToken cancellationToken = default)
            => SendAsync<IndiaIdentityRequest, IndiaIdentityResponse>(HttpMethod.Post, "/api/inidentity/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<CertificationResponse> ValidateCertificationAsync(CertificationValidateRequest request, CancellationToken cancellationToken = default)
            => SendAsync<CertificationValidateRequest, CertificationResponse>(HttpMethod.Post, "/api/certification/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<CertificationLookupResponse>> LookupCertificationAsync(CertificationRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<CertificationRequest, CertificationLookupResponse>(HttpMethod.Post, "/api/certification/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<BusinessClassificationResponse>> LookupBusinessClassificationAsync(BusinessClassificationRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<BusinessClassificationRequest, BusinessClassificationResponse>(HttpMethod.Post, "/api/businessclassification/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<IReadOnlyList<IndustryCodeResponse>> GetNaicsCodesAsync(IndustryCodesRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            if (!request.Digits.HasValue) throw new ArgumentException("Digits is required.", nameof(request));
            var path = "/api/businessclassification/naics/" + request.Digits.Value.ToString(CultureInfo.InvariantCulture)
                       + BuildIndustryCodesQuery(request);
            return SendListAsync<object?, IndustryCodeResponse>(HttpMethod.Get, path, null, cancellationToken);
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<IndustryCodeResponse>> GetSicCodesAsync(IndustryCodesRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            if (!request.Digits.HasValue) throw new ArgumentException("Digits is required.", nameof(request));
            var path = "/api/businessclassification/sic/" + request.Digits.Value.ToString(CultureInfo.InvariantCulture)
                       + BuildIndustryCodesQuery(request);
            return SendListAsync<object?, IndustryCodeResponse>(HttpMethod.Get, path, null, cancellationToken);
        }

        /// <inheritdoc />
        public Task<PaymentTermsResponse> AnalyzePaymentTermsAsync(PaymentTermsRequest request, CancellationToken cancellationToken = default)
            => SendAsync<PaymentTermsRequest, PaymentTermsResponse>(HttpMethod.Post, "/api/paymentterms/validate", request, cancellationToken);

        /// <inheritdoc />
        // Obsoletion message lives on the interface (IQubitOnClient) — single source of truth.
        // We keep the [Obsolete] attribute here so callers invoking the concrete class still get
        // the warning, but the descriptive text is intentionally not duplicated.
        [Obsolete("Internal endpoint — see XML doc on IQubitOnClient.LookupExchangeRatesAsync.")]
        public Task<IReadOnlyList<CurrencyDayExchangeRates>> LookupExchangeRatesAsync(ExchangeRateRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.BaseCurrency))
            {
                throw new ArgumentException("BaseCurrency is required.", nameof(request));
            }
            var path = "/api/currency/exchange-rates/" + Uri.EscapeDataString(request.BaseCurrency!);
            var dates = ParseDates(request.Dates);
            return SendListAsync<List<DateTime>, CurrencyDayExchangeRates>(HttpMethod.Post, path, dates, cancellationToken);
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<AribaSupplierResponse>> LookupAribaSupplierAsync(AribaSupplierRequest request, CancellationToken cancellationToken = default)
            => SendListAsync<AribaSupplierRequest, AribaSupplierResponse>(HttpMethod.Post, "/api/aribasupplierprofile/lookup", request, cancellationToken);

        /// <inheritdoc />
        public Task<AribaSupplierResponse> ValidateAribaSupplierAsync(AribaSupplierRequest request, CancellationToken cancellationToken = default)
            => SendAsync<AribaSupplierRequest, AribaSupplierResponse>(HttpMethod.Post, "/api/aribasupplierprofile/validate", request, cancellationToken);

        /// <inheritdoc />
        public Task<GenderResponse> IdentifyGenderAsync(GenderRequest request, CancellationToken cancellationToken = default)
            => SendAsync<GenderRequest, GenderResponse>(HttpMethod.Post, "/api/genderize/identifygender", request, cancellationToken);

        /// <inheritdoc />
        // Obsoletion message lives on the interface — see IQubitOnClient.ScreenContinuousAsync.
        [Obsolete("Stub endpoint — see XML doc on IQubitOnClient.ScreenContinuousAsync.")]
        public Task<ContinuousScreeningResponse> ScreenContinuousAsync(ContinuousScreeningRequest request, CancellationToken cancellationToken = default)
            => SendAsync<ContinuousScreeningRequest, ContinuousScreeningResponse>(HttpMethod.Post, "/api/continuous-screening/screen", request, cancellationToken);

        /// <inheritdoc />
        public Task<BulkStatusResponse> CheckBulkStatusAsync(BulkStatusRequest request, CancellationToken cancellationToken = default)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            var apiReq = new CallBackApiRequest { CallBackID = request.CallBackId };
            return SendAsync<CallBackApiRequest, BulkStatusResponse>(HttpMethod.Post, "/api/bulkstatus/check", apiReq, cancellationToken);
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<SupportedTaxFormat>> GetSupportedTaxFormatsAsync(CancellationToken cancellationToken = default)
            => SendListAsync<object?, SupportedTaxFormat>(HttpMethod.Get, "/api/tax/format-validate/countries", null, cancellationToken);

        // ──────────────────────────────────────────────────────────────────
        // HTTP plumbing
        // ──────────────────────────────────────────────────────────────────

        private async Task<TResponse> SendAsync<TRequest, TResponse>(
            HttpMethod method, string path, TRequest body, CancellationToken cancellationToken)
            where TResponse : class, new()
        {
            return (await SendInternalAsync<TRequest, TResponse>(method, path, body, decodeAsList: false, cancellationToken).ConfigureAwait(false))!;
        }

        private async Task<IReadOnlyList<TItem>> SendListAsync<TRequest, TItem>(
            HttpMethod method, string path, TRequest body, CancellationToken cancellationToken)
            where TItem : class
        {
            var list = await SendInternalAsync<TRequest, List<TItem>>(method, path, body, decodeAsList: true, cancellationToken).ConfigureAwait(false);
            return list ?? new List<TItem>();
        }

        private async Task<TResponse?> SendInternalAsync<TRequest, TResponse>(
            HttpMethod method, string path, TRequest body, bool decodeAsList, CancellationToken cancellationToken)
            where TResponse : class, new()
        {
            ThrowIfDisposed();

            byte[]? payload = null;
            if (body is not null)
            {
                // Inject required RequestedByClient field on outgoing JSON object bodies (server requires it).
                payload = SerializeRequest(body);
            }

            var url = _baseUrl + path;
            Exception? lastError = null;
            // Per-call latch so the OAuth 401 → re-token retry is independent from the
            // transient-failure retry budget. Track by counter, not bool, so we don't get into
            // an infinite loop if the auth refresh keeps failing.
            int authRetried = 0;

            // Per-call idempotency key. Either:
            //   1) explicit constant from options (legacy / external batching)
            //   2) freshly-minted GUID per call when GenerateIdempotencyKeyPerRequest is set
            //   3) null — header omitted entirely
            // The same key is reused across retries of THIS call so the server can dedupe.
            string? perCallIdempotencyKey = _idempotencyKey
                ?? (_generateIdempotencyKeyPerRequest ? Guid.NewGuid().ToString("D") : null);

            for (int attempt = 0; attempt < _maxAttempts; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                if (_requestTimeout > TimeSpan.Zero) timeoutCts.CancelAfter(_requestTimeout);

                using var request = await BuildRequestAsync(method, url, payload, perCallIdempotencyKey, timeoutCts.Token).ConfigureAwait(false);
                HttpResponseMessage? response = null;
                try
                {
                    try
                    {
                        response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException oce) when (!cancellationToken.IsCancellationRequested)
                    {
                        // Per-request timeout fired (linked token cancelled by CancelAfter).
                        // Surface as the dedicated timeout exception type so callers can
                        // distinguish timeouts from generic server failures, and preserve the
                        // cancellation as the inner exception for diagnostics.
                        var ex = new QubitonTimeoutException("request timed out", method.Method, path, oce);
                        lastError = ex;
                        if (attempt < _maxAttempts - 1)
                        {
                            await DelayAsync(ComputeBackoff(attempt, TimeSpan.Zero), cancellationToken).ConfigureAwait(false);
                            continue;
                        }
                        throw ex;
                    }
                    catch (HttpRequestException hre)
                    {
                        var ex = new QubitonServerException(0, "transport error: " + hre.Message, (string?)null, method.Method, path, hre);
                        lastError = ex;
                        if (attempt < _maxAttempts - 1)
                        {
                            await DelayAsync(ComputeBackoff(attempt, TimeSpan.Zero), cancellationToken).ConfigureAwait(false);
                            continue;
                        }
                        throw ex;
                    }

                    int statusCode = (int)response.StatusCode;

                    // Auto-retry once on 401 when using OAuth: invalidate cache + retry with fresh token.
                    // Re-uses the same loop iteration so it doesn't consume a transient-retry slot.
                    //
                    // Idempotency-key replay note: when an X-Idempotency-Key is attached (either
                    // from options.IdempotencyKey or a per-call GUID), the SAME key is reused on
                    // this OAuth-401 retry. That's intentional — the server-side dedupe table
                    // matches on the key, and reusing it ensures the retried request is treated
                    // as a duplicate rather than a fresh mutation, preserving exactly-once
                    // semantics on retry-safe POST endpoints (webhook setup, subscription create, etc.).
                    if (statusCode == 401 && _oauth is not null && authRetried == 0)
                    {
                        _oauth.Invalidate();
                        authRetried++;
                        attempt--; // refund the slot
                        continue;
                    }

                    // 2xx — success path.
                    if (statusCode >= 200 && statusCode < 300)
                    {
                        if (response.Content is null)
                        {
                            // For list-returning calls, hand back an empty list rather than null
                            // so callers can iterate without a null check. Use `new TResponse()`
                            // (constrained on the method) over Activator.CreateInstance — the
                            // generic `new()` constraint is direct, AOT-safe, and doesn't allocate
                            // an extra ConstructorInfo lookup per call.
                            return decodeAsList ? new TResponse() : null;
                        }
#if NET6_0_OR_GREATER
                        using var stream = await response.Content.ReadAsStreamAsync(timeoutCts.Token).ConfigureAwait(false);
#else
                        using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
#endif
                        // ReadAsStreamAsync always returns a seekable MemoryStream-backed wrapper for
                        // buffered HTTP content; the legacy CanSeek check guarded against nothing.
                        var deserialized = await JsonSerializer.DeserializeAsync<TResponse>(stream, JsonOptions, timeoutCts.Token).ConfigureAwait(false);
                        if (deserialized == null && decodeAsList)
                        {
                            return new TResponse();
                        }
                        return deserialized;
                    }

                    // Read body for error formation (best-effort).
                    string errBody = await ReadBodyAsync(response, timeoutCts.Token).ConfigureAwait(false);

                    // Retryable statuses. 501 Not Implemented is excluded — the upstream is
                    // explicitly telling us "this won't work" and retrying just burns budget
                    // (see ContinuousScreening stub).
                    if (statusCode == 408 || statusCode == 429 ||
                        (statusCode >= 500 && statusCode < 600 && statusCode != 501))
                    {
                        TimeSpan retryAfter = ParseRetryAfter(response);
                        var ex = BuildException(statusCode, errBody, retryAfter, method, path);
                        lastError = ex;
                        if (attempt < _maxAttempts - 1)
                        {
                            var delay = ComputeBackoff(attempt, retryAfter);
                            await DelayAsync(delay, cancellationToken).ConfigureAwait(false);
                            continue;
                        }
                        throw ex;
                    }

                    // Non-retryable 4xx / 501 / others — terminate.
                    throw BuildException(statusCode, errBody, TimeSpan.Zero, method, path);
                }
                finally
                {
                    response?.Dispose();
                }
            }

            // If the loop exited (e.g. _maxAttempts == 0 which shouldn't occur after clamping),
            // surface the most recent error rather than a generic message.
            throw lastError ?? new QubitonServerException(0, "request failed after retries", (string?)null, method.Method, path);
        }

        private byte[] SerializeRequest<TRequest>(TRequest body)
        {
            // Bodies that aren't user-defined request objects (e.g. List<DateTime>, string, primitives)
            // are serialized verbatim — nothing to inject.
            if (body is null) return Array.Empty<byte>();
            var t = body.GetType();
            if (NeedsRequestedByClientInjection(t))
            {
                return SerializeWithRequestedByClient(body!);
            }
            return JsonSerializer.SerializeToUtf8Bytes(body, JsonOptions);
        }

        private static bool NeedsRequestedByClientInjection(Type t)
        {
            // Lists, primitives, strings, dictionaries — skip injection.
            if (t.IsPrimitive || t.IsEnum) return false;
            if (t == typeof(string)) return false;
            if (typeof(System.Collections.IEnumerable).IsAssignableFrom(t) && t != typeof(string)) return false;
            // Only inject for plain user-defined request models.
            return true;
        }

        // Cost note: this method round-trips the body through JsonDocument to inject the
        // server-required RequestedByClient field. That's an extra parse + re-emit pass per
        // request — measurable but bounded (a few microseconds for typical bodies of <2 KB).
        // We accept this cost as the simplest way to keep request models POCO-clean (no
        // implicit "RequestedByClient" property that callers can accidentally override).
        // If profiling ever shows this as a hotspot, switch to a streaming Utf8JsonWriter that
        // writes the model directly via JsonSerializer.Serialize(writer, body, options) and
        // appends RequestedByClient at the end without re-parsing.
        private byte[] SerializeWithRequestedByClient<TRequest>(TRequest body)
        {
            using var ms = new MemoryStream();
            using (var writer = new Utf8JsonWriter(ms))
            {
                using var doc = JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(body, JsonOptions));
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return JsonSerializer.SerializeToUtf8Bytes(body, JsonOptions);
                }

                writer.WriteStartObject();
                bool wrote = false;
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    if (string.Equals(prop.Name, "requestedByClient", StringComparison.OrdinalIgnoreCase))
                    {
                        // Preserve caller-supplied non-empty values — only inject the SDK default
                        // when the caller left the field empty. This lets explicit overrides on
                        // the request body win over the client-level RequestedByClient option,
                        // which is what callers expect when they bother setting the field.
                        string? supplied = null;
                        if (prop.Value.ValueKind == JsonValueKind.String)
                        {
                            supplied = prop.Value.GetString();
                        }
                        var effective = string.IsNullOrWhiteSpace(supplied) ? _requestedByClient : supplied!;
                        writer.WriteString("requestedByClient", effective);
                        wrote = true;
                    }
                    else
                    {
                        prop.WriteTo(writer);
                    }
                }
                if (!wrote)
                {
                    writer.WriteString("requestedByClient", _requestedByClient);
                }
                writer.WriteEndObject();
            }
            return ms.ToArray();
        }

        private async Task<HttpRequestMessage> BuildRequestAsync(HttpMethod method, string url, byte[]? payload, string? idempotencyKey, CancellationToken cancellationToken)
        {
            var req = new HttpRequestMessage(method, url);
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // For caller-injected HttpClients we must also set per-request user-agent (since we
            // don't mutate DefaultRequestHeaders on a borrowed client). Re-use the parsed value
            // cached at construction.
            if (!_ownsHttp)
            {
                req.Headers.UserAgent.Add(_userAgentHeader);
            }

            if (payload is not null && payload.Length > 0)
            {
                var content = new ByteArrayContent(payload);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
                req.Content = content;
            }

            if (_oauth is not null)
            {
                var token = await _oauth.GetTokenAsync(cancellationToken).ConfigureAwait(false);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else if (!string.IsNullOrEmpty(_options.ApiKey))
            {
                // The .NET server reads the lowercase "apikey" header. "X-Api-Key" is ignored.
                req.Headers.TryAddWithoutValidation("apikey", _options.ApiKey);
            }

            // Server-side de-duplication for retry-safe POSTs (subscription create, webhook setup, ...).
            // The caller decides whether to attach a constant key (rare, see options doc) or a
            // freshly-minted per-call GUID — see SendInternalAsync for the resolution.
            if (idempotencyKey is not null)
            {
                req.Headers.TryAddWithoutValidation("X-Idempotency-Key", idempotencyKey);
            }

            return req;
        }

        private static async Task<string> ReadBodyAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.Content is null) return string.Empty;
            try
            {
#if NET6_0_OR_GREATER
                var s = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
                var s = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
                return s ?? string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Qubiton.Sdk: error response body could not be read: " + ex);
                return string.Empty;
            }
        }

        private static QubitonException BuildException(int statusCode, string body, TimeSpan retryAfter, HttpMethod method, string path)
        {
            // Lazily parse the body for the Raw property; eagerly extract a message.
            string? message = null;
            if (!string.IsNullOrEmpty(body))
            {
                try
                {
                    using var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.ValueKind == JsonValueKind.Object)
                    {
                        message = ExtractErrorMessage(doc.RootElement);
                    }
                }
                catch
                {
                    // Non-JSON body — fall through.
                }
            }

            if (string.IsNullOrEmpty(message))
            {
                if (!string.IsNullOrEmpty(body))
                {
                    var trimmed = body.Length > 256 ? body.Substring(0, 256) : body;
                    message = trimmed.Trim();
                }
                else
                {
                    message = ((HttpStatusCode)statusCode).ToString();
                }
            }

            string m = method.Method;
            return statusCode switch
            {
                401 => new QubitonAuthException(statusCode, message!, body, m, path),
                403 => new QubitonAuthException(statusCode, message!, body, m, path),
                404 => new QubitonNotFoundException(message!, body, m, path),
                429 => new QubitonRateLimitException(retryAfter, message!, body, m, path),
                >= 500 and < 600 => new QubitonServerException(statusCode, message!, body, m, path),
                >= 400 and < 500 => new QubitonValidationException(statusCode, message!, body, m, path),
                _ => new QubitonServerException(statusCode, message!, body, m, path),
            };
        }

        private static string? ExtractErrorMessage(JsonElement root)
        {
            // Order: errorResponse.message > error > message > detail > title > status.
            // ASP.NET writes errors as `{ "errorResponse": { "message": "..." } }` for our handlers,
            // so prefer that shape; fall back to ProblemDetails (`detail`/`title`) and the legacy
            // `error` / `message` flat keys. ProblemDetails also defines `status` as an integer per
            // RFC 7807 — handle both string and numeric forms (when no other field carries a
            // human-readable message we surface the status as a last-resort signal).
            if (root.TryGetProperty("errorResponse", out var er) && er.ValueKind == JsonValueKind.Object)
            {
                if (er.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                {
                    var v = m.GetString();
                    if (!string.IsNullOrEmpty(v)) return v;
                }
                if (er.TryGetProperty("status", out var s))
                {
                    if (s.ValueKind == JsonValueKind.String)
                    {
                        var v = s.GetString();
                        if (!string.IsNullOrEmpty(v)) return v;
                    }
                    else if (s.ValueKind == JsonValueKind.Number && s.TryGetInt32(out var statusNum))
                    {
                        return statusNum.ToString(CultureInfo.InvariantCulture);
                    }
                }
            }
            if (TryString(root, "error", out var err)) return err;
            if (TryString(root, "message", out var msg)) return msg;
            if (TryString(root, "detail", out var d)) return d;
            if (TryString(root, "title", out var t)) return t;
            // RFC 7807 numeric `status` at the root.
            if (root.TryGetProperty("status", out var rs))
            {
                if (rs.ValueKind == JsonValueKind.String)
                {
                    var v = rs.GetString();
                    if (!string.IsNullOrEmpty(v)) return v;
                }
                else if (rs.ValueKind == JsonValueKind.Number && rs.TryGetInt32(out var statusNum))
                {
                    return statusNum.ToString(CultureInfo.InvariantCulture);
                }
            }
            return null;
        }

        private static bool TryString(JsonElement root, string key, out string value)
        {
            if (root.TryGetProperty(key, out var el) && el.ValueKind == JsonValueKind.String)
            {
                var v = el.GetString();
                if (!string.IsNullOrEmpty(v)) { value = v!; return true; }
            }
            value = string.Empty;
            return false;
        }

        private static TimeSpan ParseRetryAfter(HttpResponseMessage response)
        {
            if (!response.Headers.TryGetValues("Retry-After", out var values)) return TimeSpan.Zero;
            foreach (var v in values)
            {
                if (string.IsNullOrWhiteSpace(v)) continue;
                if (int.TryParse(v.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds))
                {
                    return seconds <= 0 ? TimeSpan.Zero : TimeSpan.FromSeconds(seconds);
                }
                if (DateTimeOffset.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var when))
                {
                    var diff = when - DateTimeOffset.UtcNow;
                    return diff < TimeSpan.Zero ? TimeSpan.Zero : diff;
                }
            }
            return TimeSpan.Zero;
        }

        private TimeSpan ComputeBackoff(int attempt, TimeSpan retryAfter)
        {
            // base = 1s * 2^attempt
            double baseSec = Math.Pow(2, attempt);
            if (retryAfter > TimeSpan.Zero && retryAfter.TotalSeconds > baseSec)
            {
                baseSec = retryAfter.TotalSeconds;
            }
            // Jitter ABOVE the floor (0..+25%): never wait less than the baseSec / Retry-After hint.
#if NET6_0_OR_GREATER
            double jitterFraction = Random.Shared.NextDouble() * 0.25;
#else
            double jitterFraction = Rng.NextDouble() * 0.25;
#endif
            double delaySec = baseSec * (1.0 + jitterFraction);

            var delay = TimeSpan.FromSeconds(delaySec);
            if (delay > _maxBackoff) delay = _maxBackoff;
            return delay;
        }

        private static Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
            => delay <= TimeSpan.Zero ? Task.CompletedTask : Task.Delay(delay, cancellationToken);

        private static List<DateTime> ParseDates(string? source)
        {
            // Surface invalid dates instead of silently dropping them — exchange-rates accepts
            // dates server-side and a typo'd value silently produces an empty body, which is hard
            // to debug.
            var result = new List<DateTime>();
            if (string.IsNullOrWhiteSpace(source)) return result;
            foreach (var part in source!.Split(','))
            {
                var trimmed = part.Trim();
                if (trimmed.Length == 0) continue;
                if (!DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dt))
                {
                    throw new ArgumentException($"Invalid date '{trimmed}' in Dates string.", nameof(source));
                }
                result.Add(dt);
            }
            return result;
        }

        private static string BuildEsgQueryString(string? country, string? domain)
        {
            var sb = new StringBuilder();
            bool first = true;
            void Append(string key, string value)
            {
                sb.Append(first ? '?' : '&');
                first = false;
                sb.Append(key);
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(value));
            }
            if (!string.IsNullOrWhiteSpace(country)) Append("country", country!);
            if (!string.IsNullOrWhiteSpace(domain)) Append("domain", domain!);
            return sb.ToString();
        }

        private static string BuildIndustryCodesQuery(IndustryCodesRequest r)
        {
            var sb = new StringBuilder();
            bool first = true;
            void Append(string key, string value)
            {
                sb.Append(first ? '?' : '&');
                first = false;
                sb.Append(key);
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(value));
            }
            if (!string.IsNullOrWhiteSpace(r.StartRange)) Append("startRange", r.StartRange!);
            if (!string.IsNullOrWhiteSpace(r.EndRange)) Append("endRange", r.EndRange!);
            if (r.TopRecordsCount.HasValue) Append("topRecordsCount", r.TopRecordsCount.Value.ToString(CultureInfo.InvariantCulture));
            return sb.ToString();
        }

        private static RiskLookupRequest BuildRiskRequest(string? entityName, string? country, string category)
        {
            // Server marks EntityName, Category and Country as [Required] — surface both
            // missing values as ArgumentException at the caller boundary instead of letting the
            // server bounce them as 400. We used to default Country="US" silently, which masked
            // configuration bugs; callers should be explicit.
            if (string.IsNullOrWhiteSpace(entityName)) throw new ArgumentException("CompanyName is required.", nameof(entityName));
            if (string.IsNullOrWhiteSpace(country)) throw new ArgumentException("Country is required.", nameof(country));
            return new RiskLookupRequest
            {
                EntityName = entityName,
                Country = country,
                Category = category,
            };
        }

        private void ThrowIfDisposed()
        {
            if (Volatile.Read(ref _disposed) != 0)
            {
                throw new ObjectDisposedException(nameof(QubitOnClient));
            }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
            _oauth?.Dispose();
            if (_ownsHttp) _http.Dispose();
        }

#if NET6_0_OR_GREATER
        /// <inheritdoc />
        public ValueTask DisposeAsync()
        {
            Dispose();
            return default;
        }
#endif

        /// <summary>
        /// Internal request shape for <c>/api/risk/lookup</c> and <c>/api/risk/riskcontrol</c>.
        /// Mirrors the canonical <c>RiskLookupRequest</c> DTO. Wire keys are camelCase per
        /// the server's input contract.
        /// </summary>
        private sealed class RiskLookupRequest
        {
            /// <summary>Entity name. Server constraint: [Required].</summary>
            [JsonPropertyName("entityName")] public string? EntityName { get; set; }
            /// <summary>Risk category — Bankruptcy / Credit Score / Fail Rate / Social / Governance / Environmental.</summary>
            [JsonPropertyName("category")]   public string? Category { get; set; }
            /// <summary>ISO country. Server constraint: [Required].</summary>
            [JsonPropertyName("country")]    public string? Country { get; set; }
        }

        /// <summary>
        /// Internal request shape for the ESG <c>POST /api/esg/Scores</c> body.
        /// <c>ESGId</c> is nullable so callers who omit it don't accidentally pin the lookup
        /// to record id 0; <c>Country</c> and <c>Domain</c> are sent as querystring parameters
        /// (see <see cref="QubitOnClient.LookupEsgScoreAsync"/>).
        /// </summary>
        private sealed class EsgScoresApiRequest
        {
            /// <summary>Company name (server-required).</summary>
            [JsonPropertyName("companyName")] public string? CompanyName { get; set; }
            /// <summary>Optional ESG record id; <c>null</c> = resolve by company name.</summary>
            [JsonPropertyName("ESGId")]       public int? ESGId { get; set; }
        }

        /// <summary>
        /// Internal request shape for <c>/api/bulkstatus/check</c> — the server uses the legacy
        /// <c>CallBackRequest</c> DTO which pins the field to PascalCase <c>CallBackID</c>.
        /// </summary>
        private sealed class CallBackApiRequest
        {
            /// <summary>Bulk-job callback id.</summary>
            [JsonPropertyName("CallBackID")] public Guid CallBackID { get; set; }
        }
    }
}
