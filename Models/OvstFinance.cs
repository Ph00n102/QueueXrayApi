using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class OvstFinance
{
    public string Vn { get; set; } = null!;

    public int? FinanceStatus { get; set; }

    public string? DepartmentType { get; set; }

    public string? CheckPttype { get; set; }

    public string? HosGuid { get; set; }

    public double? EdAmount { get; set; }

    public double? NedAmount { get; set; }

    public double? OtherAmount { get; set; }

    public double? Paidst01Amount { get; set; }

    public double? Paidst02Amount { get; set; }

    public double? Paidst03Amount { get; set; }

    public double? Paidst0103WaitAmount { get; set; }

    public double? Paidst04Amount { get; set; }
}
