using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for EPA criminal-prosecution endpoints.</summary>
    public sealed class EpaRequest
    {
        /// <summary>Defendant / entity name.</summary>
        public string? Name { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>Fiscal year.</summary>
        public string? FiscalYear { get; set; }
    }

    /// <summary>Response item for the EPA criminal-prosecution validate endpoint.</summary>
    public sealed class EpaResponse
    {
        /// <summary>Internal prosecution-summary id.</summary>
        public long ProsecutionSummaryId { get; set; }
        /// <summary>Defendant name.</summary>
        public string? Name { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>Fiscal year.</summary>
        public string? Year { get; set; }
        /// <summary>Prosecution action / disposition.</summary>
        public string? Action { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/criminalprosecution/lookup</c> — single object wrapping a list of
    /// matched prosecution entities. Mirrors the canonical <c>EPALookupResponse</c> DTO.
    /// </summary>
    public sealed class EpaLookupResponse
    {
        /// <summary>Matched prosecution-summary entities.</summary>
        public IReadOnlyList<EpaLookupEntity>? EPALookupEntity { get; set; }
        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp.</summary>
        public DateTime ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One EPA prosecution entity returned inside <see cref="EpaLookupResponse.EPALookupEntity"/>.</summary>
    public sealed class EpaLookupEntity
    {
        /// <summary>Internal prosecution-summary id.</summary>
        public long ProsecutionSummaryId { get; set; }
        /// <summary>Defendant name.</summary>
        public string? Name { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>Fiscal year.</summary>
        public string? Year { get; set; }
        /// <summary>Prosecution action / disposition.</summary>
        public string? Action { get; set; }
    }
}
