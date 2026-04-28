using System;

namespace Qubiton.Sdk
{
    /// <summary>
    /// Configuration for <see cref="QubitOnClient"/>.
    /// Provide either <see cref="ApiKey"/> OR (<see cref="ClientId"/> + <see cref="ClientSecret"/>) — not both.
    /// </summary>
    public sealed class QubitOnClientOptions
    {
        /// <summary>QubitOn subscription API key (starts with <c>svm</c>). Sent as the <c>apikey</c> header.</summary>
        public string? ApiKey { get; set; }

        /// <summary>OAuth client/subscription key. Used together with <see cref="ClientSecret"/>.</summary>
        public string? ClientId { get; set; }

        /// <summary>OAuth client/consumer secret. Used together with <see cref="ClientId"/>.</summary>
        public string? ClientSecret { get; set; }

        /// <summary>OAuth token endpoint. Defaults to <c>{BaseUrl}/api/oauth/token</c>. Must be HTTPS.</summary>
        public string? TokenUrl { get; set; }

        /// <summary>API base URL. Defaults to <c>https://api.qubiton.com</c>.</summary>
        public string? BaseUrl { get; set; }

        /// <summary>Per-request timeout. Default: 30 seconds.</summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Maximum number of attempts (initial + retries) for transient failures (5xx, 429, 408, transport errors).
        /// Default: 3 (one initial + two retries).
        /// </summary>
        /// <remarks>
        /// Despite the legacy property name, the value represents <i>total attempts</i>, not retries-only.
        /// A value of <c>1</c> disables retries entirely. Values below <c>1</c> are clamped to <c>1</c>.
        /// </remarks>
        public int MaxRetries { get; set; } = 3;

        /// <summary>
        /// Maximum backoff delay between retries (cap on exponential backoff). Default: 30 seconds.
        /// Values above 30 seconds are clamped to 30 seconds.
        /// </summary>
        public TimeSpan MaxBackoff { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Optional value sent as the required <c>RequestedByClient</c> field on every request body.
        /// When unset, the SDK defaults to its own user-agent string. Server-side <c>RequestedByClient</c>
        /// is constrained to 350 characters; longer values are truncated by the SDK before sending.
        /// </summary>
        public string? RequestedByClient { get; set; }

        /// <summary>
        /// Skew applied when deciding whether a cached OAuth token is still valid. The token is
        /// refreshed when its expiry is within <see cref="OAuth2TokenSkew"/> of the current time.
        /// Clamped to <c>[0s, 5min]</c>. Default: 30 seconds.
        /// </summary>
        public TimeSpan OAuth2TokenSkew { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Maximum simultaneous connections per server for the SDK-owned <c>HttpClient</c>
        /// (only applies when the SDK creates the client and the runtime is <c>net6.0</c> or
        /// newer where <c>SocketsHttpHandler.MaxConnectionsPerServer</c> is available). Ignored on
        /// <c>netstandard2.0</c>. Default: 100.
        /// </summary>
        public int MaxConnectionsPerServer { get; set; } = 100;

        /// <summary>
        /// Optional idempotency key sent as the <c>X-Idempotency-Key</c> header on every request.
        /// <para>
        /// <b>WARNING:</b> A process-wide constant key is rarely what you want — a single value
        /// shared across operations causes the server to dedupe every request to the same key,
        /// which is almost always a bug. Prefer <see cref="GenerateIdempotencyKeyPerRequest"/>
        /// for retry-safe mutation endpoints. Use this constant ONLY when you intentionally want
        /// every call to share an idempotency token (e.g. you're externally batching).
        /// </para>
        /// </summary>
        public string? IdempotencyKey { get; set; }

        /// <summary>
        /// When <c>true</c>, the SDK generates a fresh GUID idempotency key per outbound request
        /// (and per attempt — retries reuse the same key so the server can dedupe them). Takes
        /// precedence over <see cref="IdempotencyKey"/>. Default: <c>false</c>. Recommended for
        /// retry-safe POST endpoints (webhook setup, subscription create, etc.).
        /// </summary>
        public bool GenerateIdempotencyKeyPerRequest { get; set; }
    }
}
