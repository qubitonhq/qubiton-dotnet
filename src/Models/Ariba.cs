using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for SAP Ariba supplier endpoints.</summary>
    public sealed class AribaSupplierRequest
    {
        /// <summary>Ariba network id (ANID). Required.</summary>
        public string? Anid { get; set; }
    }

    /// <summary>
    /// Response for SAP Ariba supplier endpoints. Mirrors the canonical
    /// <c>SupplierEntityResponse</c> / <c>SupplierEntityValidationResponse</c>. The actual
    /// supplier payload is nested inside <see cref="SupplierEntity"/> (server JSON key
    /// <c>supplierEntity</c>).
    /// Server returns <c>List&lt;SupplierEntityResponse&gt;</c> for <c>lookup</c> and a single
    /// object for <c>validate</c>; <see cref="IQubitOnClient.LookupAribaSupplierAsync"/> exposes
    /// the lookup as <c>IReadOnlyList&lt;AribaSupplierResponse&gt;</c>.
    /// </summary>
    public sealed class AribaSupplierResponse
    {
        /// <summary>Resolved supplier entity payload.</summary>
        public AribaSupplierEntity? SupplierEntity { get; set; }

        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp.</summary>
        public DateTime? ValidationDate { get; set; }
        /// <summary>Validation observations (validate variant).</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>Resolved Ariba supplier entity. Mirrors the server <c>SupplierEntity</c> shape.</summary>
    public sealed class AribaSupplierEntity
    {
        /// <summary>Supplier name.</summary>
        public string? SupplierName { get; set; }
        /// <summary>Supplier id.</summary>
        public string? SupplierID { get; set; }
        /// <summary>Title.</summary>
        public string? Title { get; set; }
        /// <summary>Description.</summary>
        public string? Description { get; set; }
        /// <summary>Legal name.</summary>
        public string? LegalName { get; set; }
        /// <summary>State of incorporation.</summary>
        public string? StateOfIncorporation { get; set; }
        /// <summary>Organization type.</summary>
        public string? OrganizationType { get; set; }
        /// <summary>Business type.</summary>
        public string? BusinessType { get; set; }
        /// <summary>Year founded.</summary>
        public string? YearFounded { get; set; }
        /// <summary>Revenue (string per server).</summary>
        public string? Revenue { get; set; }
        /// <summary>Number of employees (string per server).</summary>
        public string? NoOfEmployees { get; set; }
        /// <summary>Supplier website.</summary>
        public string? SupplierWebsite { get; set; }
        /// <summary>Certifications.</summary>
        public IReadOnlyList<string>? Certifications { get; set; }
        /// <summary>Address.</summary>
        public AddressResponse? Address { get; set; }
        /// <summary>Ship-to / services locations.</summary>
        public IReadOnlyList<string>? ShipToOrServicesLocations { get; set; }
        /// <summary>Product / service categories.</summary>
        public IReadOnlyList<string>? ProductAndServiceCategories { get; set; }
        /// <summary>Industry types.</summary>
        public IReadOnlyList<string>? Industries { get; set; }
        /// <summary>Showcase projects.</summary>
        public IReadOnlyList<AribaSupplierShowCase>? SupplierShowCases { get; set; }
        /// <summary>Activity records.</summary>
        public IReadOnlyList<AribaSupplierActivity>? SupplierActivity { get; set; }
    }

    /// <summary>Supplier showcase project.</summary>
    public sealed class AribaSupplierShowCase
    {
        /// <summary>Project name.</summary>
        public string? ProjectName { get; set; }
        /// <summary>Project description.</summary>
        public string? ProjectDescription { get; set; }
    }

    /// <summary>Supplier activity record.</summary>
    public sealed class AribaSupplierActivity
    {
        /// <summary>Transacting relationships count.</summary>
        public string? TransactingRelationships { get; set; }
        /// <summary>Transaction count.</summary>
        public string? TransactionCount { get; set; }
        /// <summary>Transaction spend.</summary>
        public string? TransactionSpend { get; set; }
        /// <summary>Subscription level.</summary>
        public string? Subscription { get; set; }
        /// <summary>Sourcing info.</summary>
        public string? SourcingInfo { get; set; }
        /// <summary>Posting responses.</summary>
        public string? PostingResponses { get; set; }
        /// <summary>Times awarded.</summary>
        public string? TimesAwarded { get; set; }
        /// <summary>Times shortlisted.</summary>
        public string? TimesShortlisted { get; set; }
    }
}
