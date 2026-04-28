using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/inidentity/validate</c>. Mirrors the canonical
    /// <c>INIdentityRequest</c> (extends <c>BaseTaxRequest</c>).
    /// </summary>
    public sealed class IndiaIdentityRequest
    {
        /// <summary>Identity number to validate. Required.</summary>
        public string? IdentityNumber { get; set; }
        /// <summary>Identity number type — typically <c>Driver License</c> or <c>Voter Registration</c>. Required.</summary>
        public string? IdentityNumberType { get; set; }
        /// <summary>Holder name (cross-check). Sent as <c>EntityName</c> per <c>BaseTaxRequest</c>.</summary>
        public string? EntityName { get; set; }
        /// <summary>ISO country (always <c>IN</c> for this endpoint, but server still requires it).</summary>
        public string? Country { get; set; }
        /// <summary>Holder date of birth (YYYY-MM-DD). Required for Driver License validation.</summary>
        [JsonPropertyName("dob")]
        public string? Dob { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/inidentity/validate</c>. Mirrors the canonical
    /// <c>INIdentityResponse</c> (extends <c>BaseTaxResponse</c>) — all <see cref="TaxResponse"/>
    /// fields are present.
    /// </summary>
    public sealed class IndiaIdentityResponse
    {
        /// <summary>Identity number validation identifier.</summary>
        public long IdentityNumberValidationID { get; set; }
        /// <summary>Identity number type echoed from request.</summary>
        public string? IdentityNumberType { get; set; }
        /// <summary>Identity number echoed from request.</summary>
        public string? IdentityNumber { get; set; }
        /// <summary>Resolved entity name from the authority.</summary>
        public string? EntityName { get; set; }
        /// <summary>Requested-by IP address (server echo).</summary>
        public string? RequestedByIPAddress { get; set; }
        /// <summary>Address from the authority.</summary>
        public AddressResponse? TaxAddress { get; set; }
        /// <summary>Business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>QubitOn-resolved entity type.</summary>
        public string? SmartvmBusinessEntityType { get; set; }
        /// <summary>Tax / identity additional info (entity name / type match flags).</summary>
        public TaxAdditionalInfo? TaxAdditionalInfo { get; set; }
        /// <summary>Sub-section identifier.</summary>
        public int? SubSection { get; set; }
        /// <summary>Sub-section code.</summary>
        public string? SubSectionCode { get; set; }
        /// <summary>Sub-section description.</summary>
        public string? SubSectionDescription { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
