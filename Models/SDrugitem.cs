using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class SDrugitem
{
    public string Icode { get; set; } = null!;

    public string? Name { get; set; }

    public string? Strength { get; set; }

    public string? Units { get; set; }

    public string? Dosageform { get; set; }

    public string? Drugnote { get; set; }

    public string? UseRight { get; set; }

    public string? MustPaid { get; set; }

    public string? Istatus { get; set; }

    public int? AccessLevel { get; set; }

    public string? Paidst { get; set; }

    public int? Displaycolor { get; set; }

    public string? PriceLock { get; set; }

    public string? IcodeGuid { get; set; }

    public string? Ename { get; set; }

    public double? Cost { get; set; }

    public string? Income { get; set; }

    public string? HosGuid { get; set; }

    public string? HosGuidExt { get; set; }

    public string? IsMedication { get; set; }

    public string? UsePaidst { get; set; }

    public string? IsMedsupply { get; set; }

    public string? SubIncome { get; set; }

    public string? Oldcode { get; set; }

    public int? DisplaycolorFocus { get; set; }
}
