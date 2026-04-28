using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/businessclassification/lookup</c>.</summary>
    public sealed class BusinessClassificationRequest
    {
        /// <summary>Company name. Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>City. Required.</summary>
        public string? City { get; set; }
        /// <summary>State. Required.</summary>
        public string? State { get; set; }
        /// <summary>ISO country code. Required.</summary>
        public string? Country { get; set; }
        /// <summary>Address line 1.</summary>
        public string? Address1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? Address2 { get; set; }
        /// <summary>Phone number.</summary>
        public string? Phone { get; set; }
        /// <summary>Postal code.</summary>
        public string? PostalCode { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/businessclassification/lookup</c>. Mirrors the canonical
    /// <c>BusinessClassificationResponse</c> DTO.
    /// </summary>
    public sealed class BusinessClassificationResponse
    {
        /// <summary>Echoed company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Echoed phone number.</summary>
        public string? Phone { get; set; }
        /// <summary>Matched company name (DUNS-resolved).</summary>
        public string? MatchedCompanyName { get; set; }
        /// <summary>Matched secondary company name.</summary>
        public string? MatchedSecondaryCompanyName { get; set; }
        /// <summary>D&amp;B DUNS number.</summary>
        public string? DunsNumber { get; set; }
        /// <summary>BEMFAB activity indicator (Blank/M/A/D/O — see DUNS docs).</summary>
        public string? BemfabActivityInd { get; set; }
        /// <summary>D&amp;B match grade — 7-letter string (e.g. <c>ABAAAFZ</c>).</summary>
        public string? MatchGrade { get; set; }
        /// <summary>Confidence code (4–10).</summary>
        public int ConfidenceCode { get; set; }
        /// <summary>Sales volume.</summary>
        public decimal? SalesVolume { get; set; }
        /// <summary>Employees on site.</summary>
        public double? EmployeesOnSite { get; set; }
        /// <summary>Total employees.</summary>
        public double? EmployeesTotal { get; set; }
        /// <summary>Year started.</summary>
        public string? YearStarted { get; set; }
        /// <summary>Type of location (HQ, Branch, etc.).</summary>
        public string? LocationType { get; set; }
        /// <summary>Contact name.</summary>
        public string? ContactName { get; set; }
        /// <summary>Contact title.</summary>
        public string? ContactTitle { get; set; }
        /// <summary>Line of business / industry description.</summary>
        public string? LineOfBusiness { get; set; }
        /// <summary>Resolved business address.</summary>
        public AddressResponse? BusinessClassificationAddress { get; set; }
        /// <summary>Echoed requestor identifier.</summary>
        public string? RequestedByClient { get; set; }
        /// <summary>Industry codes (NAICS, SIC, etc.).</summary>
        public IReadOnlyList<IndustryCodeResponse>? IndustryCode { get; set; }

        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp.</summary>
        public string? ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One industry code (NAICS, SIC, 4DigitSIC, etc.).</summary>
    public sealed class IndustryCodeResponse
    {
        /// <summary>Code type — e.g. <c>SIC1</c>, <c>NAICS1</c>, <c>4DigitSIC1</c>.</summary>
        public string? IndustryCodeType { get; set; }
        /// <summary>The numeric code value.</summary>
        public string? IndustryCodeValue { get; set; }
        /// <summary>Human-readable description.</summary>
        public string? IndustryCodeDescription { get; set; }
    }

    /// <summary>
    /// Request used by <c>GetNaicsCodesAsync</c> / <c>GetSicCodesAsync</c>. The code length
    /// (number of digits) is REQUIRED and goes in the URL path; the other fields are optional
    /// query parameters used for paging / range filtering.
    /// </summary>
    public sealed class IndustryCodesRequest
    {
        /// <summary>Number of digits for the code (e.g. 2, 3, 4 for NAICS; 2, 4 for SIC).</summary>
        public long? Digits { get; set; }
        /// <summary>Optional inclusive lower bound on the code value (string for SIC compatibility).</summary>
        public string? StartRange { get; set; }
        /// <summary>Optional inclusive upper bound on the code value.</summary>
        public string? EndRange { get; set; }
        /// <summary>Optional cap on the number of records returned.</summary>
        public long? TopRecordsCount { get; set; }
    }
}
