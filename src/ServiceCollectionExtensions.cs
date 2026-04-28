using System;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Qubiton.Sdk
{
    /// <summary>Dependency-injection helpers for registering <see cref="IQubitOnClient"/>.</summary>
    /// <remarks>
    /// <para>
    /// <b>Singleton lifetime + IHttpClientFactory:</b> the default <see cref="AddQubiton(IServiceCollection, Action{QubitOnClientOptions})"/>
    /// overload registers <see cref="IQubitOnClient"/> as a singleton. The <see cref="HttpClient"/>
    /// it holds is sourced from <see cref="IHttpClientFactory"/> AT CONSTRUCTION TIME and reused
    /// for the singleton's lifetime. Because <see cref="IHttpClientFactory"/>'s normal handler
    /// rotation only happens when a new <see cref="HttpClient"/> is constructed via
    /// <c>CreateClient</c>, a long-lived singleton holds the SAME underlying <see cref="HttpMessageHandler"/>
    /// for the lifetime of the host. In practice this is fine for short-running processes, but
    /// long-running services that must rotate DNS / TLS handshakes should pick the
    /// <see cref="ServiceLifetime.Scoped"/> or <see cref="ServiceLifetime.Transient"/> overload.
    /// </para>
    /// <para>
    /// <b>OAuth token-cache lifetime tradeoff:</b> the OAuth token cache lives inside the
    /// <see cref="QubitOnClient"/> instance, so its lifetime mirrors the registered DI lifetime.
    /// With the default <see cref="ServiceLifetime.Singleton"/>, exactly ONE token is cached for
    /// the lifetime of the host — token refresh happens at most once per <c>ExpiresInSeconds - skew</c>
    /// interval, which is the intended (and most efficient) behaviour. Switching to
    /// <see cref="ServiceLifetime.Scoped"/> means a fresh token cache PER REQUEST SCOPE: the SDK
    /// will perform a token-fetch round trip on the first call in every scope, multiplying load
    /// on <c>POST /api/oauth/token</c> by the request rate. Use Scoped only when you also need
    /// per-scope <see cref="HttpMessageHandler"/> rotation; otherwise prefer Singleton.
    /// <see cref="ServiceLifetime.Transient"/> is rarely correct — every resolution mints a new
    /// token cache and discards it, defeating caching entirely.
    /// </para>
    /// <para>
    /// <b>Dispose semantics:</b> the singleton's <see cref="QubitOnClient"/> does NOT own the
    /// <see cref="HttpClient"/> when it was supplied via factory; calling <see cref="System.IDisposable.Dispose"/>
    /// on the SDK client is safe but does not affect the underlying handler. Container disposal
    /// is the right teardown signal — when the host shuts down, the <see cref="IHttpClientFactory"/>
    /// disposes its handler pool and the SDK singleton is collected.
    /// </para>
    /// </remarks>
    public static class ServiceCollectionExtensions
    {
        private const string HttpClientName = "qubiton";

        /// <summary>
        /// Registers <see cref="IQubitOnClient"/> as a singleton, backed by an
        /// <see cref="IHttpClientFactory"/>-managed <see cref="HttpClient"/> so that
        /// the underlying handler is pooled per the host's defaults.
        /// </summary>
        /// <param name="services">The DI service collection.</param>
        /// <param name="configure">Callback that fills in the <see cref="QubitOnClientOptions"/>.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddQubiton(this IServiceCollection services, Action<QubitOnClientOptions> configure)
            => AddQubiton(services, configure, ServiceLifetime.Singleton);

        /// <summary>
        /// Registers <see cref="IQubitOnClient"/> with a caller-chosen lifetime
        /// (<see cref="ServiceLifetime.Singleton"/>, <see cref="ServiceLifetime.Scoped"/>,
        /// or <see cref="ServiceLifetime.Transient"/>). The underlying <see cref="HttpClient"/>
        /// is always managed by <see cref="IHttpClientFactory"/>, so the handler is pooled
        /// regardless of the chosen lifetime.
        /// </summary>
        /// <remarks>
        /// For Scoped / Transient lifetimes the factory builds a NEW <see cref="HttpClient"/>
        /// per resolution — the handler comes from the pooled <see cref="IHttpClientFactory"/>
        /// instance so socket reuse is preserved.
        /// </remarks>
        public static IServiceCollection AddQubiton(this IServiceCollection services, Action<QubitOnClientOptions> configure, ServiceLifetime lifetime)
        {
            if (services is null) throw new ArgumentNullException(nameof(services));
            if (configure is null) throw new ArgumentNullException(nameof(configure));

            // Configure once via the options system. The singleton resolves the same instance
            // through IOptions<T> rather than re-invoking `configure` (which could allocate new
            // dependencies on each call).
            services.AddOptions<QubitOnClientOptions>().Configure(configure);

            services.AddHttpClient(HttpClientName);

            IQubitOnClient Factory(IServiceProvider sp)
            {
                var opts = sp.GetRequiredService<IOptions<QubitOnClientOptions>>().Value;
                // Resolve the IHttpClientFactory ONCE at construction. For non-singleton
                // lifetimes the factory hands out a fresh HttpClient per resolution, which
                // implicitly picks up handler rotations. For the singleton case the same
                // HttpClient is reused — see the type-level remarks for the tradeoff.
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var http = factory.CreateClient(HttpClientName);
                // Do not mutate the factory-managed HttpClient. Per-request timeouts are
                // enforced inside QubitOnClient via a linked CancellationTokenSource.
                return new QubitOnClient(opts, http);
            }

            services.Add(new ServiceDescriptor(typeof(IQubitOnClient), Factory, lifetime));
            return services;
        }
    }
}
