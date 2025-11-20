using Microsoft.EntityFrameworkCore;

namespace QueueXrayApi.Data;

public class MyWorldDbContext : DbContext
{
    public MyWorldDbContext(DbContextOptions<MyWorldDbContext> options) : base(options)
    {

    }

    public DbSet<QueueCount> QueueCounts { get; set; }
    public DbSet<QueuePatient> QueuePatients { get; set; }
    public DbSet<QueueDepartment> QueueDepartments { get; set; }
}