using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/corporatehierarchy/lookup</c> (US only).</summary>
    public sealed class CorporateHierarchyRequest
    {
        /// <summary>Company name. Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>Address line 1. Required.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>City. Required.</summary>
        public string? City { get; set; }
        /// <summary>State. Required.</summary>
        public string? State { get; set; }
        /// <summary>ZIP code. Required.</summary>
        public string? ZipCode { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/corporatehierarchy/lookup</c>. Server returns
    /// <c>List&lt;CorporateHierarchyResponse&gt;</c>; the SDK exposes that list via
    /// <see cref="IQubitOnClient.LookupCorporateHierarchyAsync"/>.
    /// Mirrors the canonical <c>CorporateHierarchyResponse</c> DTO whose payload is the
    /// provider's <c>ELSGenericMessage</c>.
    /// </summary>
    public sealed class CorporateHierarchyResponse
    {
        /// <summary>The provider message (Stage2Data, StandardizedAddress, InputData, ...).</summary>
        public ElsGenericMessage? ELSGenericMessage { get; set; }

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

    /// <summary>Provider-shape envelope returned in <see cref="CorporateHierarchyResponse.ELSGenericMessage"/>.</summary>
    public sealed class ElsGenericMessage
    {
        /// <summary>Stage 2 data block (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, System.Text.Json.JsonElement>? Stage2Data { get; set; }
        /// <summary>Provider message block (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, System.Text.Json.JsonElement>? Message { get; set; }
        /// <summary>Standardized address block (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, System.Text.Json.JsonElement>? StandardizedAddress { get; set; }
        /// <summary>Provider transaction id.</summary>
        [System.Text.Json.Serialization.JsonPropertyName("TRANSACTION_ID")]
        public int TransactionId { get; set; }
        /// <summary>Echoed input data block (provider shape, opaque).</summary>
        public IReadOnlyDictionary<string, System.Text.Json.JsonElement>? InputData { get; set; }
    }

    /// <summary>Request for <c>POST /api/company/hierarchy/lookup</c>.</summary>
    public sealed class HierarchyRequest
    {
        /// <summary>Identifier value (e.g. DUNS or registration id). Required.</summary>
        public string? Identifier { get; set; }
        /// <summary>Identifier type (e.g. <c>DUNS</c>). Required.</summary>
        public string? IdentifierType { get; set; }
        /// <summary>ISO country code.</summary>
        public string? Country { get; set; }
        /// <summary>Provider-specific options string.</summary>
        public string? Options { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/company/hierarchy/lookup</c>. Mirrors the canonical
    /// <c>HierarchyLookupResponse</c> DTO. The parent record contains nested children of the same
    /// <see cref="HierarchyCompany"/> shape.
    /// </summary>
    public sealed class HierarchyResponse
    {
        /// <summary>Parent (root) company.</summary>
        public HierarchyCompany? Parent { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One company node in a parent/child hierarchy. The same shape recurses via <see cref="Children"/>.</summary>
    public sealed class HierarchyCompany
    {
        /// <summary>Company name.</summary>
        public string? CompanyName { get; set; }
        /// <summary>DBA / trading name.</summary>
        public string? CompanyNameDBA { get; set; }
        /// <summary>Business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Identifier scheme → values (DUNS, registration id, ...).</summary>
        public IReadOnlyDictionary<string, string[]>? Identifiers { get; set; }
        /// <summary>Addresses.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, System.Text.Json.JsonElement>>? Address { get; set; }
        /// <summary>Phones.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, System.Text.Json.JsonElement>>? Phones { get; set; }
        /// <summary>Emails.</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, System.Text.Json.JsonElement>>? Emails { get; set; }
        /// <summary>Persons (officers / directors).</summary>
        public IReadOnlyList<IReadOnlyDictionary<string, System.Text.Json.JsonElement>>? Persons { get; set; }
        /// <summary>Country.</summary>
        public Country? Country { get; set; }
        /// <summary>Children (recursive).</summary>
        public IReadOnlyList<HierarchyCompany>? Children { get; set; }
    }
}
