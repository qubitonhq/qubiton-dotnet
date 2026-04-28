using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/certification/lookup</c>. Mirrors the canonical
    /// <c>CertificationLookupRequest</c> DTO.
    /// </summary>
    public sealed class CertificationRequest
    {
        /// <summary>Company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ZIP / postal code.</summary>
        public string? ZipCode { get; set; }
        /// <summary>ISO country code or full name. Required.</summary>
        public string? Country { get; set; }
        /// <summary>Identity numbers (TIN/VAT/GST/etc). Server constraint: each ≤30 chars.</summary>
        public IReadOnlyList<string>? IdentityNumbers { get; set; }
        /// <summary>Identity type (e.g. <c>TIN</c>, <c>VAT</c>, <c>GST</c>).</summary>
        public string? IdentityType { get; set; }
    }

    /// <summary>
    /// Request for <c>POST /api/certification/validate</c>. Extends
    /// <see cref="CertificationRequest"/> with certification-specific fields. Mirrors
    /// <c>CertificationValidationRequest</c>.
    /// </summary>
    public sealed class CertificationValidateRequest
    {
        /// <summary>Company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ZIP / postal code.</summary>
        public string? ZipCode { get; set; }
        /// <summary>ISO country code or full name. Required.</summary>
        public string? Country { get; set; }
        /// <summary>Identity numbers (TIN/VAT/GST/etc).</summary>
        public IReadOnlyList<string>? IdentityNumbers { get; set; }
        /// <summary>Identity type.</summary>
        public string? IdentityType { get; set; }
        /// <summary>Certification type (MBE, WBE, DBE, ...).</summary>
        public string? CertificationType { get; set; }
        /// <summary>Certification group.</summary>
        public string? CertificationGroup { get; set; }
        /// <summary>Specific certification number to validate.</summary>
        public string? CertificationNumber { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/certification/validate</c>. Mirrors the canonical
    /// <c>CertificationValidationResponse</c> DTO.
    /// </summary>
    public sealed class CertificationResponse
    {
        /// <summary>Standardized certification type id.</summary>
        public int StandardizedCertificationTypeId { get; set; }
        /// <summary>Standardized certification group id.</summary>
        public int StandardizedCertificationGroupId { get; set; }
        /// <summary>Standardized certification body id.</summary>
        public int StandardizedCertificationBodyId { get; set; }
        /// <summary>Certification group name.</summary>
        public string? CertificationGroupName { get; set; }
        /// <summary>Certification type name.</summary>
        public string? CertificationTypeName { get; set; }
        /// <summary>Standardized certification group name.</summary>
        public string? StandardizedCertificationGroupName { get; set; }
        /// <summary>Standardized certification type name.</summary>
        public string? StandardizedCertificationTypeName { get; set; }
        /// <summary>Standardized certification body name.</summary>
        public string? StandardizedCertificationBodyName { get; set; }
        /// <summary>Validation source.</summary>
        public string? ValidationSource { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/certification/lookup</c>. Server returns
    /// <c>List&lt;CertificationLookupResponse&gt;</c>; the SDK exposes the list via
    /// <see cref="IQubitOnClient.LookupCertificationAsync"/>.
    /// </summary>
    public sealed class CertificationLookupResponse
    {
        /// <summary>Certification type.</summary>
        public string? CertificationType { get; set; }
        /// <summary>Certification type group.</summary>
        public string? CertificationTypeGroup { get; set; }
        /// <summary>Certification sub-type.</summary>
        public string? CertificationSubType { get; set; }
        /// <summary>Certification number.</summary>
        public string? CertificationNumber { get; set; }
        /// <summary>Certification group.</summary>
        public string? CertificationGroup { get; set; }
        /// <summary>Ethnic group.</summary>
        public string? EthnicGroup { get; set; }
        /// <summary>Issuing certification agency.</summary>
        public string? CertificationAgency { get; set; }
        /// <summary>Alternate certification agency.</summary>
        public string? AlternateCertificationAgency { get; set; }
        /// <summary>Certification source.</summary>
        public string? CertificationSource { get; set; }
        /// <summary>Start date.</summary>
        public DateTime? StartDate { get; set; }
        /// <summary>Issued date.</summary>
        public DateTime? IssuedDate { get; set; }
        /// <summary>Expiration date.</summary>
        public DateTime? ExpirationDate { get; set; }
        /// <summary>Validation source.</summary>
        public string? ValidationSource { get; set; }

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
