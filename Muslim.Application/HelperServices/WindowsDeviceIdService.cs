using Microsoft.Win32;
using System.Runtime.Versioning;

namespace Muslim.Application.HelperServices;

[SupportedOSPlatform("windows")]
public class WindowsDeviceIdService
{
    public static string GetDeviceId()
    {
        var view = Environment.Is64BitOperatingSystem
            ? RegistryView.Registry64
            : RegistryView.Registry32;

        using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
        using var key = hklm.OpenSubKey(@"SOFTWARE\Microsoft\SQMClient");

        var deviceId = key?.GetValue("MachineId") as string;

        if (string.IsNullOrWhiteSpace(deviceId))
            throw new InvalidOperationException("Device ID غير موجود في HKLM\\SOFTWARE\\Microsoft\\SQMClient\\MachineId.");

        return deviceId.Trim();
    }
}
