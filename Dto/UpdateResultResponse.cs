namespace QueueXrayApi.Dto;
public class UpdateResultResponse
{
    public int Id { get; set; }
    public bool Success { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
}