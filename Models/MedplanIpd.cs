using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class MedplanIpd
{
    public int MedPlanNumber { get; set; }

    public string? An { get; set; }

    public string? Doctor { get; set; }

    public string? Icode { get; set; }

    public int? Qty { get; set; }

    public DateTime? Offdate { get; set; }

    public DateTime? Orderdate { get; set; }

    public string? Orderstatus { get; set; }

    public string? Drugusage { get; set; }

    public string? SpUse { get; set; }

    public sbyte? Frequency { get; set; }

    public DateTime? FirstDoseDateTime { get; set; }

    public string? IcodeType { get; set; }

    public int? MedIntervalTypeId { get; set; }

    public string? OffStaff { get; set; }

    public int? FirstQty { get; set; }

    public int? Qty2 { get; set; }

    public int? Frequency2 { get; set; }

    public string? UsageCode { get; set; }

    public double? Dose { get; set; }

    public string? UnitName { get; set; }

    public string? FrequencyCode { get; set; }

    public string? TimeCode { get; set; }

    public string? UsageUnitCode { get; set; }

    public string? UsageLock { get; set; }

    public string? UsageLine1 { get; set; }

    public string? UsageLine2 { get; set; }

    public string? UsageLine3 { get; set; }

    public string? UsageLine4 { get; set; }

    public string? UsageShortlist { get; set; }

    public string? DrugHintText { get; set; }

    public double? Price { get; set; }

    public string? UseRxPattern { get; set; }

    public DateOnly? RxPatternFirstDate { get; set; }

    public DateOnly? Firstdate { get; set; }

    public string? FirstdateCheck { get; set; }

    public string? HosGuid { get; set; }

    public DateTime? LastUpdate { get; set; }

    public DateTime? FirstUpdate { get; set; }

    public string? Note { get; set; }

    public string? WeekDayCheck { get; set; }

    public int? OpiAcpcId { get; set; }

    public string? Shortlist { get; set; }

    public string? Lang { get; set; }

    public string? WeekDayList { get; set; }

    public string? IsRefill { get; set; }

    public string? NeedRefill { get; set; }

    public string? AutoCalcFirstDose { get; set; }

    public TimeOnly? AutoFirstDoseTime { get; set; }

    public string? FirstDoseCover { get; set; }

    public TimeOnly? OffTime { get; set; }

    public string? Staff { get; set; }

    public DateTime? UpdateDatetime { get; set; }

    public string? IsMode3 { get; set; }

    public int? IpdDoctorOrderDetailId { get; set; }

    public string? IsStat { get; set; }

    public string? DoctorNote { get; set; }
}
