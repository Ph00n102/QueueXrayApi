using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class LabStatus
{
    public string Vn { get; set; } = null!;

    public int? LabCount { get; set; }

    public int? ReportCount { get; set; }

    public string? HosGuid { get; set; }

    public int? LabOrderFlag { get; set; }

    public string? ReadStatus { get; set; }
}
