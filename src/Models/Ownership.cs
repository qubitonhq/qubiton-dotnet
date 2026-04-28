using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/beneficialownership/lookup</c>.</summary>
    public sealed class BeneficialOwnershipRequest
    {
        /// <summary>Company name. Required.</summary>
        public string? CompanyName { get; set; }
        /// <summary>ISO country alpha-2. Required.</summary>
        public string? CountryIso2 { get; set; }
        /// <summary>UBO threshold (e.g. <c>25</c> = 25%).</summary>
        public string? UboThreshold { get; set; }
        /// <summary>Maximum nesting layers to traverse.</summary>
        public string? MaxLayers { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/beneficialownership/lookup</c>. Mirrors the canonical
    /// <c>BeneficialOwnershipLookupResponse</c> DTO.
    /// </summary>
    public sealed class BeneficialOwnershipResponse
    {
        /// <summary>Resolved ownership tree.</summary>
        [JsonPropertyName("ownershipTreeField")]
        public OwnershipTreeField? OwnershipTreeField { get; set; }

        /// <summary>Provider response code.</summary>
        [JsonPropertyName("responseCodeField")]
        public string? ResponseCodeField { get; set; }

        /// <summary>Provider response details.</summary>
        [JsonPropertyName("responseDetailsField")]
        public string? ResponseDetailsField { get; set; }

        /// <summary>Top-level message.</summary>
        [JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>Error envelope (when present).</summary>
        [JsonPropertyName("ErrorResponse")]
        public OwnershipErrorResponse? ErrorResponse { get; set; }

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

    /// <summary>Ownership tree returned by the provider.</summary>
    public sealed class OwnershipTreeField
    {
        /// <summary>Internal id.</summary>
        [JsonPropertyName("idField")]
        public string? IdField { get; set; }
        /// <summary>Company name.</summary>
        [JsonPropertyName("nameField")]
        public string? NameField { get; set; }
        /// <summary>Address (string representation).</summary>
        [JsonPropertyName("addressField")]
        public string? AddressField { get; set; }
        /// <summary>Tree nodes.</summary>
        [JsonPropertyName("nodesField")]
        public IReadOnlyList<OwnershipNode>? NodesField { get; set; }
        /// <summary>Ultimate beneficial owners.</summary>
        [JsonPropertyName("ultimateBeneficialOwnersField")]
        public IReadOnlyList<UltimateBeneficialOwner>? UltimateBeneficialOwners { get; set; }
        /// <summary>Status.</summary>
        [JsonPropertyName("statusField")]
        public string? StatusField { get; set; }
        /// <summary>Error status extra info.</summary>
        [JsonPropertyName("errorStatusExtraInfoField")]
        public string? ErrorStatusExtraInfoField { get; set; }
        /// <summary>UBO threshold.</summary>
        [JsonPropertyName("uboThresholdField")]
        public double UboThresholdField { get; set; }
        /// <summary>Maximum credit cost.</summary>
        [JsonPropertyName("maxCreditCostField")]
        public int MaxCreditCostField { get; set; }
        /// <summary>Maximum layers.</summary>
        [JsonPropertyName("maxLayersField")]
        public int MaxLayersField { get; set; }
        /// <summary>Date created (provider).</summary>
        [JsonPropertyName("dateCreatedField")]
        public DateTime DateCreatedField { get; set; }
        /// <summary>Registration authority.</summary>
        [JsonPropertyName("regAuthField")]
        public string? RegAuthField { get; set; }
        /// <summary>Retrieval location.</summary>
        [JsonPropertyName("retrievalLocationField")]
        public string? RetrievalLocationField { get; set; }
        /// <summary>Total credits spent.</summary>
        [JsonPropertyName("totalCreditsSpentField")]
        public int TotalCreditsSpentField { get; set; }
        /// <summary>Unwrap fee.</summary>
        [JsonPropertyName("unwrapFeeField")]
        public int UnwrapFeeField { get; set; }
        /// <summary>Country ISO.</summary>
        [JsonPropertyName("countryISOField")]
        public string? CountryISOField { get; set; }
        /// <summary>Company code.</summary>
        [JsonPropertyName("companyCodeField")]
        public string? CompanyCodeField { get; set; }
        /// <summary>Continuation keys used.</summary>
        [JsonPropertyName("continuationKeysUsedField")]
        public IReadOnlyList<string>? ContinuationKeysUsedField { get; set; }
        /// <summary>Source of data (e.g., "Companies House PSC", "Brønnøysund").</summary>
        [JsonPropertyName("dataSource")]
        public string? DataSource { get; set; }
        /// <summary>Date the registry data was last updated (ISO 8601).</summary>
        [JsonPropertyName("registryDataDate")]
        public string? RegistryDataDate { get; set; }
    }

    /// <summary>One node in the ownership tree.</summary>
    public sealed class OwnershipNode
    {
        /// <summary>Tree level.</summary>
        [JsonPropertyName("levelField")]
        public int LevelField { get; set; }
        /// <summary>Entity at this node.</summary>
        [JsonPropertyName("entityField")]
        public OwnershipEntity? EntityField { get; set; }
        /// <summary>Outgoing edges.</summary>
        [JsonPropertyName("edgesField")]
        public IReadOnlyList<OwnershipEdge>? EdgesField { get; set; }
        /// <summary>Rolled-up ownership percentage at this node.</summary>
        [JsonPropertyName("rollupPercentageField")]
        public double RollupPercentageField { get; set; }
    }

    /// <summary>An entity referenced inside an ownership tree.</summary>
    public sealed class OwnershipEntity
    {
        /// <summary>Internal id.</summary>
        [JsonPropertyName("idField")]
        public string? IdField { get; set; }
        /// <summary>Type (Person, Company, ...).</summary>
        [JsonPropertyName("typeField")]
        public string? TypeField { get; set; }
        /// <summary>Display name.</summary>
        [JsonPropertyName("nameField")]
        public string? NameField { get; set; }
        /// <summary>Name in English.</summary>
        [JsonPropertyName("nameInEnglishField")]
        public string? NameInEnglishField { get; set; }
        /// <summary>Country ISO.</summary>
        [JsonPropertyName("countryISOField")]
        public string? CountryISOField { get; set; }
        /// <summary>Company code.</summary>
        [JsonPropertyName("companyCodeField")]
        public string? CompanyCodeField { get; set; }
        /// <summary>Address (string representation).</summary>
        [JsonPropertyName("addressField")]
        public string? AddressField { get; set; }
        /// <summary>Provider links.</summary>
        [JsonPropertyName("linksField")]
        public OwnershipLinks? LinksField { get; set; }
        /// <summary>Registration authority name.</summary>
        [JsonPropertyName("registrationAuthorityField")]
        public string? RegistrationAuthorityField { get; set; }
        /// <summary>Registration authority code.</summary>
        [JsonPropertyName("registrationAuthorityCodeField")]
        public string? RegistrationAuthorityCodeField { get; set; }
        /// <summary>Date of birth (ISO 8601).</summary>
        [JsonPropertyName("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Nationality / citizenship.</summary>
        [JsonPropertyName("nationality")]
        public string? Nationality { get; set; }
        /// <summary>Country of residence.</summary>
        [JsonPropertyName("countryOfResidence")]
        public string? CountryOfResidence { get; set; }
        /// <summary>Nature of control.</summary>
        [JsonPropertyName("natureOfControl")]
        public string? NatureOfControl { get; set; }
    }

    /// <summary>Provider link metadata.</summary>
    public sealed class OwnershipLinks
    {
        /// <summary>Enhanced profile link.</summary>
        [JsonPropertyName("enhancedProfileField")]
        public string? EnhancedProfileField { get; set; }
    }

    /// <summary>One edge between ownership nodes.</summary>
    public sealed class OwnershipEdge
    {
        /// <summary>Target node id.</summary>
        [JsonPropertyName("nodeIdField")]
        public string? NodeIdField { get; set; }
        /// <summary>Edge type.</summary>
        [JsonPropertyName("typeField")]
        public string? TypeField { get; set; }
        /// <summary>Ownership percentage.</summary>
        [JsonPropertyName("percentageField")]
        public double? PercentageField { get; set; }
        /// <summary>Whether the relationship is circular.</summary>
        [JsonPropertyName("isCircularField")]
        public bool IsCircularField { get; set; }
        /// <summary>Role.</summary>
        [JsonPropertyName("roleField")]
        public string? RoleField { get; set; }
        /// <summary>Per-share holdings.</summary>
        [JsonPropertyName("shareholdingsField")]
        public IReadOnlyList<OwnershipShareholding>? ShareholdingsField { get; set; }
    }

    /// <summary>One shareholding entry.</summary>
    public sealed class OwnershipShareholding
    {
        /// <summary>Whether jointly held.</summary>
        [JsonPropertyName("isJointlyHeldField")]
        public bool? IsJointlyHeldField { get; set; }
        /// <summary>Joint holding group id.</summary>
        [JsonPropertyName("jointHoldingGroupIdField")]
        public string? JointHoldingGroupIdField { get; set; }
        /// <summary>Percentage.</summary>
        [JsonPropertyName("percentageField")]
        public double? PercentageField { get; set; }
    }

    /// <summary>Ultimate beneficial owner record.</summary>
    public sealed class UltimateBeneficialOwner
    {
        /// <summary>Internal id.</summary>
        [JsonPropertyName("idField")]
        public string? IdField { get; set; }
        /// <summary>Display name.</summary>
        [JsonPropertyName("nameField")]
        public string? NameField { get; set; }
        /// <summary>Name in English.</summary>
        [JsonPropertyName("nameInEnglishField")]
        public string? NameInEnglishField { get; set; }
        /// <summary>Ownership percentage (server returns this as a string).</summary>
        [JsonPropertyName("percentageField")]
        public string? PercentageField { get; set; }
        /// <summary>Entity type (Person, Company, ...).</summary>
        [JsonPropertyName("entityTypeField")]
        public string? EntityTypeField { get; set; }
        /// <summary>Address (string representation).</summary>
        [JsonPropertyName("addressField")]
        public string? AddressField { get; set; }
        /// <summary>Date of birth.</summary>
        [JsonPropertyName("dateOfBirth")]
        public string? DateOfBirth { get; set; }
        /// <summary>Nationality.</summary>
        [JsonPropertyName("nationality")]
        public string? Nationality { get; set; }
        /// <summary>Country of residence.</summary>
        [JsonPropertyName("countryOfResidence")]
        public string? CountryOfResidence { get; set; }
        /// <summary>Nature of control.</summary>
        [JsonPropertyName("natureOfControl")]
        public string? NatureOfControl { get; set; }
        /// <summary>Date when ownership/control was notified or registered.</summary>
        [JsonPropertyName("notifiedDate")]
        public string? NotifiedDate { get; set; }
        /// <summary>Whether control is direct or indirect.</summary>
        [JsonPropertyName("controlType")]
        public string? ControlType { get; set; }
        /// <summary>Status (Active, Ceased, ...).</summary>
        [JsonPropertyName("status")]
        public string? Status { get; set; }
    }

    /// <summary>Error envelope returned in <see cref="BeneficialOwnershipResponse.ErrorResponse"/>.</summary>
    public sealed class OwnershipErrorResponse
    {
        /// <summary>HTTP-style status code.</summary>
        public int StatusCode { get; set; }
        /// <summary>Status string.</summary>
        public string? Status { get; set; }
        /// <summary>Human-readable message.</summary>
        public string? Message { get; set; }
    }
}
