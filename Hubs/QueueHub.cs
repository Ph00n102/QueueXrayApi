using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using QueueXrayApi.Dto;

namespace QueueXrayApi.Hubs
{
    public class QueueHub : Hub
    {
        private const string AllQueuesGroup = "AllQueues";
        // Store current queue information for each spot
        private static readonly ConcurrentDictionary<string, SpotQueueInfo> SpotQueues =
        new ConcurrentDictionary<string, SpotQueueInfo>();

        // ---- Connection lifecycle (optional but useful for diagnostics) ----
        public override Task OnConnectedAsync()
        {
            // Optionally auto-join everyone to the group:
            // return Groups.AddToGroupAsync(Context.ConnectionId, AllQueuesGroup);
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            // Optionally do cleanup/logging here
            return base.OnDisconnectedAsync(exception);
        }

        // ---- ✅ The missing methods your client is invoking ----
        // public Task JoinAllQueuesGroup()
        //     => Groups.AddToGroupAsync(Context.ConnectionId, AllQueuesGroup);

        // public Task LeaveAllQueuesGroup()
        //     => Groups.RemoveFromGroupAsync(Context.ConnectionId, AllQueuesGroup);
        // methods ที่มีอยู่แล้ว...

        // ✅ เพิ่ม method ใหม่สำหรับแจ้งเตือนคิวใหม่
        public async Task NotifyNewQueueAdded(object queueData)
        {
            await Clients.All.SendAsync("NewQueueAdded", queueData);
        }

        // ✅ เพิ่ม method สำหรับอัปเดตสถานะ
        public async Task NotifyQueueStatusUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusUpdated", queueData);
        }

        // ✅ เพิ่ม method สำหรับอัปเดตสถานะประวัติ
        public async Task NotifyQueueStatusHxUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusHxUpdated", queueData);
        }
        public async Task NotifyQueueStatusGmUpdated(object queueData)
        {
            await Clients.All.SendAsync("QueueStatusGmUpdated", queueData);
        }
        public async Task NotifyQueueShowQueue(object queueData)
        {
            await Clients.All.SendAsync("QueueShowQueue", queueData);
        }

        // // 🔔 ✅ กดปุ่มเรียกคิว (Call Queue)
        // public async Task CallQueue(string hn, string queueName, string department)
        // {
        //     await Clients.All.SendAsync("QueueCalled", new
        //     {
        //         Hn = hn,
        //         QueueName = queueName,
        //         Department = department,
        //         CalledAt = DateTime.Now
        //     });
        // }

        // // 🔔 ✅ กดปุ่มข้ามคิว (Skip Queue)
        // public async Task SkipQueue(string hn, string reason)
        // {
        //     await Clients.All.SendAsync("QueueSkipped", new
        //     {
        //         Hn = hn,
        //         Reason = reason,
        //         SkippedAt = DateTime.Now
        //     });
        // }

        // // 🔔 ✅ กดปุ่มเสร็จสิ้นคิว (Finish Queue)
        // public async Task FinishQueue(string hn)
        // {
        //     await Clients.All.SendAsync("QueueFinished", new
        //     {
        //         Hn = hn,
        //         FinishedAt = DateTime.Now
        //     });
        // }

        // public async Task SendQueueUpdate(string spotPlace, int queueNumber, string patientName, string department)
        // {
        //     // Update the spot queue information
        //     var queueInfo = new SpotQueueInfo
        //     {
        //         SpotPlace = spotPlace,
        //         QueueNumber = queueNumber,
        //         PatientName = patientName,
        //         Department = department,
        //         LastUpdated = DateTime.Now
        //     };

        //     SpotQueues.AddOrUpdate(spotPlace, queueInfo, (key, oldValue) => queueInfo);

        //     // Broadcast to all clients
        //     await Clients.All.SendAsync("ReceiveQueueUpdate", spotPlace, queueNumber, patientName, department);
        // }

        public async Task SendQueueUpdate(string spotPlace, int queueNumber, string patientName, string department)
        {
            Console.WriteLine("=== [Hub] SendQueueUpdate CALLED ===");
            Console.WriteLine($"SpotPlace: {spotPlace}");
            Console.WriteLine($"QueueNumber: {queueNumber}");
            Console.WriteLine($"PatientName: {patientName}");
            Console.WriteLine($"Department: {department}");
            Console.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            // Update the spot queue information
            var queueInfo = new SpotQueueInfo
            {
                SpotPlace = spotPlace,
                QueueNumber = queueNumber,
                PatientName = patientName,
                Department = department,
                LastUpdated = DateTime.Now
            };

            SpotQueues.AddOrUpdate(spotPlace, queueInfo, (key, oldValue) => queueInfo);

            Console.WriteLine("[Hub] SpotQueues updated successfully");

            // Broadcast to all clients
            await Clients.All.SendAsync("ReceiveQueueUpdate", spotPlace, queueNumber, patientName, department);

            Console.WriteLine("[Hub] Broadcasted ReceiveQueueUpdate to all clients");
            Console.WriteLine("========================================");
        }

        //  public async Task SendQueueUpdateToSpot(string spotPlace, int queueNumber, string patientName, string department)
        // {
        //     var queueInfo = new SpotQueueInfo
        //     {
        //         SpotPlace = spotPlace,
        //         QueueNumber = queueNumber,
        //         PatientName = patientName,
        //         Department = department,
        //         LastUpdated = DateTime.Now
        //     };

        //     SpotQueues[spotPlace] = queueInfo;
        //     await Clients.All.SendAsync("ReceiveQueueUpdate1", spotPlace, queueNumber, patientName, department);
        // }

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
        // public async Task RequestAllQueueData1()
        // {
        //     // Send all current queue data to the requesting client
        //     foreach (var spotQueue in SpotQueues.Values)
        //     {
        //         await Clients.Caller.SendAsync("ReceiveQueueUpdate1",
        //             spotQueue.SpotPlace,
        //             spotQueue.QueueNumber,
        //             spotQueue.PatientName,
        //             spotQueue.Department);
        //     }
        // }

        // ✅ Method รับข้อมูลจาก client
        public async Task SendQueueUpdate2(string spotPlace, int queueNumber, string patientName, string department)
        {
            Console.WriteLine($"Received SendQueueUpdate2 - Spot: {spotPlace}, Queue: {queueNumber}, Patient: {patientName}, Dept: {department}");

            var queueInfo = new SpotQueueInfo
            {
                SpotPlace = spotPlace,
                QueueNumber = queueNumber,
                PatientName = patientName,
                Department = department,
                LastUpdated = DateTime.Now
            };

            SpotQueues[spotPlace] = queueInfo;

            // ส่งไปยัง client ทุกคน
            await Clients.All.SendAsync("ReceiveQueueUpdate2", spotPlace, queueNumber, patientName, department);

            Console.WriteLine($"Broadcasted queue update to all clients");
        }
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

        // ✅ Method สำหรับส่งข้อมูล ShowQueue ไปยังกลุ่มเฉพาะ
        public async Task NotifyShowQueueUpdated(object queueData)
        {
            Console.WriteLine($"🔄 Hub: Sending ShowQueue update to all clients");

            // ส่งไปยังทุก client
            await Clients.All.SendAsync("NotifyShowQueueUpdated", queueData);

            // ส่งไปยังกลุ่มเฉพาะ
            await Clients.Group("ShowQueueGroup").SendAsync("NotifyShowQueueUpdated", queueData);
            await Clients.Group("AllQueuesGroup").SendAsync("NotifyShowQueueUpdated", queueData);
        }

        // ✅ Method แบบง่ายๆ สำหรับส่งข้อมูล
        public async Task SendShowQueueUpdate(string patientId, string hn, string queueDep, string updatedAt)
        {
            Console.WriteLine($"🔄 Hub: Sending ShowQueue update - {hn} at {queueDep}");
            await Clients.All.SendAsync("ReceiveShowQueueUpdate", patientId, hn, queueDep, updatedAt);
        }

        // Group management
        public async Task JoinShowQueueGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "ShowQueueGroup");
            Console.WriteLine($"✅ Client joined ShowQueueGroup: {Context.ConnectionId}");
        }

        public async Task LeaveShowQueueGroup()
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "ShowQueueGroup");
            Console.WriteLine($"❌ Client left ShowQueueGroup: {Context.ConnectionId}");
        }

        public async Task NotifyRemovePatient(string patientId, string hn)
        {
            // ส่งไปยังทุก client ที่อยู่ในกลุ่ม ShowQueueGroup
            await Clients.Group("ShowQueueGroup").SendAsync("NotifyRemovePatient", patientId, hn);

            // หรือส่งไปยังทุก client
            // await Clients.All.SendAsync("NotifyRemovePatient", patientId, hn);

            Console.WriteLine($"Hub: Sent NotifyRemovePatient for PatientId: {patientId}, HN: {hn}");
        }
        // Method สำหรับแจ้งว่าผู้ป่วยมาแล้ว
        public async Task NotifyPatientArrived(object patientData)
        {
            // ส่งให้ทุก client
            await Clients.All.SendAsync("NotifyPatientArrived", patientData);
            
            Console.WriteLine($"Hub: NotifyPatientArrived sent");
        }
    // Method สำหรับส่งข้อมูลเมื่อผู้ป่วยมาแล้ว
    public async Task SendPatientArrived(string queueDep, string hn)
    {
        Console.WriteLine($"🔵 Hub: SendPatientArrived received - QueueDep: {queueDep}, HN: {hn}");
        
        // ส่งให้ทุก client
        await Clients.All.SendAsync("SendPatientArrived", queueDep, hn);
        
        Console.WriteLine($"✅ Hub: SendPatientArrived sent to all clients");
    }
    }
    
    
}