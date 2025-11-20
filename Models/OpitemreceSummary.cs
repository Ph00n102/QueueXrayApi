using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class OpitemreceSummary
{
    public string? Vn { get; set; }

    public DateOnly? Rxdate { get; set; }

    public string? Icode { get; set; }

    public string? Income { get; set; }

    public int? Qty { get; set; }

    public double? SumPrice { get; set; }

    public string? Department { get; set; }

    public string HosGuid { get; set; } = null!;

    public int? OpitemreceId { get; set; }

    public string? OpitemreceDid { get; set; }

    public string? HosGuidExt { get; set; }
}
