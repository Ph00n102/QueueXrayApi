using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class ErPtType
{
    public sbyte ErPtType1 { get; set; }

    public string? Name { get; set; }

    public string? HosGuid { get; set; }

    public string? HosGuidExt { get; set; }

    public string? AccidentCode { get; set; }

    public string? Ucae { get; set; }
}
