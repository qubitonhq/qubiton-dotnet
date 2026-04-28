using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/businessregistration/lookup</c>.</summary>
    public sealed class BusinessRegistrationRequest
    {
        /// <summary>Legal entity name to look up. Required.</summary>
        public string? EntityName { get; set; }
        /// <summary>ISO country code. Required.</summary>
        public string? Country { get; set; }
        /// <summary>State / province (US/CA).</summary>
        public string? State { get; set; }
        /// <summary>City / locality.</summary>
        public string? City { get; set; }
        /// <summary>Government-issued registration number (when known). Pinpoints a specific record without a name search.</summary>
        public string? RegistrationNumber { get; set; }
        /// <summary>Tax id number (EIN, VAT, ...) attached to the registration (optional).</summary>
        public string? TaxIdNumber { get; set; }
    }

    /// <summary>Response for <c>POST /api/businessregistration/lookup</c>.</summary>
    public sealed class BusinessRegistrationResponse
    {
        /// <summary>Matched registrations.</summary>
        public IReadOnlyList<BusinessRegistration>? BusinessRegistrations { get; set; }
        /// <summary>Aggregated validation description.</summary>
        public string? ValidationDescription { get; set; }
        /// <summary>Whether validation passed.</summary>
        public bool? ValidationPass { get; set; }
        /// <summary>Match confidence score.</summary>
        public double? Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp (ISO-8601).</summary>
        public string? ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>A single matched business registration record.</summary>
    public sealed class BusinessRegistration
    {
        /// <summary>Government-issued registration id.</summary>
        public string? RegistrationId { get; set; }
        /// <summary>Registered legal entity name.</summary>
        public string? EntityName { get; set; }
        /// <summary>Status (Active, Inactive, Dissolved, ...).</summary>
        public string? Status { get; set; }
        /// <summary>Reason behind the status (where provided).</summary>
        public string? StatusReason { get; set; }
        /// <summary>Registered business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Human-readable description of the entity type.</summary>
        public string? BusinessEntityTypeDescription { get; set; }
        /// <summary>Registering jurisdiction.</summary>
        public string? Jurisdiction { get; set; }
        /// <summary>Registration date (ISO-8601).</summary>
        public string? RegistrationDate { get; set; }
        /// <summary>Formation date (ISO-8601).</summary>
        public string? FormationDate { get; set; }
        /// <summary>Expiration date (ISO-8601).</summary>
        public string? ExpirationDate { get; set; }
        /// <summary>Registration duration descriptor.</summary>
        public string? Duration { get; set; }
        /// <summary>Tax number tied to the registration.</summary>
        public string? TaxNumber { get; set; }
        /// <summary>Previously-registered names.</summary>
        public IReadOnlyList<string>? PreviousEntityNames { get; set; }
        /// <summary>Registered addresses.</summary>
        public IReadOnlyList<BusinessRegistrationAddress>? Addresses { get; set; }
        /// <summary>Registered officers / agents.</summary>
        public IReadOnlyList<BusinessRegistrationPerson>? Persons { get; set; }
        /// <summary>Registered phone numbers.</summary>
        public IReadOnlyList<BusinessRegistrationPhone>? Phones { get; set; }
    }

    /// <summary>Address tied to a registered business.</summary>
    public sealed class BusinessRegistrationAddress
    {
        /// <summary>Address type (Mailing, Principal, ...).</summary>
        public string? AddressType { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State / region.</summary>
        public string? State { get; set; }
        /// <summary>ZIP / postal code.</summary>
        public string? Zip { get; set; }
    }

    /// <summary>Officer / director / agent associated with a business.</summary>
    public sealed class BusinessRegistrationPerson
    {
        /// <summary>Person's name.</summary>
        public string? Name { get; set; }
        /// <summary>Designation (CEO, Director, ...).</summary>
        public string? Designation { get; set; }
        /// <summary>Per-person addresses.</summary>
        public IReadOnlyList<BusinessRegistrationAddress>? Addresses { get; set; }
    }

    /// <summary>Phone number tied to a registered business.</summary>
    public sealed class BusinessRegistrationPhone
    {
        /// <summary>Phone type.</summary>
        public string? PhoneType { get; set; }
        /// <summary>Phone number.</summary>
        public string? PhoneNumber { get; set; }
    }
}
