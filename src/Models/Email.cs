using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/email/validate</c>.</summary>
    public sealed class EmailRequest
    {
        /// <summary>Email address to validate. Required.</summary>
        public string? EmailAddress { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/email/validate</c>. Mirrors the canonical <c>EmailResponse</c> DTO
    /// — the server only returns <c>EmailType</c>, <c>EmailAddress</c>, and <c>FraudScore</c>; older
    /// fabricated fields (DNS/MX/disposable/audit) have been removed.
    /// </summary>
    public sealed class EmailResponse
    {
        /// <summary>The (possibly normalized) email address.</summary>
        public string? EmailAddress { get; set; }
        /// <summary>Detected email type.</summary>
        public string? EmailType { get; set; }
        /// <summary>Fraud score (0-100, higher is riskier).</summary>
        public int? FraudScore { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
