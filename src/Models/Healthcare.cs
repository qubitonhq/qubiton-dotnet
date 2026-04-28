using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for healthcare-provider exclusion endpoints (validate / lookup).</summary>
    public sealed class HealthcareExclusionRequest
    {
        /// <summary>Healthcare type — typically <c>HCO</c> (organization) or <c>HCP</c> (practitioner).</summary>
        public string? HealthCareType { get; set; }
        /// <summary>Organization / entity name.</summary>
        public string? EntityName { get; set; }
        /// <summary>Practitioner last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Practitioner first name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Address.</summary>
        public string? Address { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ZIP code.</summary>
        public string? ZipCode { get; set; }
    }

    /// <summary>
    /// Request for <c>POST /api/healthcare/lookup</c>. Extends the standard healthcare-exclusion
    /// fields with a required 18-character <c>NetworkEntityId</c> (server constraint
    /// <c>[Required]</c> + <c>[Length(18)]</c> on <c>HealthCareExtendedRequest</c>).
    /// </summary>
    public sealed class HealthcareLookupRequest
    {
        /// <summary>Healthcare type — typically <c>HCO</c> or <c>HCP</c>.</summary>
        public string? HealthCareType { get; set; }
        /// <summary>Organization / entity name.</summary>
        public string? EntityName { get; set; }
        /// <summary>Practitioner last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Practitioner first name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Address.</summary>
        public string? Address { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ZIP code.</summary>
        public string? ZipCode { get; set; }
        /// <summary>Network entity id. Required (exactly 18 characters).</summary>
        public string? NetworkEntityId { get; set; }
    }

    /// <summary>
    /// Response for healthcare-provider exclusion endpoints. Mirrors the canonical
    /// <c>HealthCareResponse</c> DTO.
    /// </summary>
    public sealed class HealthcareExclusionResponse
    {
        /// <summary>Last name.</summary>
        public string? LastName { get; set; }
        /// <summary>First name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Middle name.</summary>
        public string? MiddleName { get; set; }
        /// <summary>Business name.</summary>
        public string? BusinessName { get; set; }
        /// <summary>General classification.</summary>
        public string? General { get; set; }
        /// <summary>Speciality.</summary>
        public string? Speciality { get; set; }
        /// <summary>UPIN.</summary>
        public string? UPIN { get; set; }
        /// <summary>National Provider Identifier.</summary>
        public string? NPI { get; set; }
        /// <summary>Date of birth.</summary>
        public DateTime? DateOfBirth { get; set; }
        /// <summary>Resolved address.</summary>
        public AddressResponse? HealthCareAddress { get; set; }
        /// <summary>Address line.</summary>
        public string? Address { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ZIP code.</summary>
        public string? ZipCode { get; set; }
        /// <summary>Type of exclusion.</summary>
        public string? ExclusionType { get; set; }
        /// <summary>Date of exclusion.</summary>
        public DateTime? ExclusionDate { get; set; }
        /// <summary>Last status update time.</summary>
        public DateTime? StatusUpdateTime { get; set; }
        /// <summary>Reinstated date (if applicable).</summary>
        public DateTime? ReinstatedDate { get; set; }
        /// <summary>Waiver date.</summary>
        public DateTime? WaiverDate { get; set; }
        /// <summary>Waiver state.</summary>
        public string? WaiverState { get; set; }
        /// <summary>Whether the provider is excluded.</summary>
        public bool IsProviderExcluded { get; set; }
        /// <summary>Network entity id (provider-internal).</summary>
        public long NetworkEntityId { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/providerexclusion/lookup</c> — single object wrapping a list of
    /// matched healthcare-exclusion entities. Mirrors the canonical <c>HealthCareLookupResponse</c>
    /// DTO whose payload is <c>HealthCareLookupEntity[]</c>.
    /// </summary>
    public sealed class HealthcareExclusionLookupResponse
    {
        /// <summary>Matched healthcare-exclusion entities.</summary>
        public IReadOnlyList<HealthcareLookupEntity>? HealthCareLookupEntity { get; set; }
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

    /// <summary>One healthcare-exclusion entity in <see cref="HealthcareExclusionLookupResponse.HealthCareLookupEntity"/>.</summary>
    public sealed class HealthcareLookupEntity
    {
        /// <summary>Last name.</summary>
        public string? LastName { get; set; }
        /// <summary>First name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Middle name.</summary>
        public string? MiddleName { get; set; }
        /// <summary>Business name.</summary>
        public string? BusinessName { get; set; }
        /// <summary>General classification.</summary>
        public string? General { get; set; }
        /// <summary>Speciality.</summary>
        public string? Speciality { get; set; }
        /// <summary>UPIN.</summary>
        public string? UPIN { get; set; }
        /// <summary>National Provider Identifier.</summary>
        public string? NPI { get; set; }
        /// <summary>Date of birth.</summary>
        public DateTime? DateOfBirth { get; set; }
        /// <summary>Resolved address.</summary>
        public AddressResponse? HealthCareAddress { get; set; }
        /// <summary>Address line.</summary>
        public string? Address { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ZIP code.</summary>
        public string? ZipCode { get; set; }
        /// <summary>Type of exclusion.</summary>
        public string? ExclusionType { get; set; }
        /// <summary>Date of exclusion.</summary>
        public DateTime? ExclusionDate { get; set; }
        /// <summary>Reinstated date (if applicable).</summary>
        public DateTime? ReinstatedDate { get; set; }
        /// <summary>Waiver date.</summary>
        public DateTime? WaiverDate { get; set; }
        /// <summary>Waiver state.</summary>
        public string? WaiverState { get; set; }
        /// <summary>Whether the provider is excluded.</summary>
        public bool IsProviderExcluded { get; set; }
    }
}
