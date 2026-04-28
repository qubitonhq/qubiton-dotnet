using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/peppol/validate</c>.</summary>
    public sealed class PeppolRequest
    {
        /// <summary>Peppol participant id (e.g. <c>0192:991825827</c>). Required.</summary>
        public string? ParticipantId { get; set; }
        /// <summary>Whether to also look up the participant in the Peppol directory.</summary>
        public bool? DirectoryLookup { get; set; }
    }

    /// <summary>Response for <c>POST /api/peppol/validate</c>.</summary>
    public sealed class PeppolResponse
    {
        /// <summary>Whether the participant id is valid.</summary>
        public bool IsValid { get; set; }
        /// <summary>Type of validation that was run.</summary>
        public string? ValidationType { get; set; }
        /// <summary>Echoed participant id.</summary>
        public string? ParticipantId { get; set; }
        /// <summary>ICD code (4-digit ISO 6523 scheme).</summary>
        public string? IcdCode { get; set; }
        /// <summary>ICD scheme name.</summary>
        public string? IcdScheme { get; set; }
        /// <summary>Identifier portion of the participant id.</summary>
        public string? Identifier { get; set; }
        /// <summary>ISO-3166 alpha-2 country.</summary>
        public string? CountryIso2 { get; set; }
        /// <summary>Whether the participant is registered in the directory.</summary>
        public bool? RegisteredInDirectory { get; set; }
        /// <summary>Participant name (when found).</summary>
        public string? ParticipantName { get; set; }
        /// <summary>Document types the participant supports.</summary>
        public IReadOnlyList<string>? DocumentTypes { get; set; }
        /// <summary>Validation errors (if any).</summary>
        public IReadOnlyList<string>? Errors { get; set; }
    }

    /// <summary>
    /// One entry returned by <c>GET /api/peppol/schemes</c>. Mirrors the server
    /// <c>SupportedPeppolScheme</c> DTO.
    /// </summary>
    public sealed class PeppolScheme
    {
        /// <summary>ICD (International Code Designator) numeric code.</summary>
        [JsonPropertyName("icdCode")]
        public string? IcdCode { get; set; }
        /// <summary>Human-readable scheme name.</summary>
        [JsonPropertyName("schemeName")]
        public string? SchemeName { get; set; }
        /// <summary>ISO 3166-1 alpha-2 country.</summary>
        [JsonPropertyName("countryIso2")]
        public string? CountryIso2 { get; set; }
        /// <summary>Description.</summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        /// <summary>Example participant id matching the scheme.</summary>
        [JsonPropertyName("exampleId")]
        public string? ExampleId { get; set; }
    }
}
