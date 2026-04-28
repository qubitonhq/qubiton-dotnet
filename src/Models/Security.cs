using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/itsecurity/domainreport</c>.</summary>
    public sealed class DomainSecurityRequest
    {
        /// <summary>Domain name to analyze. Required.</summary>
        public string? Domain { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/itsecurity/domainreport</c>. Mirrors the canonical
    /// <c>DomainReportResponse</c> DTO. The deep nested cybersecurity payload
    /// (DNS, blacklist, headers, SSL, etc.) is exposed via opaque
    /// <see cref="System.Text.Json.JsonElement"/> dictionaries to keep the SDK surface
    /// small while preserving full server data.
    /// </summary>
    public sealed class DomainSecurityResponse
    {
        /// <summary>Whether the underlying provider returned an error.</summary>
        [JsonPropertyName("error")]
        public bool Error { get; set; }
        /// <summary>Top-level message.</summary>
        [JsonPropertyName("message")]
        public string? Message { get; set; }
        /// <summary>Audit timestamp.</summary>
        [JsonPropertyName("timestamp")]
        public string? TimeStamp { get; set; }
        /// <summary>Audit expiry.</summary>
        [JsonPropertyName("expire_at")]
        public string? ExpiryAt { get; set; }
        /// <summary>Subject (typically the analyzed domain).</summary>
        [JsonPropertyName("subject")]
        public string? Subject { get; set; }
        /// <summary>Audit duration string.</summary>
        [JsonPropertyName("audit_duration")]
        public string? AuditDuration { get; set; }
        /// <summary>Report id.</summary>
        [JsonPropertyName("report_id")]
        public string? ReportId { get; set; }
        /// <summary>Summary counts (emails, ssl, permutations, subdomains, ...).</summary>
        [JsonPropertyName("summary")]
        public IReadOnlyDictionary<string, JsonElement>? Summary { get; set; }
        /// <summary>Per-category scores.</summary>
        [JsonPropertyName("category_scores")]
        public IReadOnlyDictionary<string, JsonElement>? CategoryScores { get; set; }
        /// <summary>Priority counts (high, medium, low, monitor).</summary>
        [JsonPropertyName("priorities")]
        public IReadOnlyDictionary<string, JsonElement>? Priorities { get; set; }
        /// <summary>Per-element scores.</summary>
        [JsonPropertyName("element_scores")]
        public IReadOnlyDictionary<string, JsonElement>? ElementScores { get; set; }
        /// <summary>URL where the full report can be retrieved.</summary>
        [JsonPropertyName("report_url")]
        public string? ReportUrl { get; set; }
        /// <summary>Composite score.</summary>
        [JsonPropertyName("score")]
        public int Score { get; set; }
        /// <summary>Detailed inner data (DNS, blacklist, headers, ports, etc.) — opaque.</summary>
        [JsonPropertyName("data")]
        public IReadOnlyDictionary<string, JsonElement>? Data { get; set; }

        /// <summary>Provider source's unique id (BaseLookupResponse).</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp.</summary>
        public string? ValidationDate { get; set; }
    }

    /// <summary>Request for <c>POST /api/ipquality/validate</c>.</summary>
    public sealed class IpQualityRequest
    {
        /// <summary>IP address to inspect. Required.</summary>
        public string? IpAddress { get; set; }
        /// <summary>Optional user-agent string for fingerprinting.</summary>
        public string? UserAgent { get; set; }
    }

    /// <summary>Response for <c>POST /api/ipquality/validate</c>.</summary>
    public sealed class IpQualityResponse
    {
        /// <summary>Echoed IP.</summary>
        public string? IpAddress { get; set; }
        /// <summary>Echoed user-agent.</summary>
        public string? UserAgent { get; set; }
        /// <summary>Fraud score (0-100, higher is riskier).</summary>
        public int FraudScore { get; set; }
        /// <summary>Whether the IP is a proxy.</summary>
        public bool IsProxy { get; set; }
        /// <summary>Whether the IP is a VPN.</summary>
        public bool IsVPN { get; set; }
        /// <summary>Whether the VPN endpoint is currently active.</summary>
        public bool IsActiveVPN { get; set; }
        /// <summary>ISP name.</summary>
        public string? ISP { get; set; }
        /// <summary>Whether the IP belongs to a known crawler.</summary>
        public bool IsCrawler { get; set; }
        /// <summary>Whether the IP is a TOR exit node.</summary>
        public bool IsTOR { get; set; }
        /// <summary>Whether the TOR endpoint is active.</summary>
        public bool IsActiveTOR { get; set; }
        /// <summary>Recent abuse indicator.</summary>
        public bool RecentAbuse { get; set; }
        /// <summary>Owning organization.</summary>
        public string? Organization { get; set; }
        /// <summary>Geolocation latitude.</summary>
        public double Latitude { get; set; }
        /// <summary>Geolocation longitude.</summary>
        public double Longitude { get; set; }
        /// <summary>Timezone.</summary>
        public string? Timezone { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>Region / state.</summary>
        public string? Region { get; set; }
        /// <summary>Reverse DNS host.</summary>
        public string? Host { get; set; }
        /// <summary>Autonomous System Number.</summary>
        public int ASN { get; set; }
        /// <summary>Connection type.</summary>
        public string? ConnectionType { get; set; }
        /// <summary>Abuse-velocity bucket.</summary>
        public string? AbuseVelocity { get; set; }
        /// <summary>Bot status flag.</summary>
        public bool BotStatus { get; set; }
        /// <summary>Device model.</summary>
        public string? DeviceModel { get; set; }
        /// <summary>Device brand.</summary>
        public string? DeviceBrand { get; set; }
        /// <summary>Whether the device is mobile.</summary>
        public bool Mobile { get; set; }
        /// <summary>Operating system.</summary>
        public string? OperatingSystem { get; set; }
        /// <summary>Browser.</summary>
        public string? Browser { get; set; }
        /// <summary>Resolved country.</summary>
        public Country? Country { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
