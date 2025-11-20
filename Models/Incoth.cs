using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class Incoth
{
    public string Vn { get; set; } = null!;

    public DateOnly? Billdate { get; set; }

    public TimeOnly? Billtime { get; set; }

    public string? Hn { get; set; }

    public DateOnly? Incdate { get; set; }

    public TimeOnly? Inctime { get; set; }

    public string Income { get; set; } = null!;

    public string Paidst { get; set; } = null!;

    public string? Rcpno { get; set; }

    public double? Rcptamt { get; set; }

    public string? User { get; set; }

    public string? Computer { get; set; }

    public string? FinanceNumber { get; set; }

    public int? Porder { get; set; }

    public double? Discount { get; set; }

    public string? Verify { get; set; }

    public string? Pttype { get; set; }

    public string? HosGuid { get; set; }

    public string? HosGuidExt { get; set; }
}
