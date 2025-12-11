
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using QueueXrayApi.Data;
using QueueXrayApi.Dto;
using QueueXrayApi.Hubs;
using QueueXrayApi.Services;

namespace QueueXrayApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueueXrayController : ControllerBase
    {
        private readonly MyWorldDbContext db;
        private readonly QueueService _service;
        private readonly IHubContext<QueueHub> _hubContext;
        private readonly IHubContext<DisplayHub> _hubContext1;

        public QueueXrayController(MyWorldDbContext db, QueueService service, IHubContext<QueueHub> hubContext, IHubContext<DisplayHub> hubContext1)
        {
            this.db = db;
            _service = service;
            _hubContext = hubContext;
            _hubContext1 = hubContext1;
        }

        [HttpGet("GetQueueAll")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatients()
        {
            var queuePatient = await _service.GetQueuePatientAsync(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueAllToDay")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueueAllToDay()
        {
            var queuePatient = await _service.GetQueuePatientToDayAsync(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueNull")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientN()
        {
            var queuePatient = await _service.GetQueuePatientNAsync(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }

        [HttpGet("GetQueueS1")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientS1s()
        {
            var queuePatient = await _service.GetQueuePatientS1Async(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueS2")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientS2s()
        {
            var queuePatient = await _service.GetQueuePatientS2Async(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueDepartmentbyNameS1/{queueNameDep}")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueueDepartmentbyNameS1(string queueNameDep)
        {
            var queuePatient = await _service.GetQueueDepartmentbyNameS1Async(queueNameDep); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueDepartmentbyNameS2/{queueNameDep}")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueueDepartmentbyNameS2(string queueNameDep)
        {
            var queuePatient = await _service.GetQueueDepartmentbyNameS2Async(queueNameDep); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }


        [HttpGet("GetQueueHxNull")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientHxN()
        {
            var queuePatient = await _service.GetQueuePatientHxNAsync(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueHxS1")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientHxS1s()
        {
            var queuePatient = await _service.GetQueuePatientHxS1Async(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueHxS2")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientHxS2s()
        {
            var queuePatient = await _service.GetQueuePatientHxS2Async(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }

        [HttpGet("GetQueueGmNull")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientGmN()
        {
            var queuePatient = await _service.GetQueuePatientGmNAsync(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueGmS1")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientGmS1s()
        {
            var queuePatient = await _service.GetQueuePatientGmS1Async(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueGmS2")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueuePatientGmS2s()
        {
            var queuePatient = await _service.GetQueuePatientGmS2Async(); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }

        [HttpGet("GetQueueDepartmentbyNameHxS1/{queueName}")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueueDepartmentbyNameHxS1(string queueName)
        {
            var queuePatient = await _service.GetQueueDepartmentbyNameHxS1Async(queueName); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
        [HttpGet("GetQueueDepartmentbyNameHxS2/{queueName}")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetQueueDepartmentbyNameHxS2(string queueName)
        {
            var queuePatient = await _service.GetQueueDepartmentbyNameHxS2Async(queueName); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }

        // get string ovst-q- วันปัจจุบัน ใช้ในการ gen Qn
        [HttpGet]
        public IActionResult GetDateTimeNow()
        {
            var currentDateTime = DateTime.Now;
            var formattedDateTime = "ovst-q-" + currentDateTime.ToString("yyMMdd");

            return Ok(formattedDateTime);
        }

        // get queueHx of Hn
        [HttpGet("GetQueueHn")]
        public async Task<IActionResult> GetQueueHn([FromQuery] string hn)
        {
            var patient = await db.QueuePatients.FirstOrDefaultAsync(p => p.Hn == hn);
            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            return Ok(new
            {
                hn = patient.Hn,
                queueHx = patient.QueueHx,
                queueDep = patient.QueueDep,
                queueName = patient.QueueName,
                queueNameDep = patient.QueueNameDep, // <-- Add this line
                createdAt = patient.CreatedAt
            });
        }

        [HttpGet("GetLatestQueue")]
        public async Task<IActionResult> GetLatestQueue([FromQuery] string hn)
        {
            try
            {
                // หาคิวล่าสุดโดยไม่จำกัดวัน
                var patient = await db.QueuePatients
                    .Where(p => p.Hn == hn)
                    .OrderByDescending(p => p.CreatedAt)
                    .FirstOrDefaultAsync();

                if (patient == null)
                    return NotFound(new { message = "No queue found for this HN" });

                return Ok(new
                {
                    hn = patient.Hn,
                    queueHx = patient.QueueHx,
                    queueDep = patient.QueueDep,
                    queueName = patient.QueueName,
                    queueNameDep = patient.QueueNameDep,
                    createdAt = patient.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }


        [HttpPost("AddQueueHx")]
        public async Task<IActionResult> AddQueueHx([FromQuery] string hn, [FromQuery] int departmentId, [FromQuery] int departmentId1)
        {
            bool success = await _service.AddQueueSxPatient(hn, departmentId, departmentId1);
            if (success)
                return Ok(new { message = "Queue added successfully" });

            return BadRequest(new { message = "Failed to add queue" });
        }

        [HttpPost("AddQueueDep")]
        public async Task<IActionResult> AddQueueDep([FromQuery] string hn, [FromQuery] int departmentId)
        {
            bool success = await _service.UpdateQueueSxPatient(hn, departmentId);
            if (success)
                return Ok(new { message = "Queue updated successfully" });

            return BadRequest(new { message = "Failed to update queue" });
        }
        // [HttpPut("AddQueueStatus/{id}")] // PUT สำหรับอัปเดตข้อมูล StoreType
        // public async Task<IActionResult> AddQueueStatus(int id, [FromBody] QueueStatusUpdateDto queueStatusUpdateDto)
        // {
        //     try
        //     {
        //         var updated = await _service.UpdateQueueStatus(id, queueStatusUpdateDto.Status);
        //         return Ok(updated);
        //     }
        //     catch (InvalidOperationException ex)
        //     {
        //         return BadRequest(new { error = ex.Message });
        //     }
        // }
        // [HttpPut("AddQueueStatusHx/{id}")] // PUT สำหรับอัปเดตข้อมูล StoreType
        // public async Task<IActionResult> AddQueueStatusHx(int id, [FromBody] QueueStatusHxUpdateDto queueStatusHxUpdateDto)
        // {
        //     try
        //     {
        //         var updated = await _service.UpdateQueueStatusHx(id, queueStatusHxUpdateDto.StatusHx);
        //         return Ok(updated);
        //     }
        //     catch (InvalidOperationException ex)
        //     {
        //         return BadRequest(new { error = ex.Message });
        //     }
        // }

        // [HttpPost("AddQueueHx1")]
        // public async Task<IActionResult> AddQueueHx1(string hn, int departmentId, int departmentId1)
        // {
        //     var patient = await _service.AddQueueSxPatient1(hn, departmentId, departmentId1);

        //     if (patient != null)
        //     {
        //         return Ok(new
        //         {
        //             hn = patient.Hn,
        //             queueHx = patient.QueueHx,
        //             queueDep = patient.QueueDep,
        //             queueName = patient.QueueName,
        //             queueNameDep = patient.QueueNameDep,
        //             createdAt = patient.CreatedAt
        //         });
        //     }

        //     return BadRequest(new { message = "Failed to add queue" });
        // }
        [HttpPut("AddQueueStatus/{id}")]
        public async Task<IActionResult> AddQueueStatus(int id, [FromBody] QueueStatusUpdateDto queueStatusUpdateDto)
        {
            try
            {
                var updated = await _service.UpdateQueueStatus(id, queueStatusUpdateDto.Status);

                // แจ้งเตือนการอัปเดตผ่าน SignalR
                await _hubContext.Clients.All.SendAsync("QueueStatusUpdated",
                    new
                    {
                        Id = id,
                        Status = queueStatusUpdateDto.Status,
                        UpdatedAt = DateTime.Now
                    });

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("AddQueueStatusHx/{id}")]
        public async Task<IActionResult> AddQueueStatusHx(int id, [FromBody] QueueStatusHxUpdateDto queueStatusHxUpdateDto)
        {
            try
            {
                var updated = await _service.UpdateQueueStatusHx(id, queueStatusHxUpdateDto.StatusHx);

                // แจ้งเตือนการอัปเดตผ่าน SignalR
                await _hubContext.Clients.All.SendAsync("QueueStatusHxUpdated",
                    new
                    {
                        Id = id,
                        StatusHx = queueStatusHxUpdateDto.StatusHx,
                        UpdatedAt = DateTime.Now
                    });

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("AddQueueStatusGm/{id}")]
        public async Task<IActionResult> AddQueueStatusGm(int id, [FromBody] QueueStatusGmUpdateDto queueStatusGmUpdateDto)
        {
            try
            {
                var updated = await _service.UpdateQueueStatusGm(id, queueStatusGmUpdateDto.StatusGm);

                // แจ้งเตือนการอัปเดตผ่าน SignalR
                await _hubContext.Clients.All.SendAsync("QueueStatusGmUpdated",
                    new
                    {
                        Id = id,
                        StatusGm = queueStatusGmUpdateDto.StatusGm,
                        UpdatedAt = DateTime.Now
                    });

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("AddQueueHx1")]
        public async Task<IActionResult> AddQueueHx1(string hn, int departmentId)
        {
            var patient = await _service.AddQueueSxPatient1(hn, departmentId);

            if (patient != null)
            {
                // แจ้งเตือนเมื่อมีการเพิ่มคิวใหม่
                await _hubContext.Clients.All.SendAsync("NewQueueAdded",
                    new
                    {
                        Hn = patient.Hn,
                        QueueHx = patient.QueueHx,
                        QueueDep = patient.QueueDep,
                        QueueName = patient.QueueName,
                        // QueueNameDep = patient.QueueNameDep,
                        CreatedAt = patient.CreatedAt
                    });

                return Ok(new
                {
                    hn = patient.Hn,
                    queueHx = patient.QueueHx,
                    queueDep = patient.QueueDep,
                    queueName = patient.QueueName,
                    // queueNameDep = patient.QueueNameDep,
                    createdAt = patient.CreatedAt
                });

            }

            return BadRequest(new { message = "Failed to add queue" });
        }
        // API สำหรับส่งข้อความถึงแผนกเฉพาะ
        [HttpPost("NotifyDepartment/{departmentId}")]
        public async Task<IActionResult> NotifyDepartment(string departmentId, [FromBody] string message)
        {
            await _hubContext.Clients.Group($"department_{departmentId}").SendAsync("ReceiveDepartmentNotification", message);
            return Ok(new { message = "Notification sent to department" });
        }

        // API สำหรับดึงข้อมูลกลุ่มที่ใช้งาน
        [HttpGet("ActiveGroups")]
        public IActionResult GetActiveGroups()
        {
            // หมายเหตุ: การดึงข้อมูล groups ที่ active อยู่จริงๆ อาจต้องการการ implement เพิ่มเติม
            // นี่เป็นเพียงตัวอย่าง
            return Ok(new
            {
                Groups = new[] { "all_queues", "department_1", "department_2" }
            });
        }

        [HttpPost("announce")]
        public async Task<IActionResult> AnnounceQueue([FromBody] QueueAnnoucement announcement)
        {
            if (announcement == null)
                return BadRequest("Invalid announcement data");

            await _hubContext.Clients.All.SendAsync("ReceiveQueueUpdate",
                announcement.SpotPlace,
                announcement.QueueNumber,
                announcement.PatientName,
                announcement.Department);

            return Ok();
        }
        [HttpPost("announce-to-spot")]
        public async Task<IActionResult> AnnounceQueueToSpot([FromBody] QueueAnnouncement announcement)
        {
            if (announcement == null)
                return BadRequest("Invalid announcement data");

            await _hubContext1.Clients.Group($"spot_{announcement.SpotPlace}").SendAsync("ReceiveQueueUpdate1",
                announcement.SpotPlace,
                announcement.QueueNumber,
                announcement.PatientName,
                announcement.Department);

            return Ok();
        }
        [HttpPost("announceGm")]
        public async Task<IActionResult> AnnounceQueueGm([FromBody] QueueAnnouncement announcement)
        {
            if (announcement == null)
                return BadRequest("Invalid announcement data");

            await _hubContext1.Clients.Group($"spot_{announcement.SpotPlace}").SendAsync("ReceiveQueueUpdate2",
                announcement.SpotPlace,
                announcement.QueueNumber,
                announcement.PatientName,
                announcement.Department);

            return Ok();
        }
        // ใน QueuePatientController.cs
        [HttpGet("GetQueueByDate")]
        public async Task<ActionResult<QueuePatient[]>> GetQueueByDate([FromQuery] DateTime date)
        {
            var queuePatient = await _service.GetQueuePatientByDateAsync(date);
            return Ok(queuePatient);
        }
        // ใน QueuePatientController.cs
        [HttpGet("GetQueueByDateHxS1")]
        public async Task<ActionResult<QueuePatient[]>> GetQueueByDateHxS1([FromQuery] DateTime date)
        {
            var queuePatient = await _service.GetQueuePatientByDateHx1Async(date);
            return Ok(queuePatient);
        }
        [HttpGet("GetQueueByDateS1")]
        public async Task<ActionResult<QueuePatient[]>> GetQueueByDateS1([FromQuery] DateTime date)
        {
            var queuePatient = await _service.GetQueuePatientByDateS1Async(date);
            return Ok(queuePatient);
        }

        [HttpGet("GetPatientVisits/{hn}")]
        public async Task<ActionResult<PatientVisit>> GetPatientVisits(string hn)
        {
            try
            {
                var patientVisit = await _service.GetPatientVisitsAsync(hn);

                if (patientVisit == null)
                {
                    return NotFound($"ไม่พบข้อมูลสำหรับ HN: {hn}");
                }

                return Ok(patientVisit);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"เกิดข้อผิดพลาด: {ex.Message}");
            }
        }
        [HttpPut("ShowQueue/{id}")]
        public async Task<IActionResult> ShowQueue(int id, [FromBody] ShowQueueUpdateDto ShowQueueUpdateDto)
        {
            try
            {
                var updated = await _service.UpdateShowQueue(id, ShowQueueUpdateDto.QueueDep);

                // แจ้งเตือนการอัปเดตผ่าน SignalR
                await _hubContext.Clients.All.SendAsync("QueueShowQueue",
                    new
                    {
                        Id = id,
                        QueueDep = ShowQueueUpdateDto.QueueDep,
                        UpdatedAt = DateTime.Now
                    });

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("GetShowQueue/{queueNo}")] // ใช้สำหรับ HTTP GET แบบไม่มีพารามิเตอร์
        public async Task<ActionResult<QueuePatient[]>> GetShowQueue(int queueNo)
        {
            var queuePatient = await _service.GetShowQueueAsync(queueNo); // เรียก service เพื่อดึงข้อมูล
            return Ok(queuePatient); // ส่งข้อมูลกลับแบบ 200 OK
        }
    }
}