using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/pep/lookup</c>.</summary>
    public sealed class PepRequest
    {
        /// <summary>Person / organization name to screen. Required.</summary>
        public string? Name { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Response for <c>POST /api/pep/lookup</c>.</summary>
    public sealed class PepResponse
    {
        /// <summary>Matched politically-exposed persons.</summary>
        public IReadOnlyList<PepPerson>? Persons { get; set; }
        /// <summary>Matched organizations.</summary>
        public IReadOnlyList<PepOrganization>? Organizations { get; set; }
        /// <summary>Membership records linking persons to organizations.</summary>
        public IReadOnlyList<PepMember>? Members { get; set; }
        /// <summary>Geographic areas referenced.</summary>
        public IReadOnlyList<PepArea>? Areas { get; set; }
        /// <summary>
        /// Relatives and Close Associates (RCA) — embedded from the extended PEP catalog.
        /// Populated only for premium PEP catalog clients with the corresponding entitlement.
        /// </summary>
        public IReadOnlyList<RcaPersonResponse>? RelativesAndAssociates { get; set; }
        /// <summary>Match confidence score (server type: <c>double</c>, non-nullable).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp (server returns <c>DateTime</c>).</summary>
        public DateTime? ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// RCA (Relative or Close Associate) person record returned in <see cref="PepResponse.RelativesAndAssociates"/>
    /// (and also in prohibited-list responses when entitled).
    /// </summary>
    public sealed class RcaPersonResponse
    {
        /// <summary>Extended PEP catalog profile id.</summary>
        public string? ProfileId { get; set; }
        /// <summary>Full name of the RCA person.</summary>
        public string? Name { get; set; }
        /// <summary>Relationship type (Wife, Husband, Business Associate, ...).</summary>
        public string? RelationshipType { get; set; }
        /// <summary>Relationship status (Current, Former).</summary>
        public string? RelationshipStatus { get; set; }
        /// <summary>Whether this person is also a PEP.</summary>
        public bool IsPep { get; set; }
        /// <summary>Whether this person is on a prohibited / sanctions list.</summary>
        public bool IsProhibited { get; set; }
    }

    /// <summary>A politically-exposed person (PEP).</summary>
    public sealed class PepPerson
    {
        /// <summary>Person id.</summary>
        public string? Id { get; set; }
        /// <summary>Display name.</summary>
        public string? Name { get; set; }
        /// <summary>Sortable name.</summary>
        public string? SortName { get; set; }
        /// <summary>Given (first) name.</summary>
        public string? GivenName { get; set; }
        /// <summary>Family (last) name.</summary>
        public string? FamilyName { get; set; }
        /// <summary>Honorific prefix.</summary>
        public string? HonorificPrefix { get; set; }
        /// <summary>Gender.</summary>
        public string? Gender { get; set; }
        /// <summary>Date of birth.</summary>
        public string? BirthDate { get; set; }
        /// <summary>Date of death.</summary>
        public string? DeathDate { get; set; }
        /// <summary>Email address.</summary>
        public string? Email { get; set; }
        /// <summary>Image URL.</summary>
        public string? Image { get; set; }
        /// <summary>Contact details.</summary>
        public IReadOnlyList<PepContactDetail>? ContactDetails { get; set; }
        /// <summary>Identifiers (ID schemes + values).</summary>
        public IReadOnlyList<PepIdentifier>? PersonIdentifiers { get; set; }
        /// <summary>Reference URLs.</summary>
        public IReadOnlyList<PepLink>? PersonLinks { get; set; }
        /// <summary>Alternate names.</summary>
        public IReadOnlyList<PepOtherName>? PersonOtherNames { get; set; }
        /// <summary>Image references.</summary>
        public IReadOnlyList<PepImage>? PersonImages { get; set; }
    }

    /// <summary>An organization referenced by PEP data.</summary>
    public sealed class PepOrganization
    {
        /// <summary>Organization id.</summary>
        public string? Id { get; set; }
        /// <summary>Name.</summary>
        public string? Name { get; set; }
        /// <summary>Classification.</summary>
        public string? Classification { get; set; }
        /// <summary>Organization type.</summary>
        public string? OrganizationType { get; set; }
        /// <summary>Number of seats (for legislative bodies).</summary>
        public int? Seats { get; set; }
        /// <summary>Image URL.</summary>
        public string? Image { get; set; }
        /// <summary>Identifiers.</summary>
        public IReadOnlyList<PepIdentifier>? OrganizationIdentifiers { get; set; }
        /// <summary>Reference URLs.</summary>
        public IReadOnlyList<PepLink>? OrganizationLinks { get; set; }
        /// <summary>Alternate names.</summary>
        public IReadOnlyList<PepOtherName>? OrganizationOtherNames { get; set; }
    }

    /// <summary>Membership record linking a PEP to an organization or area.</summary>
    public sealed class PepMember
    {
        /// <summary>Person id.</summary>
        public string? PersonId { get; set; }
        /// <summary>Organization id.</summary>
        public string? OrganizationId { get; set; }
        /// <summary>Area id.</summary>
        public string? AreaId { get; set; }
        /// <summary>Role.</summary>
        public string? Role { get; set; }
        /// <summary>Term start date.</summary>
        public string? StartDate { get; set; }
        /// <summary>Term end date.</summary>
        public string? EndDate { get; set; }
        /// <summary>Legislative-period id.</summary>
        public string? LegislativePeriodId { get; set; }
        /// <summary>"On behalf of" id (e.g. political party).</summary>
        public string? OnBehalfOfId { get; set; }
        /// <summary>Source URLs.</summary>
        public IReadOnlyList<PepLink>? Sources { get; set; }
    }

    /// <summary>Geographic area referenced by PEP data.</summary>
    public sealed class PepArea
    {
        /// <summary>Area id.</summary>
        public string? Id { get; set; }
        /// <summary>Area name.</summary>
        public string? Name { get; set; }
        /// <summary>Area type.</summary>
        public string? AreaType { get; set; }
        /// <summary>Identifiers.</summary>
        public IReadOnlyList<PepIdentifier>? AreaIdentifiers { get; set; }
        /// <summary>Alternate names.</summary>
        public IReadOnlyList<PepOtherName>? AreaOtherNames { get; set; }
    }

    /// <summary>Contact channel for a PEP person.</summary>
    public sealed class PepContactDetail
    {
        /// <summary>Channel type (email, phone, ...).</summary>
        public string? ContactType { get; set; }
        /// <summary>Channel value.</summary>
        public string? Value { get; set; }
    }

    /// <summary>Identifier scheme + value pair.</summary>
    public sealed class PepIdentifier
    {
        /// <summary>Identifier value.</summary>
        public string? Identifier { get; set; }
        /// <summary>Identifier scheme.</summary>
        public string? Scheme { get; set; }
    }

    /// <summary>Reference URL with an optional note.</summary>
    public sealed class PepLink
    {
        /// <summary>URL.</summary>
        public string? Url { get; set; }
        /// <summary>Note.</summary>
        public string? Note { get; set; }
    }

    /// <summary>Alternate name (alias) for a PEP entity.</summary>
    public sealed class PepOtherName
    {
        /// <summary>Name.</summary>
        public string? Name { get; set; }
        /// <summary>Language tag.</summary>
        public string? Language { get; set; }
        /// <summary>Note.</summary>
        public string? Note { get; set; }
        /// <summary>Source.</summary>
        public string? Source { get; set; }
    }

    /// <summary>Image URL for a PEP person.</summary>
    public sealed class PepImage
    {
        /// <summary>URL.</summary>
        public string? Url { get; set; }
    }
}
