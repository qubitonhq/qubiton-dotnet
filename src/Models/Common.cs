using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>ISO 3166 country reference returned by the API.</summary>
    public sealed class Country
    {
        /// <summary>Localized country name.</summary>
        public string? CountryName { get; set; }
        /// <summary>ISO 3166-1 alpha-2 code (e.g. <c>US</c>).</summary>
        public string? CountryISO2 { get; set; }
        /// <summary>ISO 3166-1 alpha-3 code (e.g. <c>USA</c>).</summary>
        public string? CountryISO3 { get; set; }
        /// <summary>Continent the country belongs to.</summary>
        public string? Continent { get; set; }
        /// <summary>Alternate / historical country name when applicable.</summary>
        public string? AlternateCountry { get; set; }
    }

    /// <summary>A single key/value validation observation returned by an API call.</summary>
    public sealed class ValidationResult
    {
        /// <summary>Validation key (machine-readable code).</summary>
        public string? Key { get; set; }
        /// <summary>Validation value (typically a code or boolean).</summary>
        public string? Value { get; set; }
        /// <summary>Human-readable description.</summary>
        public string? Description { get; set; }
    }

    /// <summary>
    /// Common metadata fields returned on most validation/lookup responses.
    /// Concrete response types include these via composition.
    /// </summary>
    public sealed class ResponseMetadata
    {
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id for the request, when present.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id for the request.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
