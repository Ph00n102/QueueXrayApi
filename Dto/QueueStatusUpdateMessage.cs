// Dtos/SignalRMessages.cs
namespace QueueXrayApi.Dtos
{
    public class QueueStatusUpdateMessage
    {
        public int Id { get; set; }
        public int Status { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class QueueStatusHxUpdateMessage
    {
        public int Id { get; set; }
        public int StatusHx { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class NewQueueMessage
    {
        public string Hn { get; set; }
        public int QueueHx { get; set; }
        public int QueueDep { get; set; }
        public string QueueName { get; set; }
        public string QueueNameDep { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}