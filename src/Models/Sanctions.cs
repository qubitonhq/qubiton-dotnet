using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/prohibited/lookup</c> — global sanctions screening
    /// (OFAC, EU, UN, UK HMT). Mirrors the canonical <c>ProhibitedListRequest</c> DTO.
    /// </summary>
    public sealed class SanctionsRequest
    {
        /// <summary>Entity name (company / organization). Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>DBA / trading names.</summary>
        public IReadOnlyList<string>? CompanyNameDBA { get; set; }
        /// <summary>Individual first name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Individual middle name.</summary>
        public string? MiddleName { get; set; }
        /// <summary>Individual last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Identity number (EIN, VAT, passport, etc.).</summary>
        public string? IdentityNumber { get; set; }
        /// <summary>Business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Request type — <c>Initial</c> or <c>Ongoing</c>/<c>Re-check</c>.</summary>
        public string? RequestType { get; set; }
        /// <summary>Pairs of identity type / number for additional matches.</summary>
        public IReadOnlyList<SanctionsIdentity>? IdentityId { get; set; }
        /// <summary>Per-address screening hints.</summary>
        public IReadOnlyList<SanctionsAddress>? Addresses { get; set; }
        /// <summary>Optional explicit list of source codes to screen against.</summary>
        public IReadOnlyList<string>? ProhibitedListSearchList { get; set; }
        /// <summary>Lookup type — typically <c>Entity</c> or <c>Individual</c>.</summary>
        public string? ProhibitedLookupType { get; set; }
        /// <summary>Match-score threshold (0.0–1.0).</summary>
        public double? Threshold { get; set; }
        /// <summary>Address line 1 (legacy convenience field).</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2 (legacy convenience field).</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>Address line 3 (legacy convenience field).</summary>
        public string? AddressLine3 { get; set; }
        /// <summary>State (legacy convenience field).</summary>
        public string? State { get; set; }
        /// <summary>City (legacy convenience field).</summary>
        public string? City { get; set; }
        /// <summary>Postal code (legacy convenience field).</summary>
        public string? PostalCode { get; set; }
        /// <summary>ISO country (legacy convenience field).</summary>
        public string? Country { get; set; }
    }

    /// <summary>Identity-type / number pair used inside <see cref="SanctionsRequest.IdentityId"/>.</summary>
    public sealed class SanctionsIdentity
    {
        /// <summary>Identity type (EIN, VAT, Passport, ...).</summary>
        public string? IdentityType { get; set; }
        /// <summary>Identity number.</summary>
        public string? IdentityNumber { get; set; }
    }

    /// <summary>Address used inside <see cref="SanctionsRequest.Addresses"/>.</summary>
    public sealed class SanctionsAddress
    {
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>Address line 3.</summary>
        public string? AddressLine3 { get; set; }
        /// <summary>State / region.</summary>
        public string? State { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>Postal code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>ISO country.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Response for <c>POST /api/prohibited/lookup</c>.</summary>
    public sealed class SanctionsResponse
    {
        /// <summary>Whether the entity matches any sanctions list.</summary>
        public bool IsMatch { get; set; }
        /// <summary>Aggregate description.</summary>
        public string? Description { get; set; }
        /// <summary>Per-list detail.</summary>
        public SanctionsAdditionalInfo? AdditionalInfo { get; set; }
        /// <summary>Source id.</summary>
        public int SourceId { get; set; }
        /// <summary>
        /// Match confidence score. Server <c>BaseLookupResponse.Score</c> is <c>double</c>;
        /// the SDK exposes it as <c>double?</c> because the per-row response can omit it.
        /// </summary>
        public double? Score { get; set; }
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

    /// <summary>Detailed per-sanctions-list match results.</summary>
    public sealed class SanctionsAdditionalInfo
    {
        /// <summary>Aggregate result code.</summary>
        public string? ResultCode { get; set; }
        /// <summary>Per-list match summaries.</summary>
        public IReadOnlyList<SanctionsListDetail>? Lists { get; set; }
    }

    /// <summary>Match summary for a specific sanctions list (OFAC SDN, EU CFSP, ...).</summary>
    public sealed class SanctionsListDetail
    {
        /// <summary>List code.</summary>
        public string? Code { get; set; }
        /// <summary>List name.</summary>
        public string? Name { get; set; }
        /// <summary>List description.</summary>
        public string? Description { get; set; }
        /// <summary>Total matched entries.</summary>
        public int? TotalMatches { get; set; }
        /// <summary>Entity-level match count.</summary>
        public int? EntityMatches { get; set; }
        /// <summary>Blocked-country match count.</summary>
        public int? BlockedCountryMatches { get; set; }
        /// <summary>When the list entry was added.</summary>
        public string? DateAdded { get; set; }
        /// <summary>Matched entities.</summary>
        public IReadOnlyList<SanctionsEntity>? Entities { get; set; }
    }

    /// <summary>A single sanctioned entity returned in match results.</summary>
    public sealed class SanctionsEntity
    {
        /// <summary>Entity id.</summary>
        public string? Id { get; set; }
        /// <summary>Entity number.</summary>
        public string? Number { get; set; }
        /// <summary>Maximum match score across the entity's records (server returns <c>decimal?</c>).</summary>
        public decimal? MaxScore { get; set; }
        /// <summary>First name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Middle name.</summary>
        public string? MiddleName { get; set; }
        /// <summary>Other name.</summary>
        public string? OtherName { get; set; }
        /// <summary>Whole name.</summary>
        public string? WholeName { get; set; }
        /// <summary>Whether an alias matched.</summary>
        public bool? HasAliasMatch { get; set; }
        /// <summary>Whether an address matched.</summary>
        public bool? HasAddressMatch { get; set; }
        /// <summary>Match score for this entity (server returns <c>decimal?</c>).</summary>
        public decimal? Score { get; set; }
        /// <summary>Entity type.</summary>
        public string? Type { get; set; }
        /// <summary>Sanctions programs (semicolon-separated codes).</summary>
        public string? Programs { get; set; }
        /// <summary>Free-text remarks.</summary>
        public string? Remarks { get; set; }
        /// <summary>Aliases.</summary>
        public IReadOnlyList<SanctionsEntityAlias>? Aliases { get; set; }
        /// <summary>Addresses.</summary>
        public IReadOnlyList<SanctionsEntityAddress>? Addresses { get; set; }
        /// <summary>Identifiers (ISIN, SWIFT/BIC, CUSIP, related program/list ids, ...).</summary>
        public IReadOnlyList<SanctionsEntityIdentifier>? Identifiers { get; set; }
        /// <summary>Related entities (parent, subsidiary, shareholder, associate, board member, ...).</summary>
        public IReadOnlyList<SanctionsEntityRelationship>? Relationships { get; set; }
        /// <summary>Country associations (citizenship, jurisdiction, sanctioned region, ...).</summary>
        public IReadOnlyList<SanctionsCountryInfo>? Countries { get; set; }
    }

    /// <summary>Identifier for a sanctioned entity (ISIN, SWIFT/BIC, CUSIP, related id, ...).</summary>
    public sealed class SanctionsEntityIdentifier
    {
        /// <summary>Identifier value.</summary>
        public string? Identifier { get; set; }
        /// <summary>Identifier scheme (ISIN, SWIFT/BIC, CUSIP, "Related OFAC Program ID", ...).</summary>
        public string? Scheme { get; set; }
        /// <summary>Provider notes (issue date, maturity date, program details).</summary>
        public string? Notes { get; set; }
    }

    /// <summary>Relationship between sanctioned entities.</summary>
    public sealed class SanctionsEntityRelationship
    {
        /// <summary>Related entity id (ProfileId).</summary>
        public string? RelatedEntityId { get; set; }
        /// <summary>Related entity name.</summary>
        public string? RelatedEntityName { get; set; }
        /// <summary>Relationship type (Parent, Subsidiary, Shareholder, Associate, Board Member, ...).</summary>
        public string? RelationshipType { get; set; }
        /// <summary>Ownership percentage (for shareholder relationships).</summary>
        public string? OwnershipPercent { get; set; }
        /// <summary>Additional notes.</summary>
        public string? Notes { get; set; }
    }

    /// <summary>Country association for a sanctioned entity.</summary>
    public sealed class SanctionsCountryInfo
    {
        /// <summary>Country type (Citizenship, "Resident of", Jurisdiction, "Sanctioned Region", ...).</summary>
        public string? CountryType { get; set; }
        /// <summary>Country ISO 3166-1 alpha-2.</summary>
        public string? CountryISO2 { get; set; }
        /// <summary>Country name.</summary>
        public string? CountryName { get; set; }
        /// <summary>Whether this is the primary country association.</summary>
        public bool? IsPrimary { get; set; }
    }

    /// <summary>Alias of a sanctioned entity.</summary>
    public sealed class SanctionsEntityAlias
    {
        /// <summary>Alias name.</summary>
        public string? Name { get; set; }
        /// <summary>Alias type.</summary>
        public string? Type { get; set; }
        /// <summary>Alias match score (server returns <c>decimal?</c>).</summary>
        public decimal? Score { get; set; }
    }

    /// <summary>Address of a sanctioned entity.</summary>
    public sealed class SanctionsEntityAddress
    {
        /// <summary>Address line 1.</summary>
        public string? Address1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? Address2 { get; set; }
        /// <summary>Address line 3.</summary>
        public string? Address3 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State / region code.</summary>
        public string? State { get; set; }
        /// <summary>State / region full name.</summary>
        public string? StateName { get; set; }
        /// <summary>Postal / ZIP code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>Resolved country.</summary>
        public Country? Country { get; set; }
        /// <summary>Address-match score (server returns <c>decimal?</c>).</summary>
        public decimal? Score { get; set; }
        /// <summary>Free-text remark.</summary>
        public string? Remark { get; set; }
    }
}
