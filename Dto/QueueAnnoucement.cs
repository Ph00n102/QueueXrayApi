using System;

namespace QueueXrayApi.Dto;

public class QueueAnnoucement
{
    public string SpotPlace { get; set; }
    public int QueueNumber { get; set; }
    public string PatientName { get; set; }
    public string Department { get; set; }
}
