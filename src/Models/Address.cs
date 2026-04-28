using System.Collections.Generic;
using System.Text.Json;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/address/validate</c>.</summary>
    public sealed class AddressRequest
    {
        /// <summary>ISO 3166-1 alpha-2/alpha-3 or full country name. Required.</summary>
        public string? Country { get; set; }
        /// <summary>Full name (e.g. recipient).</summary>
        public string? NameFull { get; set; }
        /// <summary>Optional company name when validating a corporate address.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Primary street address line.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Secondary street address line (suite, apt, unit).</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>Address line 3.</summary>
        public string? AddressLine3 { get; set; }
        /// <summary>Address line 4.</summary>
        public string? AddressLine4 { get; set; }
        /// <summary>Address line 5.</summary>
        public string? AddressLine5 { get; set; }
        /// <summary>Address line 6.</summary>
        public string? AddressLine6 { get; set; }
        /// <summary>Address line 7.</summary>
        public string? AddressLine7 { get; set; }
        /// <summary>Address line 8.</summary>
        public string? AddressLine8 { get; set; }
        /// <summary>City / locality.</summary>
        public string? City { get; set; }
        /// <summary>State / province / region.</summary>
        public string? State { get; set; }
        /// <summary>Postal / ZIP code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>Email address (used by some validation flows).</summary>
        public string? EmailAddress { get; set; }
        /// <summary>Phone number (used by some validation flows).</summary>
        public string? PhoneNumber { get; set; }
        /// <summary>Last name on the record.</summary>
        public string? NameLast { get; set; }
        /// <summary>Caller-supplied reference number for correlation.</summary>
        public string? ReferenceNumber { get; set; }
        /// <summary>Address type (Mailing, Physical, ...).</summary>
        public string? AddressType { get; set; }
        /// <summary>If true, request Latin-script output.</summary>
        public bool? OutputInLatin { get; set; }
        /// <summary>If true, only consult the cache.</summary>
        public bool? CacheOnlyQuery { get; set; }
        /// <summary>Optional callback URL for asynchronous webhook delivery.</summary>
        public string? CallbackUrl { get; set; }
    }

    /// <summary>Response for <c>POST /api/address/validate</c>.</summary>
    public sealed class AddressResponse
    {
        /// <summary>Address type returned by the validator.</summary>
        public string? AddressType { get; set; }
        /// <summary>Standardized address line 1.</summary>
        public string? Address1 { get; set; }
        /// <summary>Standardized address line 2.</summary>
        public string? Address2 { get; set; }
        /// <summary>Standardized address line 3.</summary>
        public string? Address3 { get; set; }
        /// <summary>Standardized address line 4.</summary>
        public string? Address4 { get; set; }
        /// <summary>Suite / apartment / unit number.</summary>
        public string? SuiteNumber { get; set; }
        /// <summary>Street number (premise).</summary>
        public string? StreetNumber { get; set; }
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
        /// <summary>Premise type (e.g. residential, commercial).</summary>
        public string? PremiseType { get; set; }
        /// <summary>Province (where applicable).</summary>
        public string? Province { get; set; }
        /// <summary>"Care of" recipient.</summary>
        public string? CareOf { get; set; }

        /// <summary>Local-language address line 1.</summary>
        public string? LocalAddress1 { get; set; }
        /// <summary>Local-language address line 2.</summary>
        public string? LocalAddress2 { get; set; }
        /// <summary>Local-language address line 3.</summary>
        public string? LocalAddress3 { get; set; }
        /// <summary>Local-language address line 4.</summary>
        public string? LocalAddress4 { get; set; }
        /// <summary>Local-language suite number.</summary>
        public string? LocalSuiteNumber { get; set; }
        /// <summary>Local-language street number.</summary>
        public string? LocalStreetNumber { get; set; }
        /// <summary>Local-language city.</summary>
        public string? LocalCity { get; set; }
        /// <summary>Local-language state.</summary>
        public string? LocalState { get; set; }
        /// <summary>Local-language postal code.</summary>
        public string? LocalPostalCode { get; set; }
        /// <summary>Local-language province.</summary>
        public string? LocalProvince { get; set; }
        /// <summary>Local-language premise type.</summary>
        public string? LocalPremiseType { get; set; }
        /// <summary>Local-language care of.</summary>
        public string? LocalCareOf { get; set; }
        /// <summary>Local-language country name.</summary>
        public string? LocalCountry { get; set; }

        /// <summary>PO Box number.</summary>
        public string? POBoxNumber { get; set; }
        /// <summary>PO Box city.</summary>
        public string? POBoxCity { get; set; }
        /// <summary>PO Box state.</summary>
        public string? POBoxState { get; set; }
        /// <summary>PO Box postal code.</summary>
        public string? POBoxPostalCode { get; set; }
        /// <summary>PO Box country.</summary>
        public string? POBoxCountry { get; set; }

        /// <summary>Geocode (e.g. lat,long string) when available.</summary>
        public string? GeoCode { get; set; }
        /// <summary>Whether the address is within official city limits.</summary>
        public string? InCityLimit { get; set; }
        /// <summary>Whether the resolved address is residential.</summary>
        public bool? IsResidential { get; set; }

        /// <summary>Echo of the requested company name.</summary>
        public string? RequestCompanyName { get; set; }
        /// <summary>Echo of the requested full name.</summary>
        public string? RequestFullName { get; set; }
        /// <summary>Echo of the requested address line 1.</summary>
        public string? RequestAddressLine1 { get; set; }
        /// <summary>Echo of the requested address line 2.</summary>
        public string? RequestAddressLine2 { get; set; }
        /// <summary>Echo of the requested city.</summary>
        public string? RequestCity { get; set; }
        /// <summary>Echo of the requested state.</summary>
        public string? RequestState { get; set; }
        /// <summary>Echo of the requested postal code.</summary>
        public string? RequestPostalCode { get; set; }
        /// <summary>Echo of the requested email address.</summary>
        public string? RequestEmailAddress { get; set; }
        /// <summary>Echo of the requested phone number.</summary>
        public string? RequestPhoneNumber { get; set; }

        /// <summary>Preferred presentation language (BCP-47).</summary>
        public string? PreferredLanguage { get; set; }
        /// <summary>Provider-specific extra metadata.</summary>
        public IReadOnlyDictionary<string, JsonElement>? AdditionalInfo { get; set; }
        /// <summary>Address-classification codes (per provider).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? AddressCodesInfo { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id for the request.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
