using System;

namespace CraBackgroundService.Options;

public sealed class ScheduleOptions
{
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int Seconds { get; set; }

    public TimeSpan ToInterval()
    {
        var total = TimeSpan.Zero;

        if (Hours > 0)
        {
            total += TimeSpan.FromHours(Hours);
        }

        if (Minutes > 0)
        {
            total += TimeSpan.FromMinutes(Minutes);
        }

        if (Seconds > 0)
        {
            total += TimeSpan.FromSeconds(Seconds);
        }

        return total <= TimeSpan.Zero ? TimeSpan.FromSeconds(1) : total;
    }
}

