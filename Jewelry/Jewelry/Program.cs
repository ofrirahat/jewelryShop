using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve default static files (e.g., wwwroot)
app.UseStaticFiles();

// Serve files from /uploadedFiles as a public endpoint
var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploadedFiles");
if (!Directory.Exists(uploadPath))
{
    Directory.CreateDirectory(uploadPath); // יצירת התיקייה אם לא קיימת
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadPath),
    RequestPath = "/uploadedFiles"
});

app.UseHttpsRedirection();
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
app.UseAuthorization();
app.MapControllers();
app.Run();
