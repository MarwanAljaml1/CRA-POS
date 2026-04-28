using System.IO.Ports;

namespace PointOfSale.Integration;

public static class PointOfSaleConfiguration
{
    public static string Port { get; set; } = "COM5";
    public static int BaudRate { get; set; } = 9600;
    public static Parity Parity { get; set; } = Parity.Even;
    public static int DataBits { get; set; } = 7;
    public static StopBits StopBits { get; set; } = StopBits.One;


    public static string CurrencyCode { get; set; } = "634";
    public static string EcrNumber { get; set; } = "01";
}
