using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Common shape returned by <c>/api/risk/lookup</c> when the category is one of
    /// Social/Governance/Environmental. Mirrors the canonical <c>RiskResponse</c> DTO.
    /// </summary>
    public class RiskResponse
    {
        /// <summary>Total adverse-media articles considered.</summary>
        public double TotalArticles { get; set; }
        /// <summary>Sentiment counts by bucket (negative/positive/neutral, etc.).</summary>
        public IReadOnlyDictionary<string, double>? TotalSentimentCount { get; set; }
        /// <summary>Per-category breakdown.</summary>
        public IReadOnlyList<RiskCategory>? Categories { get; set; }

        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp (server returns non-nullable <c>DateTime</c>).</summary>
        public DateTime ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One category in <see cref="RiskResponse.Categories"/>.</summary>
    public sealed class RiskCategory
    {
        /// <summary>Category name (e.g. <c>Social</c>, <c>Governance</c>).</summary>
        public string? Name { get; set; }
        /// <summary>Sentiment counts for this category.</summary>
        public IReadOnlyDictionary<string, double>? SentimentCount { get; set; }
        /// <summary>Total articles considered for this category.</summary>
        public double TotalArticles { get; set; }
        /// <summary>Per-article details (provider-shape).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Articles { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/risk/riskcontrol</c> — single object, not a list.
    /// Categories supported: Bankruptcy, Credit Score, Fail Rate, plus the labour/HR/governance
    /// risk-control categories (Child Labor Violation, Discrimination Cases, Environmental Law Suit, ...).
    /// Mirrors the canonical <c>RiskControlResponse</c> DTO.
    /// </summary>
    public sealed class RiskControlResponse
    {
        /// <summary>Echoed company name.</summary>
        [JsonPropertyName("companyname")]
        public string? CompanyName { get; set; }
        /// <summary>Echoed country.</summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }
        /// <summary>Echoed risk category.</summary>
        [JsonPropertyName("category")]
        public string? Category { get; set; }
        /// <summary>Per-case details (e.g. bankruptcy filings, credit reports).</summary>
        [JsonPropertyName("cases")]
        public IReadOnlyList<RiskControlCase>? Cases { get; set; }
        /// <summary>Provider recommendation.</summary>
        [JsonPropertyName("recommendation")]
        public string? Recommendation { get; set; }
        /// <summary>Provider risk score.</summary>
        public string? RiskScore { get; set; }
        /// <summary>Category value.</summary>
        public string? CategoryValue { get; set; }
        /// <summary>QubitOn-assigned number.</summary>
        public long? QubitOnNumber { get; set; }

        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp (server returns non-nullable <c>DateTime</c>; consistent with <see cref="RiskResponse.ValidationDate"/>).</summary>
        public DateTime ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// One case record returned in <see cref="RiskControlResponse.Cases"/>. JSON keys with
    /// spaces are mapped to PascalCase property names.
    /// </summary>
    public sealed class RiskControlCase
    {
        /// <summary>Case number.</summary>
        [JsonPropertyName("case number")]
        public string? CaseNumber { get; set; }
        /// <summary>Case name.</summary>
        [JsonPropertyName("case name")]
        public string? CaseName { get; set; }
        /// <summary>Case type.</summary>
        [JsonPropertyName("case type")]
        public string? CaseType { get; set; }
        /// <summary>Case date.</summary>
        [JsonPropertyName("date")]
        public string? CaseDate { get; set; }
        /// <summary>Case status.</summary>
        [JsonPropertyName("status")]
        public string? Status { get; set; }
        /// <summary>Case location.</summary>
        [JsonPropertyName("location")]
        public string? Location { get; set; }
        /// <summary>Source.</summary>
        [JsonPropertyName("source")]
        public string? Source { get; set; }
        /// <summary>Free-text description.</summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    /// <summary>Request for <c>CheckBankruptcyRiskAsync</c>.</summary>
    public sealed class BankruptcyRequest
    {
        /// <summary>Company name. Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>ISO country code. Required.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Request for <c>LookupCreditScoreAsync</c>.</summary>
    public sealed class CreditScoreRequest
    {
        /// <summary>Company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Request for <c>LookupFailRateAsync</c>.</summary>
    public sealed class FailRateRequest
    {
        /// <summary>Company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Request for <c>POST /api/entity/fraud/lookup</c>.</summary>
    public sealed class EntityRiskRequest
    {
        /// <summary>Entity name. Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>
        /// Country of incorporation. The server pins this property as PascalCase (it does not
        /// follow the global camelCase policy), so we explicitly serialize it as
        /// <c>CountryOfIncorporation</c>.
        /// </summary>
        [JsonPropertyName("CountryOfIncorporation")]
        public string? CountryOfIncorporation { get; set; }
        /// <summary>State of incorporation.</summary>
        public string? StateOfIncorporation { get; set; }
        /// <summary>Optional risk category to focus on.</summary>
        public string? Category { get; set; }
        /// <summary>
        /// Known company URLs (pinned to JSON key <c>URL</c> per server contract — server
        /// declares <c>List&lt;string&gt; URL</c> on <c>EntityRiskRequest</c>).
        /// </summary>
        [JsonPropertyName("URL")]
        public List<string>? Url { get; set; }
        /// <summary>Optional business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Optional business entity sub-type.</summary>
        public string? BusinessEntitySubType { get; set; }
        /// <summary>DBA / trading names.</summary>
        public List<string>? CompanyNameDBA { get; set; }
        /// <summary>QubitOn entity id.</summary>
        public string? QubitOnEntityId { get; set; }
        /// <summary>Maximum article count (default 50 server-side).</summary>
        public int? MaximumArticleCount { get; set; }
        /// <summary>Year started (4 digits).</summary>
        public string? YearStarted { get; set; }
        /// <summary>Annual sales volume.</summary>
        public decimal? SalesVolume { get; set; }
        /// <summary>On-site employees.</summary>
        public double? EmployeesOnSite { get; set; }
        /// <summary>Total employees.</summary>
        public double? EmployeesTotal { get; set; }
        /// <summary>Location type.</summary>
        public string? LocationType { get; set; }
        /// <summary>Line of business.</summary>
        public string? LineOfBusiness { get; set; }
    }

    /// <summary>Response for <c>POST /api/entity/fraud/lookup</c>.</summary>
    public sealed class EntityRiskResponse
    {
        /// <summary>Echoed company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Display name.</summary>
        public string? Name { get; set; }
        /// <summary>QubitOn-resolved canonical company name.</summary>
        public string? QubitOnCompanyName { get; set; }
        /// <summary>Echoed DBA list.</summary>
        public IReadOnlyList<string>? CompanyNameDBA { get; set; }
        /// <summary>QubitOn-resolved DBA list.</summary>
        public IReadOnlyList<string>? QubitOnCompanyNameDBA { get; set; }
        /// <summary>Internal entity id.</summary>
        public string? QubitOnEntityId { get; set; }
        /// <summary>Echoed business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>QubitOn-resolved business entity type.</summary>
        public string? QubitOnBusinessEntityType { get; set; }
        /// <summary>Sub-type.</summary>
        public string? BusinessEntitySubType { get; set; }
        /// <summary>Country of incorporation.</summary>
        public string? CountryOfIncorporation { get; set; }
        /// <summary>State of incorporation.</summary>
        public string? StateOfIncorporation { get; set; }
        /// <summary>Known URLs.</summary>
        [JsonPropertyName("URL")]
        public IReadOnlyList<string>? Url { get; set; }
        /// <summary>Year operations started.</summary>
        public string? YearStarted { get; set; }
        /// <summary>Annual sales volume.</summary>
        public decimal? SalesVolume { get; set; }
        /// <summary>On-site employees.</summary>
        public double? EmployeesOnSite { get; set; }
        /// <summary>Total employees.</summary>
        public double? EmployeesTotal { get; set; }
        /// <summary>Location type.</summary>
        public string? LocationType { get; set; }
        /// <summary>Line of business / industry description.</summary>
        public string? LineOfBusiness { get; set; }
        /// <summary>Aggregate high-risk score.</summary>
        public decimal? HighRiskScore { get; set; }
        /// <summary>Whether the entity is high risk.</summary>
        public bool IsHighRisk { get; set; }
        /// <summary>Sentiment counts by bucket.</summary>
        public IReadOnlyDictionary<string, double>? SentimentCount { get; set; }
        /// <summary>Total adverse-media articles considered.</summary>
        public double TotalArticles { get; set; }
        /// <summary>Per-category breakdown.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Categories { get; set; }
        /// <summary>Risk-score breakdown.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? RiskScores { get; set; }
        /// <summary>Fraud-score breakdown.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? FraudScores { get; set; }
        /// <summary>Associated addresses.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? EntityAddresses { get; set; }
        /// <summary>Associated phone numbers.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? EntityPhones { get; set; }
        /// <summary>Associated identities (tax / registration ids).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? EntityIdentities { get; set; }
        /// <summary>Associated persons (officers / signatories).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? EntityPersons { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>Request for <c>POST /api/creditanalysis/lookup</c>.</summary>
    public sealed class CreditAnalysisRequest
    {
        /// <summary>Company name. Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
        /// <summary>Postal code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>DUNS number (optional anchor).</summary>
        public string? DunsNumber { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/creditanalysis/lookup</c>. The server response is a deeply nested
    /// provider-shape that the SDK exposes as opaque JSON to avoid pinning callers to a
    /// schema that changes across providers. Use <see cref="ApplicationEcf"/>,
    /// <see cref="BureauCompanyList"/>, etc. to drill in.
    /// </summary>
    public sealed class CreditAnalysisResponse
    {
        /// <summary>Whether a credit application was created.</summary>
        public bool ApplicationCreated { get; set; }
        /// <summary>Enriched credit application (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, JsonElement>? ApplicationEcf { get; set; }
        /// <summary>Application id.</summary>
        public string? ApplicationId { get; set; }
        /// <summary>Per-bureau company match list (provider shape, opaque).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? BureauCompanyList { get; set; }
        /// <summary>Whether a bureau pull error occurred.</summary>
        public bool BureauPullErrorFlag { get; set; }
        /// <summary>Aggregated company info (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, JsonElement>? CompanyInfoDto { get; set; }
        /// <summary>Corporate linkage (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, JsonElement>? CorporateLinkageDto { get; set; }
        /// <summary>Date of decisioning.</summary>
        public string? DateOfDecisioning { get; set; }
        /// <summary>Whether an exact match was found.</summary>
        public bool ExactMatchFound { get; set; }
        /// <summary>Whether a list of similar matches was found.</summary>
        public bool ListOfSimilarsFound { get; set; }
        /// <summary>Whether no match was found.</summary>
        public bool NoMatchFound { get; set; }

        /// <summary>Match confidence score.</summary>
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
