using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/nationalprovideridentifier/validate</c>.</summary>
    public sealed class NpiRequest
    {
        /// <summary>National Provider Identifier (10 digit). Required.</summary>
        public string? NPI { get; set; }
        /// <summary>Organization name (for HCO match).</summary>
        public string? OrganizationName { get; set; }
        /// <summary>Practitioner last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Practitioner first name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Practitioner middle name.</summary>
        public string? MiddleName { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/nationalprovideridentifier/validate</c>. Mirrors the canonical
    /// <c>NPIResponse</c> DTO — including the 15-repeat taxonomy / license / state-code blocks.
    /// </summary>
    public sealed class NpiResponse
    {
        /// <summary>NPI value (10-digit).</summary>
        public long NPI { get; set; }
        /// <summary>Provider organization name.</summary>
        public string? ProviderOrganizationName { get; set; }
        /// <summary>Provider last name.</summary>
        public string? ProviderLastName { get; set; }
        /// <summary>Provider first name.</summary>
        public string? ProviderFirstName { get; set; }
        /// <summary>Provider middle name.</summary>
        public string? ProviderMiddleName { get; set; }
        /// <summary>Provider name suffix.</summary>
        public string? ProviderNameSuffixText { get; set; }
        /// <summary>First line of the provider business mailing address.</summary>
        public string? ProviderFirstLineBusinessMailingAddress { get; set; }
        /// <summary>Second line of the provider business mailing address.</summary>
        public string? ProviderSecondLineBusinessMailingAddress { get; set; }
        /// <summary>City of the provider business mailing address.</summary>
        public string? ProviderBusinessMailingAddressCityName { get; set; }
        /// <summary>State of the provider business mailing address.</summary>
        public string? ProviderBusinessMailingAddressStateName { get; set; }
        /// <summary>Postal code of the provider business mailing address.</summary>
        public string? ProviderBusinessMailingAddressPostalCode { get; set; }
        /// <summary>Country code of the provider business mailing address.</summary>
        public string? ProviderBusinessMailingAddressCountryCode { get; set; }
        /// <summary>Telephone number on the provider business mailing address.</summary>
        public string? ProviderBusinessMailingAddressTelephoneNumber { get; set; }
        /// <summary>Last update date.</summary>
        public DateTime? LastUpdateDate { get; set; }
        /// <summary>Deactivation reason code (when applicable).</summary>
        public string? NPIDeactivationReasonCode { get; set; }
        /// <summary>Deactivation date.</summary>
        public DateTime? NPIDeactivationDate { get; set; }
        /// <summary>Reactivation date.</summary>
        public DateTime? NPIReactivationDate { get; set; }
        /// <summary>Authorized official last name.</summary>
        public string? AuthorizedOfficialLastName { get; set; }
        /// <summary>Authorized official first name.</summary>
        public string? AuthorizedOfficialFirstName { get; set; }
        /// <summary>Authorized official middle name.</summary>
        public string? AuthorizedOfficialMiddleName { get; set; }
        /// <summary>Authorized official title or position.</summary>
        public string? AuthorizedOfficialTitleorPosition { get; set; }
        /// <summary>Authorized official telephone number.</summary>
        public string? AuthorizedOfficialTelephoneNumber { get; set; }

        // Taxonomy / license repeats (15 slots) — pinned to server JSON keys with underscores.
        /// <summary>Taxonomy code 1.</summary>
        public string? HealthcareProviderTaxonomyCode_1 { get; set; }
        /// <summary>License number 1.</summary>
        public string? ProviderLicenseNumber_1 { get; set; }
        /// <summary>License state code 1.</summary>
        public string? ProviderLicenseNumberStateCode_1 { get; set; }
        /// <summary>Taxonomy code 2.</summary>
        public string? HealthcareProviderTaxonomyCode_2 { get; set; }
        /// <summary>License number 2.</summary>
        public string? ProviderLicenseNumber_2 { get; set; }
        /// <summary>License state code 2.</summary>
        public string? ProviderLicenseNumberStateCode_2 { get; set; }
        /// <summary>Taxonomy code 3.</summary>
        public string? HealthcareProviderTaxonomyCode_3 { get; set; }
        /// <summary>License number 3.</summary>
        public string? ProviderLicenseNumber_3 { get; set; }
        /// <summary>License state code 3.</summary>
        public string? ProviderLicenseNumberStateCode_3 { get; set; }
        /// <summary>Taxonomy code 4.</summary>
        public string? HealthcareProviderTaxonomyCode_4 { get; set; }
        /// <summary>License number 4.</summary>
        public string? ProviderLicenseNumber_4 { get; set; }
        /// <summary>License state code 4.</summary>
        public string? ProviderLicenseNumberStateCode_4 { get; set; }
        /// <summary>Taxonomy code 5.</summary>
        public string? HealthcareProviderTaxonomyCode_5 { get; set; }
        /// <summary>License number 5.</summary>
        public string? ProviderLicenseNumber_5 { get; set; }
        /// <summary>License state code 5.</summary>
        public string? ProviderLicenseNumberStateCode_5 { get; set; }
        /// <summary>Taxonomy code 6.</summary>
        public string? HealthcareProviderTaxonomyCode_6 { get; set; }
        /// <summary>License number 6.</summary>
        public string? ProviderLicenseNumber_6 { get; set; }
        /// <summary>License state code 6.</summary>
        public string? ProviderLicenseNumberStateCode_6 { get; set; }
        /// <summary>Taxonomy code 7.</summary>
        public string? HealthcareProviderTaxonomyCode_7 { get; set; }
        /// <summary>License number 7.</summary>
        public string? ProviderLicenseNumber_7 { get; set; }
        /// <summary>License state code 7.</summary>
        public string? ProviderLicenseNumberStateCode_7 { get; set; }
        /// <summary>Taxonomy code 8.</summary>
        public string? HealthcareProviderTaxonomyCode_8 { get; set; }
        /// <summary>License number 8.</summary>
        public string? ProviderLicenseNumber_8 { get; set; }
        /// <summary>License state code 8.</summary>
        public string? ProviderLicenseNumberStateCode_8 { get; set; }
        /// <summary>Taxonomy code 9.</summary>
        public string? HealthcareProviderTaxonomyCode_9 { get; set; }
        /// <summary>License number 9.</summary>
        public string? ProviderLicenseNumber_9 { get; set; }
        /// <summary>License state code 9.</summary>
        public string? ProviderLicenseNumberStateCode_9 { get; set; }
        /// <summary>Taxonomy code 10.</summary>
        public string? HealthcareProviderTaxonomyCode_10 { get; set; }
        /// <summary>License number 10.</summary>
        public string? ProviderLicenseNumber_10 { get; set; }
        /// <summary>License state code 10.</summary>
        public string? ProviderLicenseNumberStateCode_10 { get; set; }
        /// <summary>Taxonomy code 11.</summary>
        public string? HealthcareProviderTaxonomyCode_11 { get; set; }
        /// <summary>License number 11.</summary>
        public string? ProviderLicenseNumber_11 { get; set; }
        /// <summary>License state code 11.</summary>
        public string? ProviderLicenseNumberStateCode_11 { get; set; }
        /// <summary>Taxonomy code 12.</summary>
        public string? HealthcareProviderTaxonomyCode_12 { get; set; }
        /// <summary>License number 12.</summary>
        public string? ProviderLicenseNumber_12 { get; set; }
        /// <summary>License state code 12.</summary>
        public string? ProviderLicenseNumberStateCode_12 { get; set; }
        /// <summary>Taxonomy code 13.</summary>
        public string? HealthcareProviderTaxonomyCode_13 { get; set; }
        /// <summary>License number 13.</summary>
        public string? ProviderLicenseNumber_13 { get; set; }
        /// <summary>License state code 13.</summary>
        public string? ProviderLicenseNumberStateCode_13 { get; set; }
        /// <summary>Taxonomy code 14.</summary>
        public string? HealthcareProviderTaxonomyCode_14 { get; set; }
        /// <summary>License number 14.</summary>
        public string? ProviderLicenseNumber_14 { get; set; }
        /// <summary>License state code 14.</summary>
        public string? ProviderLicenseNumberStateCode_14 { get; set; }
        /// <summary>Taxonomy code 15.</summary>
        public string? HealthcareProviderTaxonomyCode_15 { get; set; }
        /// <summary>License number 15.</summary>
        public string? ProviderLicenseNumber_15 { get; set; }
        /// <summary>License state code 15.</summary>
        public string? ProviderLicenseNumberStateCode_15 { get; set; }

        /// <summary>Whether the entity is a sole proprietor.</summary>
        public string? IsSoleProprietor { get; set; }
        /// <summary>Whether the entity is an organization subpart.</summary>
        public string? IsOrganizationSubpart { get; set; }
        /// <summary>Parent organization legal business name.</summary>
        public string? ParentOrganizationLBN { get; set; }
        /// <summary>Parent organization Tax Identification Number.</summary>
        public string? ParentOrganizationTIN { get; set; }

        /// <summary>Taxonomy group 1.</summary>
        public string? HealthcareProviderTaxonomyGroup_1 { get; set; }
        /// <summary>Taxonomy group 2.</summary>
        public string? HealthcareProviderTaxonomyGroup_2 { get; set; }
        /// <summary>Taxonomy group 3.</summary>
        public string? HealthcareProviderTaxonomyGroup_3 { get; set; }
        /// <summary>Taxonomy group 4.</summary>
        public string? HealthcareProviderTaxonomyGroup_4 { get; set; }
        /// <summary>Taxonomy group 5.</summary>
        public string? HealthcareProviderTaxonomyGroup_5 { get; set; }
        /// <summary>Taxonomy group 6.</summary>
        public string? HealthcareProviderTaxonomyGroup_6 { get; set; }
        /// <summary>Taxonomy group 7.</summary>
        public string? HealthcareProviderTaxonomyGroup_7 { get; set; }
        /// <summary>Taxonomy group 8.</summary>
        public string? HealthcareProviderTaxonomyGroup_8 { get; set; }
        /// <summary>Taxonomy group 9.</summary>
        public string? HealthcareProviderTaxonomyGroup_9 { get; set; }
        /// <summary>Taxonomy group 10.</summary>
        public string? HealthcareProviderTaxonomyGroup_10 { get; set; }
        /// <summary>Taxonomy group 11.</summary>
        public string? HealthcareProviderTaxonomyGroup_11 { get; set; }
        /// <summary>Taxonomy group 12.</summary>
        public string? HealthcareProviderTaxonomyGroup_12 { get; set; }
        /// <summary>Taxonomy group 13.</summary>
        public string? HealthcareProviderTaxonomyGroup_13 { get; set; }
        /// <summary>Taxonomy group 14.</summary>
        public string? HealthcareProviderTaxonomyGroup_14 { get; set; }
        /// <summary>Taxonomy group 15.</summary>
        public string? HealthcareProviderTaxonomyGroup_15 { get; set; }

        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }
}
