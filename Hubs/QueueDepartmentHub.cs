using Microsoft.AspNetCore.SignalR;

namespace QueueXrayApi.Hubs;
public class QueueDepartmentHub : Hub
{
    public async Task SendQueueDepartmentUpdate(int id, string name, string updatedAt)
    {
        await Clients.All.SendAsync("QueueDepartmentUpdated", new
        {
            Id = id,
            Name = name,
            UpdatedAt = updatedAt
        });
    }

    // เพิ่ม method สำหรับรับการแจ้งเตือนทั่วไป
    public async Task SendDepartmentNotification(string message)
    {
        await Clients.All.SendAsync("ReceiveDepartmentNotification", new
        {
            Message = message,
            Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });
    }
}