using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>
    /// Request for <c>POST /api/bank/validate</c> — bank account number validation
    /// with account-holder verification.
    /// </summary>
    public sealed class BankRequest
    {
        /// <summary>Account number (basic / national format).</summary>
        public string? AccountNumber { get; set; }
        /// <summary>Type of bank number (e.g. <c>IBAN</c>, <c>ACCOUNT</c>, <c>CLABE</c>) — discriminator for downstream routing.</summary>
        public string? BankNumberType { get; set; }
        /// <summary>Internal validation id (set by server on bulk flows).</summary>
        public long? BankAccountValidationId { get; set; }
        /// <summary>Account type (Checking, Savings, etc.).</summary>
        public string? AccountType { get; set; }
        /// <summary>Individual account-holder first name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Individual account-holder last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Business account-holder name (use FirstName/LastName for individuals).</summary>
        public string? BusinessName { get; set; }
        /// <summary>Business entity type (LLC, Sole Proprietor, etc.).</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Composite account-holder display name.</summary>
        public string? BankAccountHolder { get; set; }
        /// <summary>Account-holder tax id number (SSN/EIN/etc.).</summary>
        public string? TaxIdNumber { get; set; }
        /// <summary>Type of tax id (SSN, EIN, ...).</summary>
        public string? TaxType { get; set; }
        /// <summary>Account-holder date of birth.</summary>
        public DateTime? DateOfBirth { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State / region.</summary>
        public string? State { get; set; }
        /// <summary>Postal / ZIP code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>ISO country code or full name. Required.</summary>
        public string? Country { get; set; }
        /// <summary>Bank routing / sort code / etc.</summary>
        public string? BankCode { get; set; }
        /// <summary>SWIFT/BIC code.</summary>
        public string? SwiftCode { get; set; }
        /// <summary>Bank Giro number.</summary>
        public string? BankGiro { get; set; }
        /// <summary>ISO 4217 currency code of the account.</summary>
        public string? BankCurrencyCode { get; set; }
        /// <summary>Country of the underlying entity (vendor) when different from the bank country.</summary>
        public string? EntityCountry { get; set; }
        /// <summary>Bank name.</summary>
        public string? BankName { get; set; }
        /// <summary>IBAN.</summary>
        public string? IBAN { get; set; }
        /// <summary>CLABE (Mexico).</summary>
        public string? CLABE { get; set; }
        /// <summary>CBU (Argentina) — 22-digit Clave Bancaria Uniforme.</summary>
        public string? CBU { get; set; }
        /// <summary>Whether to fetch IFSC details (India).</summary>
        public bool? IfscDetails { get; set; }
        /// <summary>If true, BankPro continues even when tax validation fails.</summary>
        public bool? ContinueBankValidationOnTaxFailure { get; set; }
        /// <summary>Optional callback URL for asynchronous webhook delivery.</summary>
        public string? CallbackUrl { get; set; }
    }

    /// <summary>
    /// Request for <c>POST /api/bankaccount/pro/validate</c> — premium bank analytics
    /// with ownership verification and confidence scoring.
    /// <para>
    /// Server-side this endpoint accepts <c>BankAccountNumberRequest</c> (the SAME shape as
    /// <see cref="BankRequest"/>); the SDK exposes a parallel type so callers can express
    /// "I'm calling the Pro endpoint" without ambiguity. Field set mirrors <see cref="BankRequest"/>
    /// 1:1 — both endpoints accept the full account-holder, address, tax-id, and bank routing
    /// information; the Pro endpoint differs only in the response analytics it produces.
    /// </para>
    /// </summary>
    public sealed class BankProRequest
    {
        /// <summary>Account number (basic / national format).</summary>
        public string? AccountNumber { get; set; }
        /// <summary>Type of bank number (e.g. <c>IBAN</c>, <c>ACCOUNT</c>, <c>CLABE</c>) — discriminator for downstream routing.</summary>
        public string? BankNumberType { get; set; }
        /// <summary>Internal validation id (set by server on bulk flows).</summary>
        public long? BankAccountValidationId { get; set; }
        /// <summary>Account type (Checking, Savings, etc.).</summary>
        public string? AccountType { get; set; }
        /// <summary>Individual account-holder first name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Individual account-holder last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Business account-holder name (use FirstName/LastName for individuals).</summary>
        public string? BusinessName { get; set; }
        /// <summary>Business entity type (LLC, Sole Proprietor, etc.).</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>Composite account-holder display name.</summary>
        public string? BankAccountHolder { get; set; }
        /// <summary>Account-holder tax id number (SSN/EIN/etc.).</summary>
        public string? TaxIdNumber { get; set; }
        /// <summary>Type of tax id (SSN, EIN, ...).</summary>
        public string? TaxType { get; set; }
        /// <summary>Account-holder date of birth.</summary>
        public DateTime? DateOfBirth { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State / region.</summary>
        public string? State { get; set; }
        /// <summary>Postal / ZIP code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>ISO country code or full name. Required.</summary>
        public string? Country { get; set; }
        /// <summary>Bank routing / sort code / etc.</summary>
        public string? BankCode { get; set; }
        /// <summary>SWIFT/BIC code.</summary>
        public string? SwiftCode { get; set; }
        /// <summary>Bank Giro number.</summary>
        public string? BankGiro { get; set; }
        /// <summary>ISO 4217 currency code of the account.</summary>
        public string? BankCurrencyCode { get; set; }
        /// <summary>Country of the underlying entity (vendor) when different from the bank country.</summary>
        public string? EntityCountry { get; set; }
        /// <summary>Bank name.</summary>
        public string? BankName { get; set; }
        /// <summary>IBAN.</summary>
        public string? IBAN { get; set; }
        /// <summary>CLABE (Mexico).</summary>
        public string? CLABE { get; set; }
        /// <summary>Whether to fetch IFSC details (India).</summary>
        public bool? IfscDetails { get; set; }
        /// <summary>If true, BankPro continues even when tax validation fails.</summary>
        public bool? ContinueBankValidationOnTaxFailure { get; set; }
        /// <summary>Optional callback URL for asynchronous webhook delivery.</summary>
        public string? CallbackUrl { get; set; }
    }

    /// <summary>Response for bank validation endpoints.</summary>
    public sealed class BankResponse
    {
        /// <summary>Standardized bank account number.</summary>
        public string? BankAccountNumber { get; set; }
        /// <summary>ISO 4217 currency code.</summary>
        public string? BankCurrencyCode { get; set; }
        /// <summary>Account type.</summary>
        public string? AccountType { get; set; }
        /// <summary>Resolved account-holder name.</summary>
        public string? AccountHolder { get; set; }
        /// <summary>IBAN.</summary>
        public string? IBAN { get; set; }
        /// <summary>SWIFT / BIC code.</summary>
        public string? SwiftCode { get; set; }
        /// <summary>CLABE (Mexico) account number.</summary>
        public string? CLABENumber { get; set; }
        /// <summary>Tax ID associated with the account.</summary>
        public string? TaxIdNumber { get; set; }
        /// <summary>Tax ID type.</summary>
        public string? TaxType { get; set; }
        /// <summary>Confidence threshold used for matching.</summary>
        public double? Threshold { get; set; }
        /// <summary>Match code (provider-specific numeric).</summary>
        public double? MatchCode { get; set; }
        /// <summary>Composite confidence score.</summary>
        public double? Score { get; set; }
        /// <summary>Result code (provider-specific numeric).</summary>
        public double? ResultCode { get; set; }
        /// <summary>Bank branch code.</summary>
        public string? BankBranchCode { get; set; }
        /// <summary>Bank name.</summary>
        public string? BankName { get; set; }
        /// <summary>Branch name.</summary>
        public string? BranchName { get; set; }
        /// <summary>Internal bank key.</summary>
        public string? BankKey { get; set; }
        /// <summary>Local-language bank name.</summary>
        public string? LocalBankName { get; set; }
        /// <summary>Bank address (standardized).</summary>
        public AddressResponse? BankAddress { get; set; }
        /// <summary>Bank routing / sort code.</summary>
        public string? BankCode { get; set; }
        /// <summary>Type of bank number.</summary>
        public string? BankNumberType { get; set; }
        /// <summary>Resolved country.</summary>
        public Country? Country { get; set; }
        /// <summary>Validation status string.</summary>
        public string? ValidationStatus { get; set; }
        /// <summary>
        /// Detailed validation breakdown. Server emits this as <c>BankValidationDetail</c>
        /// (singular wire name) of type <c>List&lt;BankValidationDetail&gt;</c> — the SDK preserves
        /// both the canonical name and the list cardinality so deserialization matches the
        /// server contract exactly.
        /// </summary>
        public IReadOnlyList<BankValidationDetail>? BankValidationDetail { get; set; }
        /// <summary>BankPro analytics block.</summary>
        public BankProDetails? BankProValidations { get; set; }
        /// <summary>Account holder info as supplied in the request.</summary>
        public BankAccountHolderInfo? RequestedInfo { get; set; }
        /// <summary>Account holder info returned by the bank.</summary>
        public BankAccountHolderInfo? ResponseInfo { get; set; }
        /// <summary>Vendor name (if vendor-validated).</summary>
        public string? VendorName { get; set; }
        /// <summary>Vendor country.</summary>
        public string? VendorCountry { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
    }

    /// <summary>Bank validation account / customer scoring detail.</summary>
    public sealed class BankValidationDetail
    {
        /// <summary>Source provider.</summary>
        public string? ValidationSource { get; set; }
        /// <summary>Numeric account score.</summary>
        public int AccountScore { get; set; }
        /// <summary>Numeric customer score.</summary>
        public int CustomerScore { get; set; }
        /// <summary>Account response message.</summary>
        public string? AccountResponse { get; set; }
        /// <summary>Account response code.</summary>
        public string? AccountResponseCode { get; set; }
        /// <summary>When the account was first added.</summary>
        public string? AccountAddedDate { get; set; }
        /// <summary>When the account was last updated.</summary>
        public string? AccountLastUpdatedDate { get; set; }
        /// <summary>When the account was closed (if applicable).</summary>
        public string? AccountClosedDate { get; set; }
        /// <summary>Customer response code.</summary>
        public string? CustomerResponseCode { get; set; }
        /// <summary>Customer response message.</summary>
        public string? CustomerResponse { get; set; }
        /// <summary>Whether name match was overridden.</summary>
        public bool IsNameMatchOverridden { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
    }

    /// <summary>
    /// BankPro premium analytics — ownership verification and fraud detection.
    /// <para>
    /// <b>Wire types matter:</b> the server's <c>BankProDetails</c> emits these match indicators as
    /// JSON numbers (NOT strings). The match/validation indicators marked here as <c>double?</c>
    /// or <c>int?</c> reflect the canonical wire types — declaring them as <c>string?</c> or
    /// <c>bool?</c> triggers a <c>JsonException</c> on every BankPro response. See
    /// <c>smartvm.BusinessEntities/Internal/Bases/Bank/BankAccount/Analytics/BankProDetails.cs</c>
    /// for the source of truth.
    /// </para>
    /// </summary>
    public sealed class BankProDetails
    {
        /// <summary>Vendor match indicator (server type: <c>double?</c>).</summary>
        public double? VendorMatch { get; set; }
        /// <summary>Account holder match indicator (server type: <c>double?</c>).</summary>
        public double? AccountHolderMatch { get; set; }
        /// <summary>Bank name match (server type: <c>double?</c>).</summary>
        public double? BankNameMatch { get; set; }
        /// <summary>Bank account match (server type: <c>double?</c>).</summary>
        public double? BankAccountMatch { get; set; }
        /// <summary>Bank currency match (server type: <c>double?</c>).</summary>
        public double? BankCurrencyMatch { get; set; }
        /// <summary>Bank country match (server type: <c>double?</c>).</summary>
        public double? BankCountryMatch { get; set; }
        /// <summary>Vendor country match (server type: <c>double?</c>).</summary>
        public double? VendorCountryMatch { get; set; }
        /// <summary>Account type match (server type: <c>int?</c>).</summary>
        public int? AccountTypeMatch { get; set; }
        /// <summary>Tax ID match (server type: <c>int?</c>).</summary>
        public int? TaxIDMatch { get; set; }
        /// <summary>Tax ID type match (server type: <c>int?</c>).</summary>
        public int? TaxIDTypeMatch { get; set; }
        /// <summary>Composite overall match score.</summary>
        public double? OverallMatchScore { get; set; }
        /// <summary>Validation history score.</summary>
        public double? ValidationHistoryScore { get; set; }
        /// <summary>Vendor-name match score.</summary>
        public double? VendorNameMatchScore { get; set; }
        /// <summary>Account-holder match score.</summary>
        public double? AccountHolderMatchScore { get; set; }
        /// <summary>Bank-name match score.</summary>
        public double? BankNameMatchScore { get; set; }
        /// <summary>Whether the previous validation matched (server type: <c>int?</c>).</summary>
        public int? PreviousValidationMatch { get; set; }
        /// <summary>Apex history match indicator (server type: <c>int?</c>).</summary>
        public int? ApexHistoryMatch { get; set; }
        /// <summary>Days since last validation (server type: <c>double?</c>).</summary>
        public double? DaysSinceLastValidation { get; set; }
        /// <summary>"Recently validated" indicator (server type: <c>int?</c>).</summary>
        public int? RecentlyValidated { get; set; }
        /// <summary>"Recently seen" indicator (server type: <c>int?</c>).</summary>
        public int? RecentlySeen { get; set; }
        /// <summary>Total validation attempts.</summary>
        public int? ValidationAttempts { get; set; }
        /// <summary>Pass count (server type: <c>double?</c>).</summary>
        public double? ValidationPASSCount { get; set; }
        /// <summary>Fail count.</summary>
        public int? ValidationFAILCount { get; set; }
        /// <summary>Whether red flags were raised (server type: <c>int?</c>; non-zero = true).</summary>
        public int? IsRedFlagsToConsider { get; set; }
        /// <summary>Per-flag descriptions.</summary>
        public IReadOnlyList<string>? RedFlagReasons { get; set; }
        /// <summary>Same vendor account indicator (server type: <c>double?</c>).</summary>
        public double? FoundBankAccountWithSameVendor { get; set; }
        /// <summary>Same Tax ID account indicator (server type: <c>double?</c>).</summary>
        public double? FoundBankAccountWithSameTaxID { get; set; }
        /// <summary>Different vendor for same account indicator (server type: <c>double?</c>).</summary>
        public double? FoundBankAccountDifferentVendor { get; set; }
        /// <summary>Same vendor / multiple accounts (server type: <c>int?</c>).</summary>
        public int? FoundSameVendorDifferentAccounts { get; set; }
        /// <summary>Same Tax ID / multiple accounts (server type: <c>int?</c>).</summary>
        public int? FoundSameTaxIDDifferentAccounts { get; set; }
        /// <summary>Result description.</summary>
        public string? ResultDescription { get; set; }
        /// <summary>Match-code description.</summary>
        public string? MatchCodeDescription { get; set; }
        /// <summary>Result-code description.</summary>
        public string? ResultCodeDescription { get; set; }
        /// <summary>Validation observations.</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
        /// <summary>Provider-side error string.</summary>
        public string? Errors { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/bankaccount/pro/validate</c> — premium bank analytics
    /// with ownership verification + confidence scoring. Mirrors the canonical
    /// <c>BankAccountNumberProResponse</c> DTO (distinct from <see cref="BankResponse"/>).
    /// Inherits the wire shape of <c>CanadaProBankAccountResponse → RoutingResponse → BaseBankResponse</c>
    /// — the SDK flattens those bases here so callers see a single response type.
    /// </summary>
    public sealed class BankProResponse
    {
        /// <summary>Standardized bank account number.</summary>
        public string? BankAccountNumber { get; set; }
        /// <summary>ISO 4217 currency code.</summary>
        public string? BankCurrencyCode { get; set; }
        /// <summary>Account type.</summary>
        public string? AccountType { get; set; }
        /// <summary>Resolved account-holder name.</summary>
        public string? AccountHolder { get; set; }
        /// <summary>IBAN.</summary>
        public string? IBAN { get; set; }
        /// <summary>CLABE (Mexico) account number.</summary>
        public string? CLABENumber { get; set; }
        /// <summary>Bank Giro number (inherited from <c>BankAccountNumberProResponse</c>).</summary>
        public string? BankGiro { get; set; }
        /// <summary>Tax ID associated with the account.</summary>
        public string? TaxIdNumber { get; set; }
        /// <summary>Tax ID type.</summary>
        public string? TaxType { get; set; }
        /// <summary>Confidence threshold used for matching.</summary>
        public double? Threshold { get; set; }
        /// <summary>Match code (provider-specific numeric).</summary>
        public double? MatchCode { get; set; }
        /// <summary>Composite confidence score.</summary>
        public double? Score { get; set; }
        /// <summary>Result code (provider-specific numeric).</summary>
        public double? ResultCode { get; set; }
        /// <summary>CLABE (alt-cased property — server emits both <c>CLABENumber</c> and <c>Clabe</c>).</summary>
        public string? Clabe { get; set; }
        /// <summary>SWIFT/BIC code (inherited from <c>RoutingResponse</c>).</summary>
        public string? SwiftCode { get; set; }
        /// <summary>Internal id.</summary>
        public string? Id { get; set; }
        /// <summary>Vendor name (if vendor-validated).</summary>
        public string? VendorName { get; set; }
        /// <summary>Vendor country.</summary>
        public string? VendorCountry { get; set; }
        /// <summary>Bank routing / sort code (inherited from <c>BaseBankResponse</c>).</summary>
        public string? BankCode { get; set; }
        /// <summary>Type of bank number (inherited from <c>BaseBankResponse</c>).</summary>
        public string? BankNumberType { get; set; }
        /// <summary>Resolved country (inherited from <c>BaseBankResponse</c>).</summary>
        public Country? Country { get; set; }
        /// <summary>Bank name (inherited from <c>RoutingResponse</c>).</summary>
        public string? BankName { get; set; }
        /// <summary>Bank address (inherited from <c>RoutingResponse</c>).</summary>
        public AddressResponse? BankAddress { get; set; }
        /// <summary>Bank branch code (inherited from <c>RoutingResponse</c>).</summary>
        public string? BankBranchCode { get; set; }
        /// <summary>Branch name (inherited from <c>RoutingResponse</c>).</summary>
        public string? BranchName { get; set; }
        /// <summary>Internal bank key (inherited from <c>RoutingResponse</c>).</summary>
        public string? BankKey { get; set; }
        /// <summary>Local-language bank name (inherited from <c>RoutingResponse</c>).</summary>
        public string? LocalBankName { get; set; }
        /// <summary>Validation status string (inherited from <c>CanadaProBankAccountResponse</c>).</summary>
        public string? ValidationStatus { get; set; }
        /// <summary>
        /// Inverite iframe-flow metadata (inherited from <c>CanadaProBankAccountResponse</c>).
        /// Server type is <c>InveriteCreateServiceResponse</c>; the SDK exposes it as an opaque
        /// JSON dictionary because the underlying provider shape is not part of the SDK's stable surface.
        /// </summary>
        public IReadOnlyDictionary<string, System.Text.Json.JsonElement>? IframeDetails { get; set; }
        /// <summary>Detailed bank-account validation breakdown.</summary>
        public BankProAccountValidationDetail? BankAccountValidations { get; set; }
        /// <summary>BankPro analytics block.</summary>
        public BankProDetails? BankProValidations { get; set; }
        /// <summary>Account holder info as supplied in the request.</summary>
        public BankAccountHolderInfo? RequestedInfo { get; set; }
        /// <summary>Account holder info returned by the bank.</summary>
        public BankAccountHolderInfo? ResponseInfo { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>
    /// BankPro-specific validation detail. Mirrors the canonical
    /// <c>BankAccountValidationDetail</c> DTO which extends <c>BankValidationDetail</c> with the
    /// provider's underlying <c>ValidationResults</c> array. Used as the value of
    /// <see cref="BankProResponse.BankAccountValidations"/>.
    /// </summary>
    public sealed class BankProAccountValidationDetail
    {
        /// <summary>Source provider.</summary>
        public string? ValidationSource { get; set; }
        /// <summary>Numeric account score.</summary>
        public int AccountScore { get; set; }
        /// <summary>Numeric customer score.</summary>
        public int CustomerScore { get; set; }
        /// <summary>Account response message.</summary>
        public string? AccountResponse { get; set; }
        /// <summary>Account response code.</summary>
        public string? AccountResponseCode { get; set; }
        /// <summary>When the account was first added.</summary>
        public string? AccountAddedDate { get; set; }
        /// <summary>When the account was last updated.</summary>
        public string? AccountLastUpdatedDate { get; set; }
        /// <summary>When the account was closed (if applicable).</summary>
        public string? AccountClosedDate { get; set; }
        /// <summary>Customer response code.</summary>
        public string? CustomerResponseCode { get; set; }
        /// <summary>Customer response message.</summary>
        public string? CustomerResponse { get; set; }
        /// <summary>Whether name match was overridden.</summary>
        public bool IsNameMatchOverridden { get; set; }
        /// <summary>Validation observations (provider).</summary>
        public IReadOnlyList<ValidationResult>? ValidationResults { get; set; }
    }

    /// <summary>Account-holder details — used both for request echo and for resolved server output.</summary>
    public sealed class BankAccountHolderInfo
    {
        /// <summary>Composite display name.</summary>
        public string? BankAccountHolder { get; set; }
        /// <summary>Business entity type.</summary>
        public string? BusinessEntityType { get; set; }
        /// <summary>First name.</summary>
        public string? FirstName { get; set; }
        /// <summary>Last name.</summary>
        public string? LastName { get; set; }
        /// <summary>Business name.</summary>
        public string? BusinessName { get; set; }
        /// <summary>Address line 1.</summary>
        public string? AddressLine1 { get; set; }
        /// <summary>Address line 2.</summary>
        public string? AddressLine2 { get; set; }
        /// <summary>City.</summary>
        public string? City { get; set; }
        /// <summary>State.</summary>
        public string? State { get; set; }
        /// <summary>Postal code.</summary>
        public string? PostalCode { get; set; }
        /// <summary>Tax ID number.</summary>
        public string? TaxIdNumber { get; set; }
    }
}
