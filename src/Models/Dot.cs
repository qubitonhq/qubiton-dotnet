using System;
using System.Collections.Generic;

namespace Qubiton.Sdk.Models
{
    /// <summary>Request for <c>POST /api/dot/fmcsa/lookup</c>.</summary>
    public sealed class DotCarrierRequest
    {
        /// <summary>USDOT number. Required.</summary>
        public string? DotNumber { get; set; }
        /// <summary>Optional carrier name to verify against.</summary>
        public string? EntityName { get; set; }
    }

    /// <summary>
    /// Response for <c>POST /api/dot/fmcsa/lookup</c>. Mirrors the canonical
    /// <c>DOTMotorCarrierResponse</c> DTO.
    /// </summary>
    public sealed class DotCarrierResponse
    {
        /// <summary>Per-carrier entity records (one per matched carrier).</summary>
        public IReadOnlyList<DotMotorCarrierEntity>? DOTMotorCarrierEntity { get; set; }
        /// <summary>Aggregate validation description.</summary>
        public string? ValidationDescription { get; set; }
        /// <summary>Whether validation passed.</summary>
        public bool? ValidationPass { get; set; }

        /// <summary>Match confidence score (BaseLookupResponse).</summary>
        public double Score { get; set; }
        /// <summary>Provider source result code.</summary>
        public string? SourceResultCode { get; set; }
        /// <summary>QubitOn validation result code.</summary>
        public string? ValidationResultCode { get; set; }
        /// <summary>Validation timestamp (server returns non-nullable <c>DateTime</c> on <c>BaseLookupResponse</c>).</summary>
        public DateTime ValidationDate { get; set; }
        /// <summary>Provider source's unique id.</summary>
        public string? SourceUniqueId { get; set; }
        /// <summary>QubitOn's unique id.</summary>
        public string? QubitOnUniqueId { get; set; }
    }

    /// <summary>One DOT motor carrier entity. Mirrors <c>DOTMotorCarrierEntity</c>.</summary>
    public sealed class DotMotorCarrierEntity
    {
        /// <summary>USDOT number.</summary>
        public string? DOTNumber { get; set; }
        /// <summary>Legal carrier name.</summary>
        public string? LegalName { get; set; }
        /// <summary>DBA name.</summary>
        public string? DoingBusinessAsName { get; set; }
        /// <summary>Operation type code (A/B/C).</summary>
        public string? CarrierOperation { get; set; }
        /// <summary>FMCSA safety rating.</summary>
        public string? SafetyRating { get; set; }
        /// <summary>Physical address.</summary>
        public AddressResponse? DOTPhysicalAddress { get; set; }
        /// <summary>Mailing address.</summary>
        public AddressResponse? DOTMailAddress { get; set; }
        /// <summary>Email information (server returns full <c>EmailResponse</c>).</summary>
        public EmailResponse? DOTEmail { get; set; }
        /// <summary>Phone information (server returns full <c>PhoneResponse</c>).</summary>
        public PhoneResponse? DOTPhone { get; set; }
        /// <summary>Fax number.</summary>
        public string? Fax { get; set; }
        /// <summary>Census record.</summary>
        public DotMotorCarrierEntityCensus? DOTCensus { get; set; }
        /// <summary>Crash records.</summary>
        public IReadOnlyList<DotMotorCarrierEntityCrash>? DOTCrash { get; set; }
        /// <summary>Inspection records.</summary>
        public IReadOnlyList<DotMotorCarrierEntityInspection>? DOTInspection { get; set; }
        /// <summary>Violation records.</summary>
        public IReadOnlyList<DotMotorCarrierEntityViolation>? DOTViolation { get; set; }
        /// <summary>Safety Measurement System results.</summary>
        public IReadOnlyList<DotSafetyMeasurementSystemResult>? DOTSafetyMeasurementSystemResults { get; set; }
        /// <summary>License and insurance info.</summary>
        public IReadOnlyList<DotLicenseAndInsuranceInfo>? DOTLicenseAndInsuranceInfo { get; set; }
    }

    /// <summary>DOT census record.</summary>
    public sealed class DotMotorCarrierEntityCensus
    {
        /// <summary>HM (hazardous materials) flag.</summary>
        public string? HM_FLAG { get; set; }
        /// <summary>Passenger carrier flag.</summary>
        public string? PassengerCarrierFlag { get; set; }
        /// <summary>Latest MCS-150 filing date.</summary>
        public DateTime? MCS150_Date { get; set; }
        /// <summary>Reported VMT.</summary>
        public string? MCS150_Mileage { get; set; }
        /// <summary>Year for which VMT was reported.</summary>
        public string? MCS150_MileageYear { get; set; }
        /// <summary>Date the carrier was added to MCMIS.</summary>
        public DateTime? ADD_Date { get; set; }
        /// <summary>FMCSA OIC state.</summary>
        public string? OIC_State { get; set; }
        /// <summary>Number of power units.</summary>
        public string? NumberOfPowerUnits { get; set; }
        /// <summary>Number of drivers.</summary>
        public string? DriverTotal { get; set; }
    }

    /// <summary>One DOT crash record.</summary>
    public sealed class DotMotorCarrierEntityCrash
    {
        /// <summary>Total injuries.</summary>
        public int Injuries { get; set; }
        /// <summary>Total fatalities.</summary>
        public int Fatalities { get; set; }
        /// <summary>Severity weight assigned to the incident.</summary>
        public string? SeverityWeight { get; set; }
    }

    /// <summary>One DOT inspection record (subset of full server fields exposed).</summary>
    public sealed class DotMotorCarrierEntityInspection
    {
        /// <summary>Unique inspection id.</summary>
        public string? UniqueID { get; set; }
        /// <summary>Inspection report number.</summary>
        public string? ReportNumber { get; set; }
        /// <summary>State that issued the report.</summary>
        public string? ReportState { get; set; }
        /// <summary>Date of the inspection.</summary>
        public DateTime? InspectionDate { get; set; }
        /// <summary>Inspection level (1=Full, 2=Walk-around, 3=Driver-Only, ...).</summary>
        public string? InspectionLevelID { get; set; }
        /// <summary>State where the inspection occurred.</summary>
        public string? CountyCodeState { get; set; }
        /// <summary>Total Out-of-Service violations.</summary>
        public string? TotalOutOfService { get; set; }
        /// <summary>VIN of the main unit.</summary>
        public string? VIN { get; set; }
        /// <summary>Total BASIC violations.</summary>
        public string? BasicViolation { get; set; }
    }

    /// <summary>One DOT violation record.</summary>
    public sealed class DotMotorCarrierEntityViolation
    {
        /// <summary>BASIC name.</summary>
        public string? BasicDesc { get; set; }
        /// <summary>Violation group description.</summary>
        public string? GroupDesc { get; set; }
        /// <summary>Violation count.</summary>
        public int ViolationCount { get; set; }
    }

    /// <summary>Safety Measurement System result.</summary>
    public sealed class DotSafetyMeasurementSystemResult
    {
        /// <summary>Total inspections in the measurement period (24 months).</summary>
        public string? InspectionTotal { get; set; }
        /// <summary>Total driver inspections.</summary>
        public string? DriverInspectionTotal { get; set; }
        /// <summary>Total vehicle inspections.</summary>
        public string? VehicleInspectionTotal { get; set; }
        /// <summary>Whether the SMS bucket applies to all motor carriers.</summary>
        public bool? IsALLMotorsCarriers { get; set; }
        /// <summary>Whether the SMS bucket applies to passenger-only carriers.</summary>
        public bool? IsPassengerMotorCarriersOnly { get; set; }
    }

    /// <summary>License / insurance info.</summary>
    public sealed class DotLicenseAndInsuranceInfo
    {
        /// <summary>Type — Property, Passenger, Household Goods, Broker.</summary>
        public string? Type { get; set; }
        /// <summary>Whether the carrier has active for-hire authority.</summary>
        public string? ActiveForHireAuthority { get; set; }
        /// <summary>MC or MX numbers.</summary>
        public string? MC_Or_MX_Numbers { get; set; }
    }
}
