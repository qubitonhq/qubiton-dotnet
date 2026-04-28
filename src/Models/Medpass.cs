using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/medpass/validate</c>. Mirrors canonical <c>MedpassRequest</c>.</summary>
    public sealed class MedpassRequest
    {
        /// <summary>Company id (server property name <c>ID</c>). Required.</summary>
        public string? ID { get; set; }
        /// <summary>Company identities (TIN/EIN/etc.).</summary>
        public IReadOnlyList<MedpassIdentity>? Identities { get; set; }
        /// <summary>Tax id (legacy — server marks for removal).</summary>
        public string? TaxID { get; set; }
        /// <summary>Business entity type. Required.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>DBA name.</summary>
        public string? CompanyNameDBA { get; set; }
        /// <summary>Legal company name.</summary>
        public string? LegalCompanyName { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>Postal code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Identity (type + value list) used inside <see cref="MedpassRequest.Identities"/>.</summary>
    public sealed class MedpassIdentity
    {
        /// <summary>Identity type (TIN, EIN, ...).</summary>
        public string? Type { get; set; }
        /// <summary>Identity numbers.</summary>
        public string[]? Numbers { get; set; }
    }

    /// <summary>Response for <c>POST /api/medpass/validate</c>. Mirrors canonical <c>MedpassResponse</c>.</summary>
    public sealed class MedpassResponse
    {
        /// <summary>Medpass status string.</summary>
        public string? Status { get; set; }
        /// <summary>Last update timestamp.</summary>
        public DateTime LastUpdatedDate { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
