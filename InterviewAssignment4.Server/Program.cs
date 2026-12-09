using Belus.DataAccess;
using Belus.Logging;
using InterviewAssignment4.Server.BackgroundServices;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFileLogger(loggerConfig =>
{
    loggerConfig.LogFilePath = GetRequiredSetting("LogFilePath");
    loggerConfig.ArchiveDirectoryPath = GetRequiredSetting("ArchiveDirectoryPath");
    loggerConfig.ArchiveFileName = GetRequiredSetting("ArchiveFileName");
    loggerConfig.ArchiveInterval = GetRequiredSetting("ArchiveInterval");
    loggerConfig.ArchiveFileSizeThreshold = long.Parse(GetRequiredSetting("ArchiveFileSizeThreshold"));
});

Dictionary<Type, Type> repositoryInterfaceTypeToRepositoryTypeMapping = RepositoryFactoryHelper.GetRepositoryInterfaceTypeToRepositoryTypeMapping(prefix: "Memory", suffix: "Repository");

builder.Services.AddSingleton(serviceProvider =>
{
    IRepositoryFactory repositoryFactory = new MemoryRepositoryFactory(serviceProvider, repositoryInterfaceTypeToRepositoryTypeMapping);
    StorageService storageService = new(repositoryFactory);
    return storageService;
});

builder.Services.AddHostedService<CreateDemoDataBackgroundService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

builder.Services.AddControllers();

var app = builder.Build();

app.Logger.LogInformation("Application starting.");

app.UseDefaultFiles();
app.MapStaticAssets();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();

string GetRequiredSetting(string key) =>
    builder.Configuration[key] ?? throw new InvalidOperationException($"Configuration '{key}' is missing.");
