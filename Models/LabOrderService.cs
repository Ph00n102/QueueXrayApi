using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class LabOrderService
{
    public int LabOrderServiceId { get; set; }

    public int? LabOrderNumber { get; set; }

    public string? LabOrderType { get; set; }

    public int? LabCode { get; set; }

    public string? LabName { get; set; }

    public double? Price { get; set; }

    public string? OpiGuid { get; set; }

    public string? Icode { get; set; }

    public string? Vn { get; set; }

    public string? Department { get; set; }

    public string? LabOrderServiceGuid { get; set; }

    public string? HosGuid { get; set; }

    public int? RefOrderNumber { get; set; }

    public int? SpecimenCode { get; set; }

    public int? EstWaitMinute { get; set; }

    public int? UpdateFlag { get; set; }
}
