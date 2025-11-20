
namespace QueueXrayApi.Dto;
 public class BatchUpdateRequest
    {
        public List<QueueDepartmentUpdateItem> Updates { get; set; } = new List<QueueDepartmentUpdateItem>();
    }

    public class QueueDepartmentUpdateItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }