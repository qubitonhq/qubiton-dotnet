using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/paymentterms/validate</c>.
    /// <para>
    /// Numeric fields are nullable so callers can distinguish "field omitted" from "field=0".
    /// The server treats an omitted value differently from an explicit zero (the former skips
    /// the input from the impact computation; the latter pins it to zero).
    /// </para>
    /// </summary>
    public sealed class PaymentTermsRequest
    {
        /// <summary>Current pay term in days. <c>null</c> = omit; <c>0</c> = explicit zero.</summary>
        public double? CurrentPayTerm { get; set; }
        /// <summary>Annual spend with the vendor. <c>null</c> = omit.</summary>
        public double? AnnualSpend { get; set; }
        /// <summary>Average days to pay. <c>null</c> = omit.</summary>
        public double? AvgDaysPay { get; set; }
        /// <summary>Early-pay discount savings rate. <c>null</c> = omit.</summary>
        public double? SavingsRate { get; set; }
        /// <summary>Threshold to apply. <c>null</c> = omit.</summary>
        public double? Threshold { get; set; }
        /// <summary>Vendor name.</summary>
        public string? VendorName { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Response for <c>POST /api/paymentterms/validate</c>. Mirrors canonical <c>PaymentTermsResponse</c>.</summary>
    public sealed class PaymentTermsResponse
    {
        /// <summary>Vendor name.</summary>
        public string? VendorName { get; set; }
        /// <summary>Vendor matchkey.</summary>
        public string? VendorMK { get; set; }
        /// <summary>Country.</summary>
        public string? Country { get; set; }
        /// <summary>Pay term net days at the requested percentile.</summary>
        public double PayTermNetDaysByPercentile { get; set; }
        /// <summary>Per-pay-term impact / savings report.</summary>
        public IReadOnlyList<PaymentTermsReportRow>? Report { get; set; }
        /// <summary>Pay-term distribution arrays (vendor / country / all / output).</summary>
        public PaymentTermsDistribution? PayTermDistribution { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One row in the pay-terms report.</summary>
    public sealed class PaymentTermsReportRow
    {
        /// <summary>Pay term in days.</summary>
        public double PayTerm { get; set; }
        /// <summary>Impact value.</summary>
        public double Impact { get; set; }
        /// <summary>Working-capital impact (string per server).</summary>
        public string? WCImpact { get; set; }
        /// <summary>Estimated savings (string per server).</summary>
        public string? Savings { get; set; }
    }

    /// <summary>Pay-term distribution arrays (one entry per index).</summary>
    public sealed class PaymentTermsDistribution
    {
        /// <summary>Index axis values.</summary>
        public IReadOnlyList<double>? Index { get; set; }
        /// <summary>Vendor distribution.</summary>
        public IReadOnlyList<double>? Vendor { get; set; }
        /// <summary>Country distribution.</summary>
        public IReadOnlyList<double>? Country { get; set; }
        /// <summary>Aggregate distribution across all peers.</summary>
        public IReadOnlyList<double>? All { get; set; }
        /// <summary>Output distribution.</summary>
        public IReadOnlyList<double>? Output { get; set; }
    }
}
