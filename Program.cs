using Microsoft.EntityFrameworkCore;
using QueueXrayApi.Data;
using QueueXrayApi.Hubs;
using QueueXrayApi.Models;
using QueueXrayApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MyWorldDbContext>(opt =>
         opt.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"), new MySqlServerVersion(new Version())));

builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseMySql(builder.Configuration.GetConnectionString("MyWorldDbConnection"), new MySqlServerVersion(new Version())));

builder.Services.AddScoped<QueueService>();
builder.Services.AddScoped<DepartmentNameService>();

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .SetIsOriginAllowed(_ => true)
              .AllowAnyHeader();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<QueueHub>("/queuehub");
app.MapHub<DisplayHub>("/displayhub");
app.MapHub<PrescriptionReceiptHub>("/prescriptionreceipthub");

app.Urls.Add("http://*:80");

app.Run();
