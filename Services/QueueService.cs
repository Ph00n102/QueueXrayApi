using System;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using QueueXrayApi.Data;
using QueueXrayApi.Models;
using QueueXrayApi.Hubs;

namespace QueueXrayApi.Services;

public class QueueService
{
    private readonly ApplicationDbContext _context1;
    private readonly MyWorldDbContext _context;
    private readonly IHubContext<QueueHub> _hubContext;
    private readonly IHubContext<DisplayHub> _hubContext1;

    public QueueService(MyWorldDbContext context, ApplicationDbContext context1, IHubContext<QueueHub> hubContext, IHubContext<DisplayHub> hubContext1)
    {
        _context = context;
        _context1 = context1;
        _hubContext = hubContext;
        _hubContext1 = hubContext1;
    }

    public async Task<QueuePatient[]> GetQueuePatientAsync()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientToDayAsync()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.CreatedAt.HasValue
                && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientNAsync()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.Status == null
                    && q.StatusHx == 1
                    && q.CreatedAt.HasValue
                    && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }

    public async Task<QueuePatient[]> GetQueuePatientS1Async()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.Status == 1 && q.StatusHx == 1 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientS2Async()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.Status == 2 && q.StatusHx == 1 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }


    public async Task<QueuePatient[]> GetQueueDepartmentbyNameS1Async(string queueNameDep)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.QueueNameDep.ToLower().Contains(queueNameDep.ToLower()) && q.Status == null && q.StatusHx == 1 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueueDepartmentbyNameS2Async(string queueNameDep)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.QueueNameDep.ToLower().Contains(queueNameDep.ToLower()) && q.Status == 2 && q.StatusHx == 1 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }

    public async Task<QueuePatient[]> GetQueuePatientHxNAsync()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.StatusHx == null && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientHxS1Async()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.StatusHx == 1 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientHxS2Async()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => (q.StatusHx == 2 || q.StatusHx == 3) && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientGmNAsync()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.StatusGm == null && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientGmS1Async()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.Status == 1 && q.StatusHx == 1 && q.StatusGm == null && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientGmS2Async()
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.Status == 1 && q.StatusHx == 1 && (q.StatusGm == 2 || q.StatusGm == 3) && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueueDepartmentbyNameHxS1Async(string queueName)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.QueueName.ToLower().Contains(queueName.ToLower()) && q.StatusHx == null && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }

    public async Task<QueuePatient[]> GetQueueDepartmentbyNameHxS2Async(string queueName)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.QueueName.ToLower().Contains(queueName.ToLower()) && q.StatusHx == 2 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }

    public async Task<int?> GetQueueParam(string param)
    {
        // Find the record by param
        var record = await _context.QueueCounts.FirstOrDefaultAsync(s => s.QueueName == param);

        if (record == null)
        {
            // If no record exists, insert a new one with Count = 1
            record = new QueueCount
            {
                QueueName = param,
                Count = 1 // Initialize count at 1
            };

            _context.QueueCounts.Add(record);
            await _context.SaveChangesAsync(); // Save new entry
            return record.Count; // Return 1
        }

        // If record exists, increment count
        record.Count += 1; // Increment count
        await _context.SaveChangesAsync(); // Save the update to the database

        return record.Count; // Returning Param as the SerialNumber
    }

    // public async Task<bool> AddQueueSxPatient(string hn)
    // {
    //     // Create and add the MySqlParameter
    //     DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
    //     var name = "Surgery-" + dateOnly.ToString("yyyyMMdd"); 

    //     // Get the incremented count for "Surgery"
    //     int? queueNumber = await GetQueueParam(name);

    //     if (queueNumber == null)
    //     {
    //         return false; // Unable to retrieve queue number
    //     }

    //     // Create a new QueuePatient record
    //     var newQueuePatient = new QueuePatient
    //     {
    //         Hn = hn,
    //         QueueHx = queueNumber.Value, // Assign the queue number from GetQueueParam
    //         QueueName = name,
    //         CreatedAt = DateTime.UtcNow
    //     };

    //     // Insert into the database
    //     _context.QueuePatients.Add(newQueuePatient);
    //     await _context.SaveChangesAsync();

    //     return true; // Successfully added
    // }
    public async Task<bool> AddQueueSxPatient(string hn, int departmentId, int departmentId1)
    {
        var department = await _context.QueueDepartments.FindAsync(departmentId);
        if (department == null)
            return false;

        var dateOnly = DateOnly.FromDateTime(DateTime.Now);
        var queueName = $"{department.Name}-{dateOnly:yyyyMMdd}";

        int? queueNumber = await GetQueueParam(queueName);
        if (queueNumber == null)
            return false;

        var department1 = await _context.QueueDepartments.FindAsync(departmentId1);
        if (department1 == null)
            return false;

        var dateOnly1 = DateOnly.FromDateTime(DateTime.Now);
        var queueName1 = $"{department1.Name}-{dateOnly1:yyyyMMdd}";

        int? queueNumber1 = await GetQueueParam(queueName1);
        if (queueNumber1 == null)
            return false;

        // Convert to Buddhist date format like "25680623"
        //     string buddhistDate = (dateOnly1.Year + 543).ToString() + dateOnly1.ToString("MMdd");

        //    var existingPatient = await _context.QueuePatients
        //         .Where(p => p.Hn == hn && p.QueueName != null && p.QueueName.Contains(buddhistDate))
        //         .OrderByDescending(p => p.CreatedAt)
        //         .FirstOrDefaultAsync();

        //     if (existingPatient == null)
        //         return false;

        var newQueuePatient = new QueuePatient
        {
            Hn = hn,
            QueueHx = queueNumber.Value,
            QueueName = queueName,
            CreatedAt = DateTime.Now,
            QueueDep = queueNumber1.Value,
            QueueNameDep = queueName1
        };

        _context.QueuePatients.Add(newQueuePatient);
        await _context.SaveChangesAsync();
        return true;
    }


    // public async Task<bool> UpdateQueueSxPatient(string hn, string department)
    // {
    //     // Create and add the MySqlParameter
    //     DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
    //     var name = department + dateOnly.ToString("yyyyMMdd");

    //     // Get the incremented count for the department queue
    //     int? queueNumber = await GetQueueParam(name);

    //     if (queueNumber == null)
    //     {
    //         return false; // Unable to retrieve queue number
    //     }

    //     // Find the existing patient record
    //     var existingPatient = await _context.QueuePatients.FirstOrDefaultAsync(p => p.Hn == hn);

    //     if (existingPatient != null)
    //     {
    //         // Update QueueDep with the new queue number
    //         existingPatient.QueueDep = queueNumber.Value;
    //         existingPatient.QueueName = name; // <-- Add this line
    //         //existingPatient.UpdatedAt = DateTime.UtcNow; // Assuming there's an UpdatedAt field

    //         await _context.SaveChangesAsync();
    //         return true; // Successfully updated
    //     }

    //     return false; // Patient not found
    // }

    // public async Task<bool> UpdateQueueSxPatient(string hn, int departmentId)
    // {
    //     var department = await _context.QueueDepartments.FindAsync(departmentId);
    //     if (department == null)
    //         return false;

    //     var dateOnly = DateOnly.FromDateTime(DateTime.Now);
    //     var queueName = $"{department.Name}-{dateOnly:yyyyMMdd}";

    //     int? queueNumber = await GetQueueParam(queueName);
    //     if (queueNumber == null)
    //         return false;

    //     var existingPatient = await _context.QueuePatients.FirstOrDefaultAsync(p => p.Hn == hn);
    //     if (existingPatient == null)
    //         return false;

    //     existingPatient.QueueDep = queueNumber.Value;
    //     // existingPatient.QueueName = queueName;
    //     await _context.SaveChangesAsync();
    //     return true;
    // }

    public async Task<bool> UpdateQueueSxPatient(string hn, int departmentId)
    {
        var department = await _context.QueueDepartments.FindAsync(departmentId);
        if (department == null)
            return false;

        var dateOnly = DateOnly.FromDateTime(DateTime.Now);
        var queueName = $"{department.Name}-{dateOnly:yyyyMMdd}";

        int? queueNumber = await GetQueueParam(queueName);
        if (queueNumber == null)
            return false;

        // Convert to Buddhist date format like "25680623"
        string buddhistDate = (dateOnly.Year + 543).ToString() + dateOnly.ToString("MMdd");

        var existingPatient = await _context.QueuePatients
             .Where(p => p.Hn == hn && p.QueueName != null && p.QueueName.Contains(buddhistDate))
             .OrderByDescending(p => p.CreatedAt)
             .FirstOrDefaultAsync();

        if (existingPatient == null)
            return false;

        existingPatient.QueueDep = queueNumber.Value;
        existingPatient.QueueNameDep = queueName; // <-- Save department queue name
        await _context.SaveChangesAsync();
        return true;
    }
    // public async Task<QueuePatient> UpdateQueueStatus(int id, int newStatus)
    // {
    //     var existing = await _context.QueuePatients.FindAsync(id);
    //     if (existing == null)
    //         throw new InvalidOperationException("Queue patient not found");

    //     existing.Status = newStatus;
    //     await _context.SaveChangesAsync();

    //     return existing;
    // }
    // public async Task<QueuePatient> UpdateQueueStatusHx(int id, int newStatus)
    // {
    //     var existing = await _context.QueuePatients.FindAsync(id);
    //     if (existing == null)
    //         throw new InvalidOperationException("Queue patient not found");

    //     existing.StatusHx = newStatus;
    //     await _context.SaveChangesAsync();

    //     return existing;
    // }
    public async Task NotifyQueueUpdate(string message)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveQueueUpdate", message);
    }

    public async Task NotifyQueueGroupUpdate(string groupName, string message)
    {
        await _hubContext.Clients.Group(groupName).SendAsync("ReceiveQueueUpdate", message);
    }
    public async Task NotifyQueueUpdate1(string message)
    {
        await _hubContext1.Clients.All.SendAsync("ReceiveQueueUpdate1", message);
    }

    public async Task NotifyQueueGroupUpdate1(string groupName, string message)
    {
        await _hubContext1.Clients.Group(groupName).SendAsync("ReceiveQueueUpdate1", message);
    }
    public async Task NotifyQueueUpdate2(string message)
    {
        await _hubContext1.Clients.All.SendAsync("ReceiveQueueUpdate2", message);
    }

    public async Task NotifyQueueGroupUpdate2(string groupName, string message)
    {
        await _hubContext1.Clients.Group(groupName).SendAsync("ReceiveQueueUpdate2", message);
    }

    // แก้ไขเมธอดที่เกี่ยวข้องกับการอัปเดตคิวเพื่อแจ้งเตือน
    public async Task<QueuePatient> UpdateQueueStatus(int id, int newStatus)
    {
        var existing = await _context.QueuePatients.FindAsync(id);
        if (existing == null)
            throw new InvalidOperationException("Queue patient not found");

        existing.Status = newStatus;
        await _context.SaveChangesAsync();

        // แจ้งเตือนการอัปเดต
        await NotifyQueueUpdate($"Queue {id} status updated to {newStatus}");

        return existing;
    }

    public async Task<QueuePatient> UpdateQueueStatusHx(int id, int newStatus)
    {
        var existing = await _context.QueuePatients.FindAsync(id);
        if (existing == null)
            throw new InvalidOperationException("Queue patient not found");

        existing.StatusHx = newStatus;
        await _context.SaveChangesAsync();

        // แจ้งเตือนการอัปเดตผ่าน Hub ที่ถูกต้อง
        await _hubContext.Clients.All.SendAsync("QueueStatusHxUpdated",
            new
            {
                Id = id,
                StatusHx = newStatus,
                UpdatedAt = DateTime.Now
            });

        // แจ้งเตือนการอัปเดต
        await NotifyQueueUpdate($"Queue {id} history status updated to {newStatus}");
        return existing;
    }

    public async Task<QueuePatient> UpdateQueueStatusGm(int id, int newStatus)
    {
        var existing = await _context.QueuePatients.FindAsync(id);
        if (existing == null)
            throw new InvalidOperationException("Queue patient not found");

        existing.StatusGm = newStatus;
        await _context.SaveChangesAsync();

        // แจ้งเตือนการอัปเดตผ่าน Hub ที่ถูกต้อง
        await _hubContext.Clients.All.SendAsync("QueueStatusGmUpdated",
            new
            {
                Id = id,
                StatusGm = newStatus,
                UpdatedAt = DateTime.Now
            });

        // แจ้งเตือนการอัปเดต
        await NotifyQueueUpdate($"Queue {id} history status updated to {newStatus}");
        return existing;
    }

    public async Task<QueuePatient> AddQueueSxPatient1(string hn, int departmentId)
    {
        var department = await _context.QueueDepartments.FindAsync(departmentId);
        if (department == null)
            return null;

        var dateOnly = DateOnly.FromDateTime(DateTime.Now);
        var queueName = $"{department.Name}-{dateOnly:yyyyMMdd}";

        int? queueNumber = await GetQueueParam(queueName);
        if (queueNumber == null)
            return null;

        // var department1 = await _context.QueueDepartments.FindAsync(departmentId1);
        // if (department1 == null)
        //     return null;

        // var dateOnly1 = DateOnly.FromDateTime(DateTime.Now);
        // var queueName1 = $"{department1.Name}-{dateOnly1:yyyyMMdd}";

        // int? queueNumber1 = await GetQueueParam(queueName1);
        // if (queueNumber1 == null)
        //     return null;

        var newQueuePatient = new QueuePatient
        {
            Hn = hn,
            QueueHx = queueNumber.Value,
            QueueName = queueName,
            CreatedAt = DateTime.Now
            // QueueDep = queueNumber1.Value,
            // QueueNameDep = queueName1
        };

        _context.QueuePatients.Add(newQueuePatient);
        await _context.SaveChangesAsync();
        return newQueuePatient;
    }
    // ใน QueuePatientService.cs
    public async Task<QueuePatient[]> GetQueuePatientByDateAsync(DateTime date)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.CreatedAt.HasValue && q.CreatedAt.Value.Date == date.Date)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientByDateHx1Async(DateTime date)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.CreatedAt.HasValue && q.CreatedAt.Value.Date == date.Date && q.StatusHx == 1)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }
    public async Task<QueuePatient[]> GetQueuePatientByDateS1Async(DateTime date)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.CreatedAt.HasValue && q.CreatedAt.Value.Date == date.Date && q.Status == 1)
            .OrderByDescending(p => p.CreatedAt)
            .ToArrayAsync();
    }

    public async Task<PatientVisit> GetPatientVisitsAsync(string hn)
    {
        return await (from pt in _context1.Patients
                      join o in _context1.Ovsts on pt.Hn equals o.Hn into ovstJoin
                      from o in ovstJoin.DefaultIfEmpty()
                      join p in _context1.Pttypes on o.Pttype equals p.Pttype1 into pttypeJoin
                      from p in pttypeJoin.DefaultIfEmpty()
                      where pt.Hn == hn
                      orderby o.Vstdate descending
                      select new PatientVisit
                      {
                          Cid = pt.Cid,
                          Pname = pt.Pname,
                          Fname = pt.Fname,
                          Lname = pt.Lname,
                          Sex = pt.Sex,
                          Name = p.Name,
                          Birthday = pt.Birthday,
                          Pttype = o.Pttype,
                          PttypeCode = p.Pttype1,
                          Vstdate = o.Vstdate,
                          Vsttime = o.Vsttime
                      })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
    }

    public async Task<QueuePatient> UpdateShowQueue(int id, int newStatus)
    {
        var existing = await _context.QueuePatients.FindAsync(id);
        if (existing == null)
            throw new InvalidOperationException("Queue patient not found");

        existing.QueueDep = newStatus;
        await _context.SaveChangesAsync();

        // แจ้งเตือนการอัปเดตผ่าน Hub ที่ถูกต้อง
        await _hubContext.Clients.All.SendAsync("QueueShowQueue",
            new
            {
                Id = id,
                QueueDep = newStatus,
                UpdatedAt = DateTime.Now
            });

        // แจ้งเตือนการอัปเดต
        await NotifyQueueUpdate($"Queue {id} history status updated to {newStatus}");
        return existing;
    }
    public async Task<QueuePatient[]> GetShowQueueAsync(int queueNo)
    {
        return await _context.QueuePatients
            .AsNoTracking()
            .Where(q => q.QueueDep == queueNo && q.Status == null && q.StatusHx == 1 && q.CreatedAt.HasValue && q.CreatedAt.Value.Date == DateTime.Today)
            .OrderBy(p => p.Id)
            .ToArrayAsync();
    }
}
