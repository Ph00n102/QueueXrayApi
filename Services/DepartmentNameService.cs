using System;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QueueXrayApi.Data;
using QueueXrayApi.Dto;
using QueueXrayApi.Hubs;

namespace QueueXrayApi.Services;

public class DepartmentNameService
{
    private readonly MyWorldDbContext _context;
    private readonly IHubContext<QueueDepartmentHub> _hubContext;

    public DepartmentNameService(
        MyWorldDbContext context,
        IHubContext<QueueDepartmentHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public async Task<bool> AddDepartmentAsync(string departmentName)
    {
        if (string.IsNullOrWhiteSpace(departmentName))
            return false;

        // Check for duplicate
        bool exists = await _context.QueueDepartments
            .AnyAsync(d => d.Name == departmentName);

        if (exists)
            return false;

        var department = new QueueDepartment
        {
            Name = departmentName
        };

        _context.QueueDepartments.Add(department);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<string>> GetAllListDepartmentNamesAsync()
    {
        return await _context.QueueDepartments
            // .OrderBy(d => d.Name)
            .Select(d => d.Name)
            .ToListAsync();
    }

    public async Task<List<QueueDepartment>> GetAllDepartmentsAsync()
    {
        return await _context.QueueDepartments
            // .OrderBy(d => d.Name)
            .ToListAsync();
    }
    public async Task<List<QueueDepartment>> GetAllDepartmentsNoHxAsync()
    {
        return await _context.QueueDepartments
            .Where(d => d.Id != 8)                                                                                                                                                                                                                                                                                                                                       .Where(d => d.Id != 8)
            // .OrderBy(d => d.Name)
            .ToListAsync();
    }
    // public async Task<QueueDepartment> UpdateQueueDepartment(int id, QueueDepartmentUpdateDto updateDto)
    // {
    //     var existing = await _context.QueueDepartments.FindAsync(id);
    //     if (existing == null)
    //         throw new InvalidOperationException("Queue department not found");

    //     existing.Name = updateDto.Name;

    //     await _context.SaveChangesAsync();

    //     await NotifyDepartmentUpdate($"Queue department {id} updated: {updateDto.Name}");

    //     return existing;
    // }

    private async Task NotifyDepartmentUpdate(string message)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("ReceiveDepartmentNotification", new
            {
                Message = message,
                Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Type = "DepartmentUpdate"
            });
        }
        catch (Exception ex)
        {
            // ละเลย error ไม่ทำอะไร
            // หรือใช้ Console.WriteLine แทน
            Console.WriteLine($"Error sending notification: {ex.Message}");
        }
    }





    // Method สำหรับการอัพเดทหลายรายการ (optional)
    public async Task<List<UpdateResult>> UpdateQueueDepartmentsBatch(List<QueueDepartmentUpdateItem> updates)
    {
        var results = new List<UpdateResult>();

        // ใน method UpdateQueueDepartmentsBatch
            foreach (var update in updates)
            {
                try
                {
                    var existing = await _context.QueueDepartments.FindAsync(update.Id);
                    if (existing == null)
                    {
                        results.Add(new UpdateResult
                        {
                            Id = update.Id,
                            Success = false,
                            Error = "Queue department not found"
                        });
                        continue;
                    }

                    existing.Name = update.Name;
                    existing.UpdatedAt = DateTime.Now; // ตั้งค่า UpdatedAt

                    results.Add(new UpdateResult
                    {
                        Id = update.Id,
                        Success = true
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new UpdateResult
                    {
                        Id = update.Id,
                        Success = false,
                        Error = ex.Message
                    });
                }
            }

        await _context.SaveChangesAsync();

        // แจ้งเตือนการอัปเดต
        var successUpdates = results.Where(r => r.Success).ToList();
        if (successUpdates.Any())
        {
            await NotifyDepartmentUpdate($"Updated {successUpdates.Count} queue departments");
        }

        return results;
    }

    public async Task<QueueDepartment> UpdateQueueDepartment(int id, QueueDepartmentUpdateDto updateDto)
    {
        var existing = await _context.QueueDepartments.FindAsync(id);
        if (existing == null)
            throw new InvalidOperationException("Queue department not found");

        existing.Name = updateDto.Name;
        existing.UpdatedAt = DateTime.Now; // ตั้งค่า UpdatedAt

        await _context.SaveChangesAsync();

        await NotifyDepartmentUpdate($"Queue department {id} updated: {updateDto.Name}");

        return existing;
    }

    
        
   

    // DTO สำหรับ Service
    // public class UpdateResult
    // {
    //     public int Id { get; set; }
    //     public bool Success { get; set; }
    //     public string Error { get; set; } = string.Empty;
    // }

    // public class QueueDepartmentUpdateItem
    // {
    //     public int Id { get; set; }
    //     public string Name { get; set; } = string.Empty;
    // }

    // public class QueueDepartmentUpdateDto
    // {
    //     public string Name { get; set; } = string.Empty;
    // }



}
