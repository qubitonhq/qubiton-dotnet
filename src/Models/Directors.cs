using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/disqualifieddirectors/validate</c>.
    /// Disqualified-director screening is keyed off person details — not company name.
    /// </summary>
    public sealed class DirectorsRequest
    {
        /// <summary>First name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Middle name.</summary>
        public string? MiddleName { get; set; }
        /// <summary>Last name.</summary>
        public string? LastName { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code (exactly 2 chars). Required.</summary>
        public string? Country { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/disqualifieddirectors/validate</c>. Mirrors the canonical
    /// <c>DisqualifiedDirectorResponse</c> DTO.
    /// </summary>
    public sealed class DirectorsResponse
    {
        /// <summary>Total matching records.</summary>
        public int TotalResults { get; set; }
        /// <summary>Per-role match details.</summary>
        public IReadOnlyList<DisqualifiedRole>? Roles { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One role / record returned by the disqualified-director endpoint.</summary>
    public sealed class DisqualifiedRole
    {
        /// <summary>First name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Middle name.</summary>
        public string? MiddleName { get; set; }
        /// <summary>Last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Internal disqualified-director id.</summary>
        public int DisqualifiedDirectorId { get; set; }
        /// <summary>Addresses associated with this role.</summary>
        public IReadOnlyList<AddressResponse>? Addresses { get; set; }
        /// <summary>Associated companies / persons.</summary>
        public DisqualifiedAssociations? Associations { get; set; }
        /// <summary>Disqualification criteria.</summary>
        public DisqualificationCriteria? DisqualificationCriteria { get; set; }
        /// <summary>Aliases.</summary>
        public DisqualifiedAliases? Aliases { get; set; }
    }

    /// <summary>Companies / persons associated with a disqualified-director record.</summary>
    public sealed class DisqualifiedAssociations
    {
        /// <summary>Associated company names.</summary>
        public IReadOnlyList<string>? CompanyNames { get; set; }
        /// <summary>Associated company numbers.</summary>
        public IReadOnlyList<string>? CompanyNumbers { get; set; }
        /// <summary>Associated person names.</summary>
        public IReadOnlyList<string>? PersonNames { get; set; }
    }

    /// <summary>Criteria under which a director was disqualified.</summary>
    public sealed class DisqualificationCriteria
    {
        /// <summary>Reason / type of disqualification.</summary>
        public string? Reason { get; set; }
        /// <summary>Section of the law.</summary>
        public string? Section { get; set; }
        /// <summary>Disqualification start date.</summary>
        public DateTime? StartDate { get; set; }
        /// <summary>Disqualification end date.</summary>
        public DateTime? EndDate { get; set; }
        /// <summary>Court that issued the order.</summary>
        public string? Court { get; set; }
        /// <summary>Free-text description.</summary>
        public string? Description { get; set; }
    }

    /// <summary>Aliases for a disqualified director.</summary>
    public sealed class DisqualifiedAliases
    {
        /// <summary>Forenames used.</summary>
        public IReadOnlyList<string>? Forenames { get; set; }
        /// <summary>Surnames used.</summary>
        public IReadOnlyList<string>? Surnames { get; set; }
        /// <summary>Other / combined aliases.</summary>
        public IReadOnlyList<string>? OtherNames { get; set; }
    }
}
