using System.Reflection;

namespace DesktopApp;

internal static class AboutDialogService
{
    private const string SupportEmail = "support@ConsultTik.com";
    private const string SupportPhone = "+962-64611942";

    public static void ShowAbout()
    {
        var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        var product = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? "CRA POS";
        var company = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? "ConsultTik";
        var version = assembly.GetName().Version?.ToString() ?? "1.0.0";

        var message = $"{product}\nVersion: {version}\nCompany: {company}\nContact: {SupportEmail}\nPhone: {SupportPhone}";
        DialogService.ShowInformation("  About", message);
    }
}
