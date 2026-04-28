using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Qubiton.Sdk
{
    /// <summary>
    /// Base exception for all errors raised by the QubitOn SDK while talking to the API.
    /// Holds the HTTP status code (zero if the request never reached the server) and the
    /// raw JSON body returned by the server, when present.
    /// </summary>
    public class QubitonException : Exception
    {
        // Held privately so we can lazily parse only on access. Avoids cloning a full JSON
        // tree per error when the caller only needs the message + status code.
        private readonly string? _rawBody;
        private IReadOnlyDictionary<string, JsonElement>? _raw;
        private readonly object _rawLock = new object();

        /// <summary>HTTP status code returned by the server. Zero when the request did not complete.</summary>
        public int StatusCode { get; }

        /// <summary>
        /// Raw JSON payload returned by the server, parsed as a dictionary. Empty if no body or unparseable.
        /// Lazily parsed on first access.
        /// </summary>
        public IReadOnlyDictionary<string, JsonElement> Raw
        {
            get
            {
                var snapshot = _raw;
                if (snapshot != null) return snapshot;

                lock (_rawLock)
                {
                    if (_raw != null) return _raw;
                    _raw = ParseRaw(_rawBody) ?? new Dictionary<string, JsonElement>();
                    return _raw;
                }
            }
        }

        /// <summary>The HTTP method used for the request that produced this exception, when known.</summary>
        public string? Method { get; }

        /// <summary>The request path that produced this exception, when known.</summary>
        public string? Path { get; }

        /// <summary>Initializes a new instance of <see cref="QubitonException"/>.</summary>
        public QubitonException(int statusCode, string message,
                                IReadOnlyDictionary<string, JsonElement>? raw = null,
                                string? method = null, string? path = null,
                                Exception? innerException = null)
            : base(BuildMessage(statusCode, message, method, path), innerException)
        {
            StatusCode = statusCode;
            _raw = raw;
            Method = method;
            Path = path;
        }

        /// <summary>
        /// Internal constructor that defers JSON parsing of the raw body until the
        /// <see cref="Raw"/> property is first accessed.
        /// </summary>
        internal QubitonException(int statusCode, string message,
                                  string? rawBody,
                                  string? method, string? path,
                                  Exception? innerException = null)
            : base(BuildMessage(statusCode, message, method, path), innerException)
        {
            StatusCode = statusCode;
            _rawBody = rawBody;
            Method = method;
            Path = path;
        }

        private static string BuildMessage(int statusCode, string message, string? method, string? path)
        {
            // No status code (request never reached the server) — drop the "[0]" prefix to keep
            // exception messages readable for transport / timeout / cancellation paths.
            if (statusCode == 0)
            {
                if (method is null && path is null) return message;
                return $"{method} {path}: {message}";
            }
            if (method is null && path is null) return $"[{statusCode}] {message}";
            return $"[{statusCode}] {method} {path}: {message}";
        }

        private static IReadOnlyDictionary<string, JsonElement>? ParseRaw(string? body)
        {
            if (string.IsNullOrEmpty(body)) return null;
            try
            {
                using var doc = JsonDocument.Parse(body!);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;
                var dict = new Dictionary<string, JsonElement>();
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    dict[prop.Name] = prop.Value.Clone();
                }
                return dict;
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>Thrown when the server rejects credentials (HTTP 401 or 403).</summary>
    public sealed class QubitonAuthException : QubitonException
    {
        /// <summary>Initializes a new instance of <see cref="QubitonAuthException"/>.</summary>
        public QubitonAuthException(int statusCode, string message,
                                    IReadOnlyDictionary<string, JsonElement>? raw = null,
                                    string? method = null, string? path = null)
            : base(statusCode, message, raw, method, path) { }

        internal QubitonAuthException(int statusCode, string message, string? rawBody, string? method, string? path)
            : base(statusCode, message, rawBody, method, path) { }
    }

    /// <summary>Thrown when the request hits a rate limit (HTTP 429).</summary>
    public sealed class QubitonRateLimitException : QubitonException
    {
        /// <summary>Suggested wait time before retrying, parsed from the <c>Retry-After</c> header.</summary>
        public TimeSpan RetryAfter { get; }

        /// <summary>Initializes a new instance of <see cref="QubitonRateLimitException"/>.</summary>
        public QubitonRateLimitException(TimeSpan retryAfter, string message,
                                         IReadOnlyDictionary<string, JsonElement>? raw = null,
                                         string? method = null, string? path = null)
            : base(429, message, raw, method, path)
        {
            RetryAfter = retryAfter;
        }

        internal QubitonRateLimitException(TimeSpan retryAfter, string message, string? rawBody, string? method, string? path)
            : base(429, message, rawBody, method, path)
        {
            RetryAfter = retryAfter;
        }
    }

    /// <summary>
    /// Thrown when the per-request timeout fires before the server responds. The inner exception
    /// (when present) is the <see cref="OperationCanceledException"/> raised by the linked
    /// <see cref="System.Threading.CancellationTokenSource"/> that enforced the timeout.
    /// </summary>
    public sealed class QubitonTimeoutException : QubitonException
    {
        /// <summary>Initializes a new instance of <see cref="QubitonTimeoutException"/>.</summary>
        public QubitonTimeoutException(string message,
                                       string? method = null, string? path = null,
                                       Exception? innerException = null)
            : base(0, message, (IReadOnlyDictionary<string, JsonElement>?)null, method, path, innerException) { }
    }

    /// <summary>Thrown when the server returns an HTTP 5xx response.</summary>
    public sealed class QubitonServerException : QubitonException
    {
        /// <summary>Initializes a new instance of <see cref="QubitonServerException"/>.</summary>
        public QubitonServerException(int statusCode, string message,
                                      IReadOnlyDictionary<string, JsonElement>? raw = null,
                                      string? method = null, string? path = null,
                                      Exception? innerException = null)
            : base(statusCode, message, raw, method, path, innerException) { }

        internal QubitonServerException(int statusCode, string message, string? rawBody,
                                        string? method, string? path, Exception? innerException = null)
            : base(statusCode, message, rawBody, method, path, innerException) { }
    }

    /// <summary>Thrown for HTTP 404 responses.</summary>
    public sealed class QubitonNotFoundException : QubitonException
    {
        /// <summary>Initializes a new instance of <see cref="QubitonNotFoundException"/>.</summary>
        public QubitonNotFoundException(string message,
                                        IReadOnlyDictionary<string, JsonElement>? raw = null,
                                        string? method = null, string? path = null)
            : base(404, message, raw, method, path) { }

        internal QubitonNotFoundException(string message, string? rawBody, string? method, string? path)
            : base(404, message, rawBody, method, path) { }
    }

    /// <summary>Thrown for HTTP 4xx (other than 401/403/404/429) responses — typically 400 Bad Request.</summary>
    public sealed class QubitonValidationException : QubitonException
    {
        /// <summary>Initializes a new instance of <see cref="QubitonValidationException"/>.</summary>
        public QubitonValidationException(int statusCode, string message,
                                          IReadOnlyDictionary<string, JsonElement>? raw = null,
                                          string? method = null, string? path = null)
            : base(statusCode, message, raw, method, path) { }

        internal QubitonValidationException(int statusCode, string message, string? rawBody, string? method, string? path)
            : base(statusCode, message, rawBody, method, path) { }
    }
}
