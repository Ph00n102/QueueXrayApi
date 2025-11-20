using System;
using System.Collections.Generic;

namespace QueueXrayApi.Models;

public partial class Ptdepart
{
    public string? Vn { get; set; }

    public string? Depcode { get; set; }

    public string? Hn { get; set; }

    public TimeOnly? Intime { get; set; }

    public string? Outdepcode { get; set; }

    public TimeOnly? Outtime { get; set; }

    public string? Status { get; set; }

    public string? Staff { get; set; }

    public DateOnly? Outdate { get; set; }

    public string? HosGuid { get; set; }

    public string? HosGuidExt { get; set; }
}
