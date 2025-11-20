using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using QueueXrayApi.Dto;
using QueueXrayApi.Hubs;
using QueueXrayApi.Services;

namespace QueueXrayApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentNameController : ControllerBase
    {
        private readonly DepartmentNameService _departmentService;
        private readonly IHubContext<QueueDepartmentHub> _hubContext;
        public DepartmentNameController(DepartmentNameService departmentNameService, IHubContext<QueueDepartmentHub> hubContext)
        {
            _departmentService = departmentNameService;
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment([FromBody] string name)
        {
            bool success = await _departmentService.AddDepartmentAsync(name);

            if (success)
                return Ok(new { message = "Department added successfully" });

            return BadRequest(new { message = "Department already exists or invalid input" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();

            var result = departments.Select(d => new
            {
                Id = d.Id,
                DepartmentName = d.Name
            });
            return Ok(departments);
        }

        [HttpGet ("DepartmentsNoHx")]
        public async Task<IActionResult> GetAllDepartmentsNoHx()
        {
            var departments = await _departmentService.GetAllDepartmentsNoHxAsync();

            var result = departments.Select(d => new
            {
                Id = d.Id,
                DepartmentName = d.Name
            });
            return Ok(departments);
        }
        [HttpPut("UpdateQueueDepartment/{id}")]
        public async Task<IActionResult> UpdateQueueDepartment(int id, [FromBody] QueueDepartmentUpdateDto updateDto)
        {
            try
            {
                var updated = await _departmentService.UpdateQueueDepartment(id, updateDto);

                // แจ้งเตือนการอัปเดตผ่าน SignalR
                await _hubContext.Clients.All.SendAsync("QueueDepartmentUpdated",
                    new
                    {
                        Id = id,
                        Name = updateDto.Name,
                        UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("UpdateQueueDepartments")]
        public async Task<IActionResult> UpdateQueueDepartments([FromBody] BatchUpdateRequest batchUpdateRequest)
        {
            try
            {
                var results = new List<UpdateResultResponse>();
                var errors = new List<UpdateResultResponse>();
                
                foreach (var update in batchUpdateRequest.Updates)
                {
                    try
                    {
                        var updateDto = new QueueDepartmentUpdateDto { Name = update.Name };
                        var updated = await _departmentService.UpdateQueueDepartment(update.Id, updateDto);
                        
                        results.Add(new UpdateResultResponse
                        {
                            Id = update.Id,
                            Success = true,
                            Name = update.Name
                        });
                    }
                    catch (InvalidOperationException ex)
                    {
                        errors.Add(new UpdateResultResponse
                        {
                            Id = update.Id,
                            Success = false,
                            Error = ex.Message,
                            Name = update.Name
                        });
                    }
                }

                // แจ้งเตือนการอัปเดตผ่าน SignalR
                if (results.Count > 0)
                {
                    await _hubContext.Clients.All.SendAsync("QueueDepartmentsUpdated", new
                    {
                        SuccessResults = results,
                        ErrorResults = errors,
                        UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                if (errors.Count > 0 && results.Count == 0)
                {
                    return BadRequest(new { 
                        Message = "การอัพเดททั้งหมดล้มเหลว", 
                        ErrorResults = errors 
                    });
                }

                return Ok(new { 
                    Message = "อัพเดทข้อมูลสำเร็จ", 
                    SuccessResults = results,
                    ErrorResults = errors,
                    TotalUpdated = results.Count,
                    TotalFailed = errors.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    error = "Internal server error",
                    message = ex.Message
                });
            }
        }
        
    }
}
