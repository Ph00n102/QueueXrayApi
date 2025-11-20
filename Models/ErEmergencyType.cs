using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class ErEmergencyType
{
    public sbyte ErEmergencyType1 { get; set; }

    public string? Name { get; set; }

    public string? HosGuid { get; set; }

    public string? HosGuidExt { get; set; }

    public string? ExportCode { get; set; }
}
