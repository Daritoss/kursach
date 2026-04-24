using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using mediaProject.Interfaces;
using mediaProject.Middleware;
using mediaProject.Services;
using mediaProject.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<MediaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MediaDb")));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddScoped<IUserService, EfUserService>();
builder.Services.AddScoped<ISectionService, EfSectionService>();
builder.Services.AddScoped<ITaskService, EfTaskService>();
builder.Services.AddScoped<ICommentService, EfCommentService>();
builder.Services.AddScoped<INotificationService, EfNotificationService>();
builder.Services.AddScoped<IReportService, EfReportService>();
builder.Services.AddScoped<ITokenSessionService, TokenSessionService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MediaDbContext>();
    await DbSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "swagger";
    });
}

// Enable HTTPS redirection only when the app is actually configured to listen on HTTPS.
// This prevents redirect loops/connection failures when the app is started with HTTP-only URLs
// (for example, when running the built exe from the output folder).
var configuredUrls = builder.Configuration["ASPNETCORE_URLS"];
var hasHttpsEndpoint = configuredUrls?.Contains("https://", StringComparison.OrdinalIgnoreCase) == true;

if (hasHttpsEndpoint)
{
    app.UseHttpsRedirection();
}

// Настройки статических файлов с UTF-8 кодировкой
var staticFileOptions = new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Устанавливаем UTF-8 для HTML файлов
        if (ctx.File.Name.EndsWith(".html"))
        {
            ctx.Context.Response.Headers.Append("Content-Type", "text/html; charset=utf-8");
        }
        // Отключаем кэширование в режиме разработки
        ctx.Context.Response.Headers.Append("Cache-Control", "no-cache, no-store, must-revalidate");
        ctx.Context.Response.Headers.Append("Pragma", "no-cache");
        ctx.Context.Response.Headers.Append("Expires", "0");
    }
};

app.UseDefaultFiles();
app.UseStaticFiles(staticFileOptions);

app.UseCors();
app.UseAuthentication();
app.UseMiddleware<TokenSessionMiddleware>();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();

//# dotnet tool install --global dotnet-ef
//dotnet ef migrations add InitialCreate --project "D:\4 курс\предметы\трпо\трукурсач\mediaProject\mediaProject\mediaProject.csproj"
//dotnet ef database update --project "D:\4 курс\предметы\трпо\трукурсач\mediaProject\mediaProject\mediaProject.csproj"
