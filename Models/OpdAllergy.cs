using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class OpdAllergy
{
    public string Hn { get; set; } = null!;

    public DateOnly? ReportDate { get; set; }

    public string Agent { get; set; } = null!;

    public string? Symptom { get; set; }

    public string? Reporter { get; set; }

    public string? RelationLevel { get; set; }

    public string? Note { get; set; }

    public string? AllergyType { get; set; }

    public int? DisplayOrder { get; set; }

    public DateOnly? BeginDate { get; set; }

    public int? AllergyGroupId { get; set; }

    public int? SeriousnessId { get; set; }

    public int? AllergyResultId { get; set; }

    public int? AllergyRelationId { get; set; }

    public string? Ward { get; set; }

    public string? Department { get; set; }

    public string? Spclty { get; set; }

    public DateTime? EntryDatetime { get; set; }

    public DateTime? UpdateDatetime { get; set; }

    public string? Depcode { get; set; }

    public string? NoAlert { get; set; }

    public int? NaranjoResultId { get; set; }

    public string? ForceNoOrder { get; set; }

    public int? OpdAllergyAlertTypeId { get; set; }

    public string? HosGuid { get; set; }

    public int? AdrPreventableScore { get; set; }

    public string? Preventable { get; set; }

    public string? PatientCid { get; set; }

    public int? AdrConsultDialogId { get; set; }

    public int? OpdAllergyReportTypeId { get; set; }

    public string? HosGuidExt { get; set; }

    public string? AgentCode24 { get; set; }

    public string? OfficerConfirm { get; set; }

    public string? Icode { get; set; }

    public int? OpdAllergySymtomTypeId { get; set; }

    public int? OpdAllergyId { get; set; }

    public string? CrossGroupCheck { get; set; }

    public int? OpdAllergySourceId { get; set; }

    public int? OpdAllergyTypeId { get; set; }

    public string? DoctorCode { get; set; }

    public string? DosageText { get; set; }

    public string? UsageText { get; set; }

    public string? LabText { get; set; }

    public string? SctDisorderId { get; set; }

    public string? SctSubstanceId { get; set; }
}
