using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/duns-number-lookup</c>.</summary>
    public sealed class DunsRequest
    {
        /// <summary>DUNS number to look up. Required.</summary>
        public string? DunsNumber { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/duns-number-lookup</c>. Server returns
    /// <c>List&lt;DUNSNumberLookupResponse&gt;</c>; the SDK exposes the list via
    /// <see cref="IQubitOnClient.LookupDunsAsync"/>.
    /// </summary>
    public sealed class DunsResponse
    {
        /// <summary>Per-supplier detail items (provider-shape, opaque).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? DnbDirectSupplierDetailItems { get; set; }
        /// <summary>Per-row error array (provider-shape, opaque).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Error { get; set; }
        /// <summary>Server timestamp.</summary>
        public string? Timestamp { get; set; }
        /// <summary>HTTP status code echoed by the upstream.</summary>
        public int? Status { get; set; }
        /// <summary>Path echoed by the upstream.</summary>
        public string? Path { get; set; }

        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp.</summary>
        public DateTime? ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
