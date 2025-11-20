// DisplayHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace QueueXrayApi.Hubs
{
    public class DisplayHub : Hub
    {
        private static readonly ConcurrentDictionary<string, SpotQueueInfo> SpotQueues = new();

        public override Task OnConnectedAsync()
        {
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }
        //✅ เพิ่ม method ใหม่สำหรับแจ้งเตือนคิวใหม่
        public async Task NotifyNewQueueAdded(object queueData)
        {
            await Clients.All.SendAsync("NewQueueAdded", queueData);
        }

        // ✅ เพิ่ม method สำหรับอัปเดตสถานะ
        public async Task NotifyQueueStatusUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusUpdated", queueData);
        }

         public async Task JoinAllQueuesGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "AllQueuesGroup");
        }


        public async Task SendQueueUpdateToSpot(string spotPlace, int queueNumber, string patientName, string department)
        {
            var queueInfo = new SpotQueueInfo
            {
                SpotPlace = spotPlace,
                QueueNumber = queueNumber,
                PatientName = patientName,
                Department = department,
                LastUpdated = DateTime.Now
            };

            SpotQueues[spotPlace] = queueInfo;
            await Clients.All.SendAsync("ReceiveQueueUpdate1", spotPlace, queueNumber, patientName, department);
        }

        public async Task RequestAllQueueData1()
        {
            foreach (var spotQueue in SpotQueues.Values)
            {
                await Clients.Caller.SendAsync("ReceiveQueueUpdate1",
                    spotQueue.SpotPlace,
                    spotQueue.QueueNumber,
                    spotQueue.PatientName,
                    spotQueue.Department);
            }
        }

        public async Task JoinDisplayGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveDisplayGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
    }

    public class SpotQueueInfo
    {
        public string SpotPlace { get; set; }
        public int QueueNumber { get; set; }
        public string PatientName { get; set; }
        public string Department { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}