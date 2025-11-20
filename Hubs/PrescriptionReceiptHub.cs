using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace QueueXrayApi.Hubs
{
    public class PrescriptionReceiptHub : Hub
    {
        private static readonly ConcurrentDictionary<string, SpotQueueInfo1> SpotQueues = new();

        public override Task OnConnectedAsync()
        {
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            return base.OnDisconnectedAsync(exception);
        }
        //✅ เพิ่ม method ใหม่สำหรับแจ้งเตือนคิวใหม่
        public async Task NotifyNewQueueAdded(object queueData)
        {
            await Clients.All.SendAsync("NewQueueAdded", queueData);
        }

        public async Task NotifyQueueStatusHxUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusHxUpdated", queueData);
        }
         public async Task NotifyQueueStatusUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusUpdated", queueData);
        }


        // ✅ เพิ่ม method สำหรับอัปเดตสถานะ
        public async Task NotifyQueueStatusGmUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusGmUpdated", queueData);
        }

        public async Task SendQueueUpdate(string spotPlace, int queueNumber, string patientName, string department)
        {
            // Update the spot queue information
            var queueInfo1 = new SpotQueueInfo1
            {
                SpotPlace = spotPlace,
                QueueNumber = queueNumber,
                PatientName = patientName,
                Department = department,
                LastUpdated = DateTime.Now
            };

            SpotQueues.AddOrUpdate(spotPlace, queueInfo1, (key, oldValue) => queueInfo1);

            // Broadcast to all clients
            await Clients.All.SendAsync("ReceiveQueueUpdate", spotPlace, queueNumber, patientName, department);
        }

        // ✅ Method รับข้อมูลจาก client
        public async Task SendQueueUpdate2(string spotPlace, int queueNumber, string patientName, string department)
        {
            Console.WriteLine($"Received SendQueueUpdate2 - Spot: {spotPlace}, Queue: {queueNumber}, Patient: {patientName}, Dept: {department}");

            var queueInfo1 = new SpotQueueInfo1
            {
                SpotPlace = spotPlace,
                QueueNumber = queueNumber,
                PatientName = patientName,
                Department = department,
                LastUpdated = DateTime.Now
            };

            SpotQueues[spotPlace] = queueInfo1;

            // ส่งไปยัง client ทุกคน
            await Clients.All.SendAsync("ReceiveQueueUpdate2", spotPlace, queueNumber, patientName, department);

            Console.WriteLine($"Broadcasted queue update to all clients");
        }
        public async Task RequestAllQueueData()
        {
            // Send all current queue data to the requesting client
            foreach (var spotQueue in SpotQueues.Values)
            {
                await Clients.Caller.SendAsync("ReceiveQueueUpdate",
                    spotQueue.SpotPlace,
                    spotQueue.QueueNumber,
                    spotQueue.PatientName,
                    spotQueue.Department);
            }
        }

        // ✅ เมื่อ client ขอข้อมูลทั้งหมด
        public async Task RequestAllQueueData2()
        {
            Console.WriteLine($"Client requested all queue data");

            foreach (var spotQueue in SpotQueues.Values)
            {
                await Clients.Caller.SendAsync("ReceiveQueueUpdate2",
                    spotQueue.SpotPlace,
                    spotQueue.QueueNumber,
                    spotQueue.PatientName,
                    spotQueue.Department);
            }
        }

        public async Task JoinDisplayGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            Console.WriteLine($"Client joined group: {groupName}");
        }

        public async Task LeaveDisplayGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            Console.WriteLine($"Client left group: {groupName}");
        }
        public async Task NotifyQueueStatusHxUpdate(object updateData)
        {
            await Clients.All.SendAsync("ReceiveQueueStatusHxUpdate", updateData);
        }

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
        public async Task JoinAllQueuesGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "AllQueuesGroup");
        }

        public async Task LeaveAllQueuesGroup()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "AllQueuesGroup");
        }

        public async Task JoinSpotGroup(string spotPlace)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"spot_{spotPlace}");
        }

        public async Task LeaveSpotGroup(string spotPlace)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"spot_{spotPlace}");
        }
    }

    public class SpotQueueInfo1
    {
        public string SpotPlace { get; set; }
        public int QueueNumber { get; set; }
        public string PatientName { get; set; }
        public string Department { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}