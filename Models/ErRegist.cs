using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class ErRegist
{
    public string Vn { get; set; } = null!;

    public DateOnly? Vstdate { get; set; }

    public int? ErPeriod { get; set; }

    public int? ErPtType { get; set; }

    public int? ErEmergencyType { get; set; }

    public int? ErDchType { get; set; }

    public string? ErDoctor { get; set; }

    public string? ErLegalAction { get; set; }

    public TimeOnly? ErTime1 { get; set; }

    public TimeOnly? ErTime2 { get; set; }

    public TimeOnly? ErTime3 { get; set; }

    public string? Dba { get; set; }

    public string? ErList { get; set; }

    public string? OperNote { get; set; }

    public DateTime? EnterErTime { get; set; }

    public DateTime? DoctorTxTime { get; set; }

    public DateTime? FinishTime { get; set; }

    public string? VnGuid { get; set; }

    public string? Observe { get; set; }

    public string? HosGuid { get; set; }

    public int? EmsCommandListId { get; set; }

    public string? ErScreen { get; set; }

    public int? ErEmergencyLevelId { get; set; }

    public DateTime? UpdateDatetime { get; set; }

    public string? UpdateStaff { get; set; }

    public string? ErDepcode { get; set; }

    public DateTime? LeaveDatetime { get; set; }

    public int? ErLeaveStatusId { get; set; }

    public int? ErIndicationTypeId { get; set; }
}
