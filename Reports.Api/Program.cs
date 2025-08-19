using BC.Reports.Core;
using BC.Reports.Core.Builders.Renderers;
using DinkToPdf.Contracts;
using DinkToPdf;

using Microsoft.Extensions.FileProviders;
using Reports.Infrastructure;
using BC.Reports.Core.Domain;
using System.Runtime.InteropServices;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddBCReportsModule();
builder.Services.AddInfrastructureModule();

builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation(options =>
    {
        var assembly = typeof(Reports.Application.GTH.GthPersonReport).Assembly;
        options.FileProviders.Add(
            new EmbeddedFileProvider(assembly, "Reports.Application") // baseNamespace
        );
    });

builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CORSPolicy", b => b
        .WithOrigins()
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials());
});

var context = new CustomAssemblyLoadContext();
var architecture = Environment.Is64BitOperatingSystem ? "x64" : "x86";
var libwkhtmltoxPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lib", architecture, "libwkhtmltox.dll");

if (File.Exists(libwkhtmltoxPath))
{
    context.LoadUnmanagedLibrary(libwkhtmltoxPath);
    builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
}

builder.Services.Configure<EmailOptions>(
    builder.Configuration.GetSection("Email"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("CORSPolicy");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
