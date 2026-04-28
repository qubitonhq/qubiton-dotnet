using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/currency/exchange-rates/{baseCurrency}</c>.
    /// The base currency goes in the URL; the body is a JSON array of dates.
    /// </summary>
    public sealed class ExchangeRateRequest
    {
        /// <summary>Base currency (e.g. <c>USD</c>). Required.</summary>
        public string? BaseCurrency { get; set; }
        /// <summary>
        /// Comma-separated list of ISO dates to query (the SDK splits + converts to a
        /// JSON array of <see cref="System.DateTime"/> values). Example: <c>2025-01-01,2025-02-01</c>.
        /// </summary>
        public string? Dates { get; set; }
    }

    /// <summary>One day's worth of exchange rates for a base currency.</summary>
    public sealed class CurrencyDayExchangeRates
    {
        /// <summary>Date the rates apply to.</summary>
        public System.DateTime Date { get; set; }
        /// <summary>Echoed base currency.</summary>
        public string? BaseCurrency { get; set; }
        /// <summary>Per-currency rates relative to the base.</summary>
        public IReadOnlyList<CurrencyExchangeRate>? ExchangeRates { get; set; }
    }

    /// <summary>One target-currency rate.</summary>
    public sealed class CurrencyExchangeRate
    {
        /// <summary>Currency exchange symbol (ISO 4217).</summary>
        public string? Currency { get; set; }
        /// <summary>Exchange rate relative to the base currency.</summary>
        public decimal Rate { get; set; }
        /// <summary>Data source (e.g. ECB, OANDA, Bank of Canada).</summary>
        public string? DataSource { get; set; }
    }
}
