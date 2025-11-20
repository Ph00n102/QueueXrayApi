namespace QueueXrayApi.Data;
public class UpdateResult
{
    public int Id { get; set; }
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
}