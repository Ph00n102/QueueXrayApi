using System;

namespace QueueXrayApi.Dto;

public class SpotQueueInfo1
{
    public string SpotPlace { get; set; }
    public int QueueNumber { get; set; }
    public string PatientName { get; set; }
    public string Department { get; set; }
    public DateTime LastUpdated { get; set; }
}
