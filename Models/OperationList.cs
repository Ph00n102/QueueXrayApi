using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class OperationList
{
    public int OperationId { get; set; }

    public DateOnly? RequestDate { get; set; }

    public TimeOnly? RequestTime { get; set; }

    public string? RequestDoctor { get; set; }

    public DateOnly? OperationDate { get; set; }

    public TimeOnly? OperationTime { get; set; }

    public string? Note { get; set; }

    public string? Finish { get; set; }

    public int? DepartmentId { get; set; }

    public int? RoomId { get; set; }

    public string? Hn { get; set; }

    public string? Vn { get; set; }

    public string? An { get; set; }

    public string? PatientDepartment { get; set; }

    public string? ProvisionDiagnosis { get; set; }

    public string? ProvisionDiagnosisText { get; set; }

    public string? OperationName { get; set; }

    public string? OperationPosition { get; set; }

    public string? OperationSide { get; set; }

    public string? RequireAnes { get; set; }

    public string? RequireIcu { get; set; }

    public int? StatusId { get; set; }

    public int? EmergencyId { get; set; }

    public string? Staff { get; set; }

    public DateOnly? EnterDate { get; set; }

    public TimeOnly? EnterTime { get; set; }

    public DateOnly? LeaveDate { get; set; }

    public TimeOnly? LeaveTime { get; set; }

    public string? Spclty { get; set; }

    public string? AgeText { get; set; }

    public string? DiseaseText { get; set; }

    public DateTime? NpoDateTime { get; set; }

    public string? SendSpclty { get; set; }

    public int? OperationTypeId { get; set; }

    public int? OperationTimeTypeId { get; set; }

    public DateOnly? RequestOperationDate { get; set; }

    public TimeOnly? RequestOperationTime { get; set; }

    public string? ConfirmReceive { get; set; }

    public string? ConfirmComplete { get; set; }

    public string? AnesComplete { get; set; }

    public string? SendDepcode { get; set; }

    public string? ChronicDisease { get; set; }

    public string? OperationNote { get; set; }

    public int? OperationAnesPhysicalStatusId { get; set; }

    public int? OperationConsciousnessId { get; set; }

    public int? OperationRespirationId { get; set; }

    public int? ComaScoreE { get; set; }

    public int? ComaScoreM { get; set; }

    public string? ComaScoreV { get; set; }

    public double? OperationSumPrice { get; set; }

    public string? HosGuid { get; set; }

    public DateOnly? EngerDate { get; set; }

    public int? OperationListAnesTypeId { get; set; }

    public string? PatientType { get; set; }

    public string? OnCall { get; set; }

    public string? PostDiagnosis { get; set; }

    public string? PreDiagnosisTextList { get; set; }

    public string? PostDiagnosisTextList { get; set; }

    public string? PreAnesOperationNote { get; set; }

    public string? IntraAnesOperationNote { get; set; }

    public string? PostAnesOperationNote { get; set; }

    public DateOnly? OperationCheckDate { get; set; }

    public TimeOnly? OperationCheckTime { get; set; }

    public DateOnly? ArriveDate { get; set; }

    public TimeOnly? ArriveTime { get; set; }

    public DateOnly? DoctorIncisionDate { get; set; }

    public TimeOnly? DoctorIncisionTime { get; set; }

    public DateOnly? DoctorClosingDate { get; set; }

    public TimeOnly? DoctorClosingTime { get; set; }

    public int? OperationFacilityId { get; set; }

    public int? OperationSetId { get; set; }

    public int? SubSpcltyId { get; set; }

    public string? DxNote { get; set; }

    public int? SendOperationRoomId { get; set; }

    public string? ReOperation { get; set; }

    public string? AssetText { get; set; }

    public string? SpMedText { get; set; }

    public string? PrepareText { get; set; }

    public double? BloodLoss { get; set; }

    public string? NoteRtf { get; set; }

    public DateTime? UpdateDatetime { get; set; }

    public string? OperationDetailName { get; set; }
}
