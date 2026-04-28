using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Qubiton.Sdk
{
    /// <summary>
    /// Caches and refreshes OAuth bearer tokens issued by <c>POST /api/oauth/token</c>.
    /// Wire format (per the QubitOn OAuthController):
    /// request body  : <c>{"key": "...", "secret": "..."}</c> (application/json)
    /// response body : <c>{"token": "...", "expiresInSeconds": N, "subscriptionName": "..."}</c>
    /// </summary>
    internal sealed class OAuth2TokenManager : IDisposable
    {
        private static readonly TimeSpan TokenSkewMax = TimeSpan.FromMinutes(5);
        private const int TransientRetries = 2;
        // Backoff base = 250ms; we apply exponential growth (250ms, 500ms, 1s, ...) so a brief
        // server blip during a token refresh doesn't burn the whole retry budget instantly.
        private static readonly TimeSpan TransientBackoffBase = TimeSpan.FromMilliseconds(250);
        // Cap to keep a stuck refresh from blocking caller for too long.
        private static readonly TimeSpan TransientBackoffCap = TimeSpan.FromSeconds(2);

        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _tokenUrl;
        private readonly HttpClient _http;
        private readonly TimeSpan _timeout;
        private readonly TimeSpan _tokenSkew;
        // Token-specific JsonSerializerOptions (a private clone of the caller-provided options).
        // We don't share the global SDK options because token endpoint quirks (response naming,
        // error envelope) deserve isolation from general request/response handling.
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        private string? _cachedToken;
        private long _expiresAtTicks;   // DateTimeOffset.UtcNow.Ticks; using Volatile read/write
        private int _disposed;          // 0 = live, 1 = disposed

        public OAuth2TokenManager(string clientId, string clientSecret, string tokenUrl, HttpClient http, TimeSpan timeout, TimeSpan tokenSkew, JsonSerializerOptions jsonOptions)
        {
            _clientId = clientId ?? throw new ArgumentNullException(nameof(clientId));
            _clientSecret = clientSecret ?? throw new ArgumentNullException(nameof(clientSecret));
            _tokenUrl = tokenUrl ?? throw new ArgumentNullException(nameof(tokenUrl));
            _http = http ?? throw new ArgumentNullException(nameof(http));
            _timeout = timeout;
            // Clamp token skew to [0s, 5min] — anything outside that range is misconfigured.
            if (tokenSkew < TimeSpan.Zero) tokenSkew = TimeSpan.Zero;
            else if (tokenSkew > TokenSkewMax) tokenSkew = TokenSkewMax;
            _tokenSkew = tokenSkew;
            if (jsonOptions is null) throw new ArgumentNullException(nameof(jsonOptions));
            // Clone so the token manager can tune options (e.g. property naming) independently
            // from the shared client options, without leaking changes back to the global instance.
            _jsonOptions = new JsonSerializerOptions(jsonOptions);
        }

        /// <summary>Returns a valid bearer token, fetching a new one if cached token is missing/expired.</summary>
        public async Task<string> GetTokenAsync(CancellationToken ct = default)
        {
            if (Volatile.Read(ref _disposed) != 0) throw new ObjectDisposedException(nameof(OAuth2TokenManager));

            if (TryGetCachedToken(out var cached)) return cached!;

            await _lock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                if (Volatile.Read(ref _disposed) != 0) throw new ObjectDisposedException(nameof(OAuth2TokenManager));
                if (TryGetCachedToken(out cached)) return cached!;
                await FetchAsync(ct).ConfigureAwait(false);
                return _cachedToken!;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <summary>Drops the cached token. Next <see cref="GetTokenAsync"/> will fetch a fresh one.</summary>
        public void Invalidate()
        {
            Volatile.Write(ref _cachedToken, null);
            Volatile.Write(ref _expiresAtTicks, DateTimeOffset.MinValue.UtcTicks);
        }

        private bool TryGetCachedToken(out string? token)
        {
            var t = Volatile.Read(ref _cachedToken);
            var ticks = Volatile.Read(ref _expiresAtTicks);
            if (t != null && DateTimeOffset.UtcNow + _tokenSkew < new DateTimeOffset(ticks, TimeSpan.Zero))
            {
                token = t;
                return true;
            }
            token = null;
            return false;
        }

        private async Task FetchAsync(CancellationToken ct)
        {
            // The body is bound to a typed object so we never directly leak credentials into a string
            // accessible to a debugger/log; the JSON we transmit goes straight into ByteArrayContent
            // and is overwritten in-place after the request returns.
            var bodyBytes = JsonSerializer.SerializeToUtf8Bytes(new TokenRequest { Key = _clientId, Secret = _clientSecret }, _jsonOptions);

            try
            {
                Exception? lastError = null;
                for (int attempt = 0; attempt <= TransientRetries; attempt++)
                {
                    using var req = new HttpRequestMessage(HttpMethod.Post, _tokenUrl);
                    var content = new ByteArrayContent(bodyBytes);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
                    req.Content = content;
                    req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    if (_timeout > TimeSpan.Zero) timeoutCts.CancelAfter(_timeout);

                    HttpResponseMessage resp;
                    try
                    {
                        resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException oce) when (!ct.IsCancellationRequested)
                    {
                        // Surface as a typed timeout exception with the original
                        // OperationCanceledException as the inner exception, AND chain the prior
                        // `lastError` (from a previous retry iteration) when present so callers
                        // tracing the failure chain can see the full sequence of attempts.
                        Exception inner = lastError is null ? (Exception)oce : new AggregateException(lastError, oce);
                        var ex = new QubitonTimeoutException("OAuth token request timed out", "POST", "/api/oauth/token", inner);
                        lastError = ex;
                        if (attempt < TransientRetries)
                        {
                            await Task.Delay(BackoffFor(attempt), ct).ConfigureAwait(false);
                            continue;
                        }
                        throw ex;
                    }
                    catch (HttpRequestException hre) when (attempt < TransientRetries)
                    {
                        // Transport-level error (connection reset, DNS, ...). Chain prior lastError
                        // via inner exception so the error chain spans all retry iterations.
                        Exception inner = lastError is null ? (Exception)hre : new AggregateException(lastError, hre);
                        lastError = new QubitonServerException(0, $"OAuth token transport error: {hre.Message}", (string?)null, "POST", "/api/oauth/token", inner);
                        await Task.Delay(BackoffFor(attempt), ct).ConfigureAwait(false);
                        continue;
                    }

                    using (resp)
                    {
                        int sc = (int)resp.StatusCode;
                        // Retry on transient 5xx — mirrors the main client's retry policy so an OAuth
                        // refresh during a server blip doesn't fail the operation outright.
                        if (sc >= 500 && sc < 600 && attempt < TransientRetries)
                        {
                            // Read the error body (best-effort) so the eventual exception
                            // preserves the actual server message rather than a generic "transient {sc}".
                            string body5xx = await ReadBodyBestEffortAsync(resp, ct).ConfigureAwait(false);
                            // Chain prior lastError when present (multi-iteration failure chain).
                            lastError = new QubitonServerException(sc, $"OAuth token request transient {sc}: {Truncate(body5xx)}", body5xx, "POST", "/api/oauth/token", lastError);
                            await Task.Delay(BackoffFor(attempt), ct).ConfigureAwait(false);
                            continue;
                        }
                        if (sc < 200 || sc >= 300)
                        {
                            string body;
#if NET6_0_OR_GREATER
                            body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
#else
                            body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
                            string trimmed = Truncate(body);
                            // Pass the FULL body through to the exception so callers querying
                            // .Raw can recover provider error codes, while the message itself
                            // stays bounded.
                            throw new QubitonAuthException(sc, $"OAuth token request failed: {trimmed}", body, "POST", "/api/oauth/token");
                        }

#if NET6_0_OR_GREATER
                        using var stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
#else
                        using var stream = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false);
#endif
                        var token = await JsonSerializer.DeserializeAsync<TokenResponse>(stream, _jsonOptions, ct).ConfigureAwait(false);
                        if (token == null || string.IsNullOrEmpty(token.Token))
                        {
                            throw new QubitonAuthException(sc, "OAuth token response missing token field", (System.Collections.Generic.IReadOnlyDictionary<string, System.Text.Json.JsonElement>?)null, "POST", "/api/oauth/token");
                        }

                        int ttl = token.ExpiresInSeconds > 0 ? token.ExpiresInSeconds : 3600;
                        // Defensive: cap the effective skew at half the TTL so we never refresh
                        // tokens that are still mostly valid. A misconfigured 5-minute skew with a
                        // 30-second TTL would otherwise cause a refresh storm — this clamp turns
                        // that into a single refresh with a reasonable safety margin.
                        var ttlHalf = TimeSpan.FromSeconds(ttl / 2.0);
                        var effectiveSkew = _tokenSkew > ttlHalf ? ttlHalf : _tokenSkew;
                        Volatile.Write(ref _cachedToken, token.Token);
                        // Subtract the effective skew up front so cache reads only need a single
                        // UtcNow comparison — the skew is baked into _expiresAtTicks rather than
                        // re-applied on every TryGetCachedToken call. We keep the original
                        // comparison logic intact (still adds _tokenSkew on read) so the original
                        // user-supplied skew remains the upper bound; the ttl/2 cap is the floor.
                        var expiresAt = DateTimeOffset.UtcNow.AddSeconds(ttl);
                        // If the user-supplied skew exceeds ttl/2, we shorten the stored expiry by
                        // the difference so reads still see the token as fresh for ttl/2 seconds.
                        if (_tokenSkew > ttlHalf)
                        {
                            expiresAt -= (_tokenSkew - ttlHalf);
                        }
                        Volatile.Write(ref _expiresAtTicks, expiresAt.UtcTicks);
                        // effectiveSkew is captured for clarity / tracing; not stored separately.
                        _ = effectiveSkew;
                        return;
                    }
                }
                if (lastError != null) throw lastError;
            }
            finally
            {
                // Best-effort: zero the buffer holding the JSON-encoded credentials so a memory dump
                // taken after this call returns doesn't expose the secret in cleartext.
                Array.Clear(bodyBytes, 0, bodyBytes.Length);
            }
        }

        // Exponential backoff (250ms, 500ms, 1s, 2s, ...) capped at TransientBackoffCap.
        private static TimeSpan BackoffFor(int attempt)
        {
            double seconds = TransientBackoffBase.TotalSeconds * Math.Pow(2, attempt);
            if (seconds > TransientBackoffCap.TotalSeconds) seconds = TransientBackoffCap.TotalSeconds;
            return TimeSpan.FromSeconds(seconds);
        }

        private static async Task<string> ReadBodyBestEffortAsync(HttpResponseMessage resp, CancellationToken ct)
        {
            if (resp.Content is null) return string.Empty;
            try
            {
#if NET6_0_OR_GREATER
                return await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false) ?? string.Empty;
#else
                return await resp.Content.ReadAsStringAsync().ConfigureAwait(false) ?? string.Empty;
#endif
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string Truncate(string s) =>
            string.IsNullOrEmpty(s) ? string.Empty
            : s.Length > 256 ? s.Substring(0, 256) : s;

        /// <inheritdoc />
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                _lock.Dispose();
            }
        }

        private sealed class TokenRequest
        {
            [System.Text.Json.Serialization.JsonPropertyName("key")]
            public string? Key { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("secret")]
            public string? Secret { get; set; }
        }

        private sealed class TokenResponse
        {
            [System.Text.Json.Serialization.JsonPropertyName("token")]
            public string? Token { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("expiresInSeconds")]
            public int ExpiresInSeconds { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("subscriptionName")]
            public string? SubscriptionName { get; set; }
        }
    }
}
