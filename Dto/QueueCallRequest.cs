namespace QueueXrayApi.Dto;
public class QueueCallRequest
{
    public int Id { get; set; }
    public string? Hn { get; set; }
    public string? QueueName { get; set; }
    public int? QueueHx { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? QueueNameDep { get; set; }
    public int? QueueDep { get; set; }
    public int? Status { get; set; }
    public required string SpotPlace { get; set; }
    public required string CallType { get; set; }
}