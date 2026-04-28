using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/esg/Scores</c>.
    /// On the wire <c>Country</c> and <c>Domain</c> are sent as query string parameters
    /// and the body carries only <c>{ESGId, CompanyName}</c>.
    /// </summary>
    public sealed class EsgRequest
    {
        /// <summary>Company name. Required (sent in body).</summary>
        public string? CompanyName { get; set; }
        /// <summary>
        /// Optional ESG record id to anchor the lookup to a specific row (sent in body).
        /// When <c>null</c> / unset the server resolves by company name. Nullable so that
        /// callers can omit the field rather than send a sentinel <c>0</c>.
        /// </summary>
        public int? ESGId { get; set; }
        /// <summary>ISO country code (sent as the <c>?country=</c> query parameter).</summary>
        public string? Country { get; set; }
        /// <summary>Optional company domain (sent as the <c>?domain=</c> query parameter).</summary>
        public string? Domain { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/esg/Scores</c>. Server returns a list — the SDK exposes the
    /// response items via <c>IReadOnlyList&lt;EsgResponse&gt;</c>.
    /// Mirrors the canonical <c>ESGScoringResponse</c> DTO, including its server JSON
    /// property names (lowercase short keys: <c>e</c>, <c>s</c>, <c>g</c>, <c>toprecords</c>).
    /// </summary>
    public sealed class EsgResponse
    {
        /// <summary>ESG record id.</summary>
        [JsonPropertyName("ESGId")]
        public int ESGId { get; set; }
        /// <summary>Company name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        /// <summary>Company description.</summary>
        [JsonPropertyName("company_desc")]
        public string? CompanyDesc { get; set; }
        /// <summary>Letter grade.</summary>
        [JsonPropertyName("grade")]
        public string? Grade { get; set; }
        /// <summary>Stock exchange symbol.</summary>
        [JsonPropertyName("exchange_symbol")]
        public string? ExchangeSymbol { get; set; }
        /// <summary>Stock ticker symbol.</summary>
        [JsonPropertyName("stock_symbol")]
        public string? StockSymbol { get; set; }
        /// <summary>Industry id.</summary>
        [JsonPropertyName("industry")]
        public int Industry { get; set; }
        /// <summary>Country id.</summary>
        [JsonPropertyName("country")]
        public int Country { get; set; }
        /// <summary>Environment score (server JSON key <c>e</c>).</summary>
        [JsonPropertyName("e")]
        public int EnvironmentScore { get; set; }
        /// <summary>Social score (server JSON key <c>s</c>).</summary>
        [JsonPropertyName("s")]
        public int SocialScore { get; set; }
        /// <summary>Governance score (server JSON key <c>g</c>).</summary>
        [JsonPropertyName("g")]
        public int GovernanceScore { get; set; }
        /// <summary>Total ESG score.</summary>
        [JsonPropertyName("total")]
        public int Total { get; set; }
        /// <summary>Historical scores.</summary>
        [JsonPropertyName("progress")]
        public IReadOnlyList<EsgProgress>? Progress { get; set; }
        /// <summary>Competitor benchmarks (server JSON key <c>toprecords</c>).</summary>
        [JsonPropertyName("toprecords")]
        public EsgTopRecords? TopRecords { get; set; }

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

    /// <summary>Historical ESG snapshot.</summary>
    public sealed class EsgProgress
    {
        /// <summary>Snapshot date.</summary>
        [JsonPropertyName("date")]
        public string? Date { get; set; }
        /// <summary>Environment score.</summary>
        [JsonPropertyName("e")]
        public int EnvironmentScore { get; set; }
        /// <summary>Social score.</summary>
        [JsonPropertyName("s")]
        public int SocialScore { get; set; }
        /// <summary>Governance score.</summary>
        [JsonPropertyName("g")]
        public int GovernanceScore { get; set; }
        /// <summary>Total.</summary>
        [JsonPropertyName("total")]
        public int Total { get; set; }
    }

    /// <summary>Competitor benchmark wrapper.</summary>
    public sealed class EsgTopRecords
    {
        /// <summary>Top competitors.</summary>
        [JsonPropertyName("top")]
        public IReadOnlyList<EsgCompetitor>? Top { get; set; }
    }

    /// <summary>Competitor ESG snapshot used for benchmarking.</summary>
    public sealed class EsgCompetitor
    {
        /// <summary>Competitor id.</summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }
        /// <summary>Competitor name.</summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        /// <summary>Letter grade.</summary>
        [JsonPropertyName("grade")]
        public string? Grade { get; set; }
        /// <summary>Stock exchange symbol.</summary>
        [JsonPropertyName("exchange_symbol")]
        public string? ExchangeSymbol { get; set; }
        /// <summary>Stock ticker symbol.</summary>
        [JsonPropertyName("stock_symbol")]
        public string? StockSymbol { get; set; }
        /// <summary>Industry id.</summary>
        [JsonPropertyName("industry")]
        public int Industry { get; set; }
        /// <summary>Country id.</summary>
        [JsonPropertyName("country")]
        public int Country { get; set; }
        /// <summary>Company description.</summary>
        [JsonPropertyName("company_desc")]
        public string? CompanyDesc { get; set; }
        /// <summary>Environment score.</summary>
        [JsonPropertyName("e")]
        public float EnvironmentScore { get; set; }
        /// <summary>Social score.</summary>
        [JsonPropertyName("s")]
        public float SocialScore { get; set; }
        /// <summary>Governance score.</summary>
        [JsonPropertyName("g")]
        public float GovernanceScore { get; set; }
        /// <summary>Total.</summary>
        [JsonPropertyName("total")]
        public float Total { get; set; }
    }
}
