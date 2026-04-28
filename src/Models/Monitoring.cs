using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/continuous-screening/screen</c>.
    /// NOTE: this endpoint is currently a stub that returns HTTP 501.
    /// </summary>
    public sealed class ContinuousScreeningRequest
    {
        /// <summary>Entity name to monitor. Required.</summary>
        public string? EntityName { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        public string? Country { get; set; }
        /// <summary>Optional identifier (e.g. EIN, registration number).</summary>
        public string? IdentityNumber { get; set; }
        /// <summary>Type of identifier supplied in <see cref="IdentityNumber"/>.</summary>
        public string? IdentityNumberType { get; set; }
        /// <summary>Optional webhook URL for match notifications.</summary>
        public string? CallbackUrl { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/continuous-screening/screen</c> — currently undefined
    /// (the server returns 501); this opaque shape exists for forward compatibility.
    /// </summary>
    public sealed class ContinuousScreeningResponse
    {
        /// <summary>Monitoring registration id.</summary>
        public string? MonitoringId { get; set; }
        /// <summary>Current status (Active, Disabled, ...).</summary>
        public string? Status { get; set; }
        /// <summary>When the monitor was enrolled.</summary>
        public string? EnrolledAt { get; set; }
        /// <summary>When the next screening run is scheduled.</summary>
        public string? NextScreeningAt { get; set; }
        /// <summary>Matches discovered so far.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Matches { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// Request for <c>POST /api/bulkstatus/check</c>.
    /// Mirrors the canonical server <c>CallBackRequest</c> shape (a single GUID field
    /// named <c>CallBackID</c>; the SDK exposes it as <see cref="CallBackId"/>).
    /// </summary>
    public sealed class BulkStatusRequest
    {
        /// <summary>
        /// Bulk job id (returned at submission). Required.
        /// Sent on the wire as <c>CallBackID</c> (PascalCase, server-pinned).
        /// </summary>
        public Guid CallBackId { get; set; }
    }

    /// <summary>Response for <c>POST /api/bulkstatus/check</c>. Mirrors server <c>CheckStatusResponse</c>.</summary>
    public sealed class BulkStatusResponse
    {
        /// <summary>
        /// Echoed callback / job id. Pinned to wire key <c>callBackID</c> for parity with the
        /// request side and consistency with the camelCase serializer policy (the server returns
        /// the field as <c>callBackID</c> after JSON serialization).
        /// </summary>
        [JsonPropertyName("callBackID")]
        public Guid CallBackID { get; set; }
        /// <summary>URL where the result file can be retrieved when status is complete (server type is <c>Uri</c>).</summary>
        public Uri? PickUpUrl { get; set; }
        /// <summary>Status code string (e.g. <c>InProgress</c>, <c>Completed</c>).</summary>
        public string? Status { get; set; }
        /// <summary>Status description.</summary>
        public string? StatusDescription { get; set; }
        /// <summary>Total record count.</summary>
        public int TotalRecords { get; set; }
        /// <summary>Records processed so far.</summary>
        public int ProcessedRecords { get; set; }
    }
}
