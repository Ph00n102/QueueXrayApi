using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class Ovstdiag
{
    public int OvstDiagId { get; set; }

    public string? Vn { get; set; }

    public string? Icd10 { get; set; }

    public string? Hn { get; set; }

    public DateOnly? Vstdate { get; set; }

    public TimeOnly? Vsttime { get; set; }

    public string? Diagtype { get; set; }

    public string? Icd103 { get; set; }

    public string? Hcode { get; set; }

    public string? Doctor { get; set; }

    public sbyte? Episode { get; set; }

    public string? ExtCode { get; set; }

    public string? HosGuid { get; set; }

    public string? DepFlag { get; set; }

    public int? OvstOperType { get; set; }

    public string? Staff { get; set; }

    public string? DxGuid { get; set; }

    public string? LockDx { get; set; }

    public string? DxCodeNote { get; set; }

    public int? OvstdiagSevereTypeId { get; set; }

    public int? DiagNo { get; set; }

    public DateTime? UpdateDatetime { get; set; }

    public string? Confirm { get; set; }

    public string? ConfirmStaff { get; set; }

    public string? OpiGuid { get; set; }

    public string? SctId { get; set; }
}
