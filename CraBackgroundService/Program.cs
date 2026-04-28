using CraBackgroundService.Infrastructure;
using CraBackgroundService.InjectionService;
using CraBackgroundService.Options;
using CraBackgroundService.Workers;
using D365Apis.Configuration;
using D365Apis.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Muslim.Application.D365;
using Muslim.Data.EFCore.Sqlite;
using Muslim.Domain.LoggerService;
using Muslim.GenericRepository.Repositories;
using Muslim.IGenericRepository;
ELog.Log("service started");

if (!OperatingSystem.IsWindows())
{
    throw new PlatformNotSupportedException("This application runs on Windows only.");
}


Environment.ExitCode = await ServiceInstaller.TryInstallAsync().ConfigureAwait(false);


var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddWindowsService();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

builder.Services.AddOptions();
builder.Services.Configure<ScheduleOptions>(builder.Configuration.GetSection("Schedule"));

builder.Services.AddSingleton<ID365InfoAccessor, D365InfoAccessor>();

builder.Services.AddD365Apis(builder.Configuration);

builder.Services.AutoInjectedServices();
builder.Services.AddAutoScoped();
builder.Services.ConfigureValidator();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddDbContext<SqliteDbContext>(options =>
{
    var configuration = builder.Configuration;
    var sqliteConnection = configuration.GetConnectionString("SqliteConnection");
    options.UseSqlite(sqliteConnection);
});
builder.Services.ConfigureInjectExtensions();

BaseRepository.SetDbContext<SqliteDbContext>();

builder.Services.AddHostedService<InvoiceWorker>();
ELog.Log("service started");
var host = builder.Build();

await host.RunAsync().ConfigureAwait(false);




