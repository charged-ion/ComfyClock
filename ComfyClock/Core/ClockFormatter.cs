namespace ComfyClock;

using System;
using System.Globalization;

public enum ClockHourFormat {
  TwelveHour,
  TwentyFourHour,
}

public enum ClockTimeSource {
  GameTime,
  LocalTime,
  Both,
}

public static class ClockFormatter {
  public const int MinutesPerDay = 24 * 60;

  // EnvMan's day fraction: 0 is midnight, 0.25 is sunrise, 0.5 is noon and 0.75 is sunset.
  public static int DayFractionToMinuteOfDay(float dayFraction) {
    return Math.Max(0, Math.Min(MinutesPerDay - 1, (int) (dayFraction * MinutesPerDay)));
  }

  public static string FormatTime(int minuteOfDay, ClockHourFormat hourFormat) {
    int hour = minuteOfDay / 60;
    int minute = minuteOfDay % 60;

    if (hourFormat == ClockHourFormat.TwentyFourHour) {
      return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", hour, minute);
    }

    // Midnight and noon are both written as 12.
    int twelveHour = (hour % 12) == 0 ? 12 : hour % 12;
    string period = hour < 12 ? "AM" : "PM";

    return string.Format(CultureInfo.InvariantCulture, "{0}:{1:00} {2}", twelveHour, minute, period);
  }

  public static string FormatClock(
      int gameMinuteOfDay, int localMinuteOfDay, ClockTimeSource timeSource, ClockHourFormat hourFormat) {
    return timeSource switch {
      ClockTimeSource.GameTime => FormatTime(gameMinuteOfDay, hourFormat),
      ClockTimeSource.LocalTime => FormatTime(localMinuteOfDay, hourFormat),
      _ => $"Game {FormatTime(gameMinuteOfDay, hourFormat)}\nLocal {FormatTime(localMinuteOfDay, hourFormat)}",
    };
  }
}
