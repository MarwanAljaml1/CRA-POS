using System.Diagnostics;
using System.Management;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.ServiceProcess;


namespace CraBackgroundService.Infrastructure;

[SupportedOSPlatform("windows")]
public static class ServiceInstaller
{
    private const string DefaultServiceName = "CraBackgroundService";
    private const string DefaultDisplayName = "CRA Background Service";
    private const string ServiceDescription = "Background token fetch/refresh for D365FO";

    public static async Task<int> TryInstallAsync()
    {
        if (!Environment.UserInteractive)
        {
            return 0;
        }

        if (!IsElevated())
        {
            Console.Error.WriteLine("Error: Administrator privileges required to install the service.");
            return 1;
        }

        var serviceName = GetOverride("D365_SVC_NAME") ?? DefaultServiceName;
        var displayName = GetOverride("D365_SVC_DISPLAY") ?? DefaultDisplayName;

        var exePath = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
        if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
        {
            Console.Error.WriteLine("Error: Unable to resolve executable path.");
            return 1;
        }

        try
        {
            await RemoveExistingServiceAsync(serviceName).ConfigureAwait(false);
            await CreateServiceAsync(serviceName, displayName, exePath).ConfigureAwait(false);
            await ConfigureRecoveryAsync(serviceName).ConfigureAwait(false);
            await StartServiceAsync(serviceName).ConfigureAwait(false);

            using var controller = new ServiceController(serviceName);
            var pid = TryGetProcessId(serviceName);
            Console.WriteLine(pid.HasValue
                ? $"Service '{serviceName}' installed and running (PID {pid.Value})."
                : $"Service '{serviceName}' installed and running.");

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static string? GetOverride(string variable)
    {
        var value = Environment.GetEnvironmentVariable(variable);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static bool IsElevated()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static async Task RemoveExistingServiceAsync(string serviceName)
    {
        try
        {
            using var controller = new ServiceController(serviceName);
            _ = controller.Status; // throws if missing

            if (controller.Status != ServiceControllerStatus.Stopped)
            {
                controller.Stop();
                controller.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(20));
            }
        }
        catch (InvalidOperationException)
        {
            return;
        }

        await RunScAsync($"delete {serviceName}").ConfigureAwait(false);

        var deadline = DateTime.UtcNow.AddSeconds(20);
        while (DateTime.UtcNow < deadline)
        {
            var exists = ServiceController.GetServices().Any(s => s.ServiceName.Equals(serviceName, StringComparison.OrdinalIgnoreCase));
            if (!exists)
            {
                return;
            }

            await Task.Delay(500).ConfigureAwait(false);
        }

        throw new InvalidOperationException($"Timed out removing existing service '{serviceName}'.");
    }

    private static Task CreateServiceAsync(string serviceName, string displayName, string exePath)
    {
        var command = $"create {serviceName} binPath= \"{exePath}\" start= auto DisplayName= \"{displayName}\"";
        return RunScAsync(command);
    }

    private static async Task ConfigureRecoveryAsync(string serviceName)
    {
        await RunScAsync($"description {serviceName} \"{ServiceDescription}\"").ConfigureAwait(false);
        await RunScAsync($"failure {serviceName} reset= 86400 actions= restart/60000/restart/60000//").ConfigureAwait(false);
        await RunScAsync($"failureflag {serviceName} 1").ConfigureAwait(false);
    }

    private static async Task StartServiceAsync(string serviceName)
    {
        using var controller = new ServiceController(serviceName);
        controller.Start();
        controller.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(20));
        await Task.CompletedTask.ConfigureAwait(false);
    }

    private static Task RunScAsync(string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "sc.exe",
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };

        var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
        process.Exited += (_, _) =>
        {
            try
            {
                process.Refresh();
                var exitCode = process.ExitCode;
                if (exitCode == 0)
                {
                    tcs.TrySetResult(0);
                }
                else
                {
                    var error = process.StandardError.ReadToEnd().Trim();
                    if (string.IsNullOrEmpty(error))
                    {
                        error = process.StandardOutput.ReadToEnd().Trim();
                    }

                    tcs.TrySetException(new InvalidOperationException(string.IsNullOrEmpty(error) ? $"sc.exe exited with code {exitCode}" : error));
                }
            }
            finally
            {
                process.Dispose();
            }
        };

        if (!process.Start())
        {
            throw new InvalidOperationException("Failed to start sc.exe");
        }

        return tcs.Task;
    }

    private static int? TryGetProcessId(string serviceName)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher($"SELECT ProcessId FROM Win32_Service WHERE Name = '{serviceName.Replace("'", "''")}'");
            foreach (ManagementObject obj in searcher.Get())
            {
                if (obj["ProcessId"] is uint pid && pid != 0)
                {
                    return (int)pid;
                }
            }
        }
        catch
        {
            // Ignore WMI failures
        }

        return null;
    }
}



