using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/tax/validate</c> — live tax authority validation.
    /// Field names mirror the canonical .NET <c>TaxRequest</c> DTO (which extends <c>BaseTaxRequest</c>).
    /// </summary>
    public sealed class TaxRequest
    {
        /// <summary>Tax / identity number to validate (e.g. EIN, VAT, ABN). Required.</summary>
        public string? IdentityNumber { get; set; }
        /// <summary>Type of tax / identity number (e.g. <c>EIN</c>, <c>VAT</c>, <c>ABN</c>). Required.</summary>
        public string? IdentityNumberType { get; set; }
        /// <summary>ISO country code or full country name. Required.</summary>
        public string? Country { get; set; }
        /// <summary>
        /// Business / vendor / company name to match against the registered taxpayer.
        /// Server canonical name on <c>BaseTaxRequest</c>. Required.
        /// </summary>
        public string? EntityName { get; set; }
        /// <summary>Optional state/province for the identity (matches server <c>IdentityState</c>).</summary>
        public string? IdentityState { get; set; }
        /// <summary>Optional callback URL for asynchronous webhook delivery.</summary>
        public string? CallbackUrl { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/tax/validate</c>. Mirrors <c>BaseTaxResponse</c> + <c>TaxResponse</c>.
    /// </summary>
    public sealed class TaxResponse
    {
        /// <summary>Identity number validation identifier.</summary>
        public long IdentityNumberValidationID { get; set; }
        /// <summary>Identity number type echoed from request.</summary>
        public string? IdentityNumberType { get; set; }
        /// <summary>Identity number echoed from request.</summary>
        public string? IdentityNumber { get; set; }
        /// <summary>Registered legal entity name from the tax authority.</summary>
        public string? EntityName { get; set; }
        /// <summary>Requested-by IP address (server echo).</summary>
        public string? RequestedByIPAddress { get; set; }
        /// <summary>Tax address (resolved from authority records).</summary>
        public AddressResponse? TaxAddress { get; set; }
        /// <summary>Business entity type (LLC, Corp, etc.).</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>QubitOn-resolved business entity type.</summary>
        public string? SmartvmBusinessEntityType { get; set; }
        /// <summary>Tax additional info (entity name / type match flags + authority record name).</summary>
        public TaxAdditionalInfo? TaxAdditionalInfo { get; set; }
        /// <summary>Sub-section identifier (provider-specific).</summary>
        public int? SubSection { get; set; }
        /// <summary>Sub-section code (provider-specific).</summary>
        public string? SubSectionCode { get; set; }
        /// <summary>Sub-section description.</summary>
        public string? SubSectionDescription { get; set; }
        /// <summary>File number of the company.</summary>
        public string? FileNumber { get; set; }
        /// <summary>Day / date of registration (string per server).</summary>
        public string? DayOfRegistration { get; set; }

        // BaseValidationResponse / BaseTrackingResponse
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id for the request.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id for the request.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>Tax authority match metadata returned inside <see cref="TaxResponse.TaxAdditionalInfo"/>.</summary>
    public sealed class TaxAdditionalInfo
    {
        /// <summary>Generic name of the tax authority (IRS, HMRC, ATO, etc.).</summary>
        public string? ConfirmingTaxAuthority { get; set; }
        /// <summary>Whether the request entity name matches the authority record.</summary>
        public bool EntityNameMatchesTaxAuthorityRecord { get; set; }
        /// <summary>Whether the request entity type matches the authority record.</summary>
        public bool EntityTypeMatchesTaxAuthorityRecord { get; set; }
        /// <summary>Entity name as recorded by the tax authority (when different from the request).</summary>
        public string? EntityNameFromTaxAuthorityRecord { get; set; }
    }

    /// <summary>
    /// Request for <c>POST /api/tax/format-validate</c>.
    /// Field names mirror the canonical <c>TaxFormatValidationRequest</c> DTO; all three are <c>[Required]</c>.
    /// </summary>
    public sealed class TaxFormatRequest
    {
        /// <summary>ISO 3166-1 alpha-2 country code (e.g. <c>US</c>, <c>GB</c>, <c>DE</c>). Required.</summary>
        public string? CountryIso2 { get; set; }
        /// <summary>Tax / identity number type (e.g. <c>TIN</c>, <c>VAT</c>, <c>ABN</c>). Required.</summary>
        public string? IdentityNumberType { get; set; }
        /// <summary>The tax / identity number to validate. Required.</summary>
        public string? IdentityNumber { get; set; }
    }

    /// <summary>Response for <c>POST /api/tax/format-validate</c>. Mirrors server <c>TaxFormatValidationResponse</c>.</summary>
    public sealed class TaxFormatResponse
    {
        /// <summary>Whether the tax id passes format and checksum validation.</summary>
        [JsonPropertyName("isValid")]
        public bool IsValid { get; set; }
        /// <summary>Always <c>format</c> for this endpoint.</summary>
        [JsonPropertyName("validationType")]
        public string? ValidationType { get; set; }
        /// <summary>Country ISO2 echoed from the request.</summary>
        [JsonPropertyName("countryIso2")]
        public string? CountryIso2 { get; set; }
        /// <summary>Tax/identity number type echoed from the request.</summary>
        [JsonPropertyName("identityNumberType")]
        public string? IdentityNumberType { get; set; }
        /// <summary>Cleaned / normalized tax number used for validation.</summary>
        [JsonPropertyName("normalizedNumber")]
        public string? NormalizedNumber { get; set; }
        /// <summary>Whether full authority-backed validation is available for this country+type.</summary>
        [JsonPropertyName("realValidationAvailable")]
        public bool RealValidationAvailable { get; set; }
        /// <summary>If real validation is available, the endpoint path to use.</summary>
        [JsonPropertyName("realValidationEndpoint")]
        public string? RealValidationEndpoint { get; set; }
        /// <summary>Validation errors (empty when isValid is true).</summary>
        [JsonPropertyName("errors")]
        public IReadOnlyList<string>? Errors { get; set; }
        /// <summary>Format description (e.g., "11 digits with weighted checksum").</summary>
        [JsonPropertyName("formatDescription")]
        public string? FormatDescription { get; set; }
        /// <summary>Whether a checksum algorithm was applied (not just regex).</summary>
        [JsonPropertyName("checksumVerified")]
        public bool ChecksumVerified { get; set; }
        /// <summary>Optional note explaining the validation context.</summary>
        [JsonPropertyName("note")]
        public string? Note { get; set; }
    }

    /// <summary>
    /// One supported country / tax-type combination returned by
    /// <c>GET /api/tax/format-validate/countries</c>. Mirrors server <c>SupportedTaxFormat</c>.
    /// </summary>
    public sealed class SupportedTaxFormat
    {
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        [JsonPropertyName("countryIso2")]
        public string? CountryIso2 { get; set; }
        /// <summary>Localized country name.</summary>
        [JsonPropertyName("countryName")]
        public string? CountryName { get; set; }
        /// <summary>Tax / identity number type (e.g. EIN, VAT).</summary>
        [JsonPropertyName("identityNumberType")]
        public string? IdentityNumberType { get; set; }
        /// <summary>Format description.</summary>
        [JsonPropertyName("formatDescription")]
        public string? FormatDescription { get; set; }
        /// <summary>Whether a checksum algorithm is applied.</summary>
        [JsonPropertyName("hasChecksum")]
        public bool HasChecksum { get; set; }
        /// <summary>Whether authority-backed validation is available.</summary>
        [JsonPropertyName("realValidationAvailable")]
        public bool RealValidationAvailable { get; set; }
        /// <summary>Example value matching the format.</summary>
        [JsonPropertyName("exampleFormat")]
        public string? ExampleFormat { get; set; }
    }
}
