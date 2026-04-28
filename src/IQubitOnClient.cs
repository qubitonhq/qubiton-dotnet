using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Qubiton.Sdk.Models;

namespace Qubiton.Sdk
{
    /// <summary>
    /// QubitOn API client surface — async-only, cancellation-token-aware.
    /// All methods return typed responses and throw <see cref="QubitonException"/> subclasses on error.
    /// </summary>
    public interface IQubitOnClient
    {
        // ── Address Validation ────────────────────────────────────────────
        /// <summary>Validate and standardize a postal address across 249 countries.</summary>
        Task<AddressResponse> ValidateAddressAsync(AddressRequest request, CancellationToken cancellationToken = default);

        // ── Tax Validation ────────────────────────────────────────────────
        /// <summary>Validate a tax/identity number with live tax-authority calls.</summary>
        Task<TaxResponse> ValidateTaxAsync(TaxRequest request, CancellationToken cancellationToken = default);
        /// <summary>Validate a tax id format using regex + checksum (no authority calls).</summary>
        Task<TaxFormatResponse> ValidateTaxFormatAsync(TaxFormatRequest request, CancellationToken cancellationToken = default);

        // ── Bank Account Validation ───────────────────────────────────────
        /// <summary>Validate a bank account (IBAN, SWIFT, routing) across 180+ countries.</summary>
        Task<BankResponse> ValidateBankAccountAsync(BankRequest request, CancellationToken cancellationToken = default);
        /// <summary>Premium bank analytics — ownership verification + confidence scoring. Returns <see cref="BankProResponse"/> (distinct from <see cref="BankResponse"/>).</summary>
        Task<BankProResponse> ValidateBankProAsync(BankProRequest request, CancellationToken cancellationToken = default);

        // ── Email & Phone ─────────────────────────────────────────────────
        /// <summary>Validate an email address for deliverability and risk.</summary>
        Task<EmailResponse> ValidateEmailAsync(EmailRequest request, CancellationToken cancellationToken = default);
        /// <summary>Validate a phone number against carrier databases.</summary>
        Task<PhoneResponse> ValidatePhoneAsync(PhoneRequest request, CancellationToken cancellationToken = default);

        // ── Business Registration ─────────────────────────────────────────
        /// <summary>Look up official business registration records. Server returns a list.</summary>
        Task<IReadOnlyList<BusinessRegistrationResponse>> LookupBusinessRegistrationAsync(BusinessRegistrationRequest request, CancellationToken cancellationToken = default);

        // ── Peppol ────────────────────────────────────────────────────────
        /// <summary>Validate a Peppol participant id against ISO 6523 ICD schemes.</summary>
        Task<PeppolResponse> ValidatePeppolAsync(PeppolRequest request, CancellationToken cancellationToken = default);
        /// <summary>List all supported Peppol ICD schemes.</summary>
        Task<IReadOnlyList<PeppolScheme>> GetPeppolSchemesAsync(CancellationToken cancellationToken = default);

        // ── Sanctions / PEP / Directors ───────────────────────────────────
        /// <summary>Screen against global sanctions lists (OFAC, EU, UN, UK HMT). Returns one entry per matched provider.</summary>
        Task<IReadOnlyList<SanctionsResponse>> CheckSanctionsAsync(SanctionsRequest request, CancellationToken cancellationToken = default);
        /// <summary>Screen against politically-exposed-person databases. Returns one entry per matched provider.</summary>
        Task<IReadOnlyList<PepResponse>> ScreenPepAsync(PepRequest request, CancellationToken cancellationToken = default);
        /// <summary>Check for disqualified directors.</summary>
        Task<DirectorsResponse> CheckDirectorsAsync(DirectorsRequest request, CancellationToken cancellationToken = default);

        // ── EPA Prosecution ───────────────────────────────────────────────
        /// <summary>Screen against EPA criminal-prosecution records. Server returns a list.</summary>
        Task<IReadOnlyList<EpaResponse>> CheckEpaProsecutionAsync(EpaRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up EPA criminal-prosecution details. Server returns a single <see cref="EpaLookupResponse"/> (DTO <c>EPALookupResponse</c>).</summary>
        Task<EpaLookupResponse> LookupEpaProsecutionAsync(EpaRequest request, CancellationToken cancellationToken = default);

        // ── Healthcare ────────────────────────────────────────────────────
        /// <summary>Screen against healthcare-provider exclusion lists (validate). Server returns a list.</summary>
        Task<IReadOnlyList<HealthcareExclusionResponse>> CheckHealthcareExclusionAsync(HealthcareExclusionRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up healthcare-provider exclusion details. Server returns a single <see cref="HealthcareExclusionLookupResponse"/> (DTO <c>HealthCareLookupResponse</c>) wrapping <c>HealthCareLookupEntity[]</c>.</summary>
        Task<HealthcareExclusionLookupResponse> LookupHealthcareExclusionAsync(HealthcareExclusionRequest request, CancellationToken cancellationToken = default);
        /// <summary>
        /// Look up extended health-care provider details. Requires <see cref="HealthcareLookupRequest.NetworkEntityId"/>
        /// (server constraint: <c>[Required]</c> + 18 chars).
        /// </summary>
        Task<HealthcareExclusionResponse> LookupHealthcareAsync(HealthcareLookupRequest request, CancellationToken cancellationToken = default);

        // ── Risk & Financial ──────────────────────────────────────────────
        /// <summary>Check whether a company has filed for bankruptcy. Sent to <c>/api/risk/riskcontrol</c> (returns a single object).</summary>
        Task<RiskControlResponse> CheckBankruptcyRiskAsync(BankruptcyRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up commercial credit score. Sent to <c>/api/risk/riskcontrol</c> (returns a single object).</summary>
        Task<RiskControlResponse> LookupCreditScoreAsync(CreditScoreRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up payment failure rate / risk classification. Sent to <c>/api/risk/riskcontrol</c> (returns a single object).</summary>
        Task<RiskControlResponse> LookupFailRateAsync(FailRateRequest request, CancellationToken cancellationToken = default);
        /// <summary>Assess entity fraud risk and adverse media.</summary>
        Task<EntityRiskResponse> AssessEntityRiskAsync(EntityRiskRequest request, CancellationToken cancellationToken = default);
        /// <summary>Comprehensive credit analysis on a business entity. Server returns a list.</summary>
        Task<IReadOnlyList<CreditAnalysisResponse>> LookupCreditAnalysisAsync(CreditAnalysisRequest request, CancellationToken cancellationToken = default);

        // ── ESG & Cybersecurity ───────────────────────────────────────────
        /// <summary>Look up ESG (Environmental, Social, Governance) scores.</summary>
        Task<IReadOnlyList<EsgResponse>> LookupEsgScoreAsync(EsgRequest request, CancellationToken cancellationToken = default);
        /// <summary>Domain cybersecurity / threat intelligence report.</summary>
        Task<DomainSecurityResponse> DomainSecurityReportAsync(DomainSecurityRequest request, CancellationToken cancellationToken = default);
        /// <summary>Check IP address quality and fraud risk.</summary>
        Task<IpQualityResponse> CheckIpQualityAsync(IpQualityRequest request, CancellationToken cancellationToken = default);

        // ── Corporate Structure ───────────────────────────────────────────
        /// <summary>Look up beneficial ownership for corporate transparency. Server returns <c>List&lt;BeneficialOwnershipLookupResponse&gt;</c>.</summary>
        Task<IReadOnlyList<BeneficialOwnershipResponse>> LookupBeneficialOwnershipAsync(BeneficialOwnershipRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up corporate hierarchy (US only). Server returns a list.</summary>
        Task<IReadOnlyList<CorporateHierarchyResponse>> LookupCorporateHierarchyAsync(CorporateHierarchyRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up a DUNS number. Server returns a list.</summary>
        Task<IReadOnlyList<DunsResponse>> LookupDunsAsync(DunsRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up parent/child company hierarchy.</summary>
        Task<HierarchyResponse> LookupHierarchyAsync(HierarchyRequest request, CancellationToken cancellationToken = default);

        // ── Industry Specific ─────────────────────────────────────────────
        /// <summary>Validate a US National Provider Identifier.</summary>
        Task<NpiResponse> ValidateNpiAsync(NpiRequest request, CancellationToken cancellationToken = default);
        /// <summary>Validate a healthcare supplier via Medpass.</summary>
        Task<MedpassResponse> ValidateMedpassAsync(MedpassRequest request, CancellationToken cancellationToken = default);
        /// <summary>USDOT/FMCSA motor carrier safety lookup. Server returns <c>List&lt;DOTMotorCarrierResponse&gt;</c>.</summary>
        Task<IReadOnlyList<DotCarrierResponse>> LookupDotCarrierAsync(DotCarrierRequest request, CancellationToken cancellationToken = default);
        /// <summary>Validate Indian identity documents (Driver License, Voter Registration).</summary>
        Task<IndiaIdentityResponse> ValidateIndiaIdentityAsync(IndiaIdentityRequest request, CancellationToken cancellationToken = default);

        // ── Certification ─────────────────────────────────────────────────
        /// <summary>Validate a business certification (MBE, WBE, DBE, ...).</summary>
        Task<CertificationResponse> ValidateCertificationAsync(CertificationValidateRequest request, CancellationToken cancellationToken = default);
        /// <summary>Look up business certifications. Server returns a list.</summary>
        Task<IReadOnlyList<CertificationLookupResponse>> LookupCertificationAsync(CertificationRequest request, CancellationToken cancellationToken = default);

        // ── Business Classification ───────────────────────────────────────
        /// <summary>Look up NAICS / SIC business classification codes. Server returns a list.</summary>
        Task<IReadOnlyList<BusinessClassificationResponse>> LookupBusinessClassificationAsync(BusinessClassificationRequest request, CancellationToken cancellationToken = default);
        /// <summary>List NAICS industry codes (browse / range query).</summary>
        Task<IReadOnlyList<IndustryCodeResponse>> GetNaicsCodesAsync(IndustryCodesRequest request, CancellationToken cancellationToken = default);
        /// <summary>List SIC industry codes (browse / range query).</summary>
        Task<IReadOnlyList<IndustryCodeResponse>> GetSicCodesAsync(IndustryCodesRequest request, CancellationToken cancellationToken = default);

        // ── Financial Operations ──────────────────────────────────────────
        /// <summary>Analyze payment terms for early-pay discount opportunities.</summary>
        Task<PaymentTermsResponse> AnalyzePaymentTermsAsync(PaymentTermsRequest request, CancellationToken cancellationToken = default);
        /// <summary>
        /// Look up FX exchange rates for specific dates.
        /// <para>
        /// <b>Internal endpoint:</b> the underlying <c>/api/currency/exchange-rates/{baseCurrency}</c>
        /// route is marked <c>ApiExplorerSettings(IgnoreApi=true)</c> on the server and may change
        /// without notice. Avoid in production code; the SDK exposes it for completeness.
        /// </para>
        /// </summary>
        [System.Obsolete("The /api/currency/exchange-rates/{baseCurrency} endpoint is internal "
                         + "(ApiExplorerSettings(IgnoreApi=true) on the server) and may change "
                         + "without notice. Avoid using this method in production code.")]
        Task<IReadOnlyList<CurrencyDayExchangeRates>> LookupExchangeRatesAsync(ExchangeRateRequest request, CancellationToken cancellationToken = default);

        // ── SAP Ariba Supplier ────────────────────────────────────────────
        /// <summary>Look up an SAP Ariba supplier profile by ANID. Server returns a list.</summary>
        Task<IReadOnlyList<AribaSupplierResponse>> LookupAribaSupplierAsync(AribaSupplierRequest request, CancellationToken cancellationToken = default);
        /// <summary>Validate an SAP Ariba supplier profile by ANID.</summary>
        Task<AribaSupplierResponse> ValidateAribaSupplierAsync(AribaSupplierRequest request, CancellationToken cancellationToken = default);

        // ── Gender ────────────────────────────────────────────────────────
        /// <summary>Predict gender from a person's name.</summary>
        Task<GenderResponse> IdentifyGenderAsync(GenderRequest request, CancellationToken cancellationToken = default);

        // ── Continuous Screening / Bulk ───────────────────────────────────
        /// <summary>
        /// Enroll an entity in continuous monitoring.
        /// <para>
        /// <b>Stub endpoint:</b> the underlying <c>/api/continuous-screening/screen</c> is currently
        /// implemented server-side as a placeholder returning HTTP 501 Not Implemented. The SDK
        /// exposes it for surface-area parity only; do not rely on it.
        /// </para>
        /// </summary>
        [System.Obsolete("The /api/continuous-screening/screen endpoint is a server-side stub "
                         + "currently returning HTTP 501. Included for SDK surface-area parity only.")]
        Task<ContinuousScreeningResponse> ScreenContinuousAsync(ContinuousScreeningRequest request, CancellationToken cancellationToken = default);
        /// <summary>Check the status of a previously submitted bulk job.</summary>
        Task<BulkStatusResponse> CheckBulkStatusAsync(BulkStatusRequest request, CancellationToken cancellationToken = default);

        // ── Reference Endpoints ───────────────────────────────────────────
        /// <summary>List all supported tax-format country / type combinations.</summary>
        Task<IReadOnlyList<SupportedTaxFormat>> GetSupportedTaxFormatsAsync(CancellationToken cancellationToken = default);
    }
}
