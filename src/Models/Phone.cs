using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/phone/validate</c>.</summary>
    public sealed class PhoneRequest
    {
        /// <summary>Phone number, in international or national format. Required.</summary>
        public string? PhoneNumber { get; set; }
        /// <summary>ISO country code (helps disambiguate national-format numbers). Required.</summary>
        public string? Country { get; set; }
        /// <summary>Optional extension.</summary>
        public string? PhoneExtension { get; set; }
        /// <summary>Validation options (alternate-country search). Server defaults to enabled when omitted.</summary>
        public PhoneRequestOptions? Options { get; set; }
    }

    /// <summary>Per-request validation options for <see cref="PhoneRequest"/>.</summary>
    public sealed class PhoneRequestOptions
    {
        /// <summary>
        /// When <c>true</c>, the validator probes alternate countries that share the dial code
        /// and returns possible interpretations in <see cref="PhoneResponse.AlternatePhoneCountries"/>.
        /// Server default is <c>true</c>.
        /// </summary>
        public bool SearchForAlternateCountries { get; set; }
    }

    /// <summary>Response for <c>POST /api/phone/validate</c>.</summary>
    public sealed class PhoneResponse
    {
        /// <summary>Normalized phone number.</summary>
        public string? PhoneNumber { get; set; }
        /// <summary>Extension echoed from input.</summary>
        public string? PhoneExtension { get; set; }
        /// <summary>Country dialing code (e.g. "+1").</summary>
        public string? PhoneCountryCode { get; set; }
        /// <summary>Full E.164 phone number.</summary>
        public string? FullPhoneNumber { get; set; }
        /// <summary>Fraud score (0-100, higher is riskier).</summary>
        public int? FraudScore { get; set; }
        /// <summary>Resolved country.</summary>
        public Country? Country { get; set; }
        /// <summary>When the input is ambiguous, possible alternate countries.</summary>
        public IReadOnlyList<AlternatePhoneCountry>? AlternatePhoneCountries { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>Possible alternate-country interpretation for an ambiguous phone number.</summary>
    public sealed class AlternatePhoneCountry
    {
        /// <summary>Full E.164 phone number under this interpretation.</summary>
        public string? FullPhoneNumber { get; set; }
        /// <summary>Country under this interpretation.</summary>
        public Country? Country { get; set; }
    }
}
