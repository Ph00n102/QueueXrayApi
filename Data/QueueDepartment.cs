using System;

namespace QueueXrayApi.Data;

public class QueueDepartment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; } // เพิ่ม property นี้
    public DateTime CreatedAt { get; set; } = DateTime.Now; // optional: เพิ่ม createdAt ด้วย
}
