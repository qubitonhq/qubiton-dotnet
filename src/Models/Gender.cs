namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/genderize/identifygender</c>.</summary>
    public sealed class GenderRequest
    {
        /// <summary>Person name. Required.</summary>
        public string? Name { get; set; }
        /// <summary>Optional ISO country code to bias the prediction.</summary>
        public string? Country { get; set; }
    }

    /// <summary>Response for <c>POST /api/genderize/identifygender</c>. Mirrors <c>GenderizeResponse</c>.</summary>
    public sealed class GenderResponse
    {
        /// <summary>Echoed name.</summary>
        public string? Name { get; set; }
        /// <summary>Predicted gender.</summary>
        public string? Gender { get; set; }
        /// <summary>Confidence string (server-side type is <c>string</c>, not numeric).</summary>
        public string? Confidence { get; set; }
        /// <summary>Echoed country code.</summary>
        public string? Country { get; set; }
    }
}
