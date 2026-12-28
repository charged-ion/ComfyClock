namespace ComfyClock.Tests;

using Xunit;

public class ClockFormatterTests {
  [Theory]
  [InlineData(0f, 0)]
  [InlineData(0.25f, 360)]
  [InlineData(0.5f, 720)]
  [InlineData(0.75f, 1080)]
  [InlineData(0.9999f, 1439)]
  [InlineData(1f, 1439)]
  [InlineData(-0.1f, 0)]
  public void DayFractionBecomesMinuteOfDay(float dayFraction, int expected) {
    Assert.Equal(expected, ClockFormatter.DayFractionToMinuteOfDay(dayFraction));
  }

  [Theory]
  [InlineData(0, "00:00")]
  [InlineData(65, "01:05")]
  [InlineData(720, "12:00")]
  [InlineData(875, "14:35")]
  [InlineData(1439, "23:59")]
  public void TwentyFourHourClockPadsTheHour(int minuteOfDay, string expected) {
    Assert.Equal(expected, ClockFormatter.FormatTime(minuteOfDay, ClockHourFormat.TwentyFourHour));
  }

  [Theory]
  [InlineData(0, "12:00 AM")]
  [InlineData(65, "1:05 AM")]
  [InlineData(719, "11:59 AM")]
  [InlineData(720, "12:00 PM")]
  [InlineData(875, "2:35 PM")]
  [InlineData(1439, "11:59 PM")]
  public void TwelveHourClockWritesMidnightAndNoonAsTwelve(int minuteOfDay, string expected) {
    Assert.Equal(expected, ClockFormatter.FormatTime(minuteOfDay, ClockHourFormat.TwelveHour));
  }

  [Fact]
  public void OneSourceShowsOnlyThatTime() {
    Assert.Equal(
        "14:35", ClockFormatter.FormatClock(875, 65, ClockTimeSource.GameTime, ClockHourFormat.TwentyFourHour));
    Assert.Equal(
        "1:05 AM", ClockFormatter.FormatClock(875, 65, ClockTimeSource.LocalTime, ClockHourFormat.TwelveHour));
  }

  [Fact]
  public void BothSourcesAreLabelledOnTwoLines() {
    Assert.Equal(
        "Game 14:35\nLocal 01:05",
        ClockFormatter.FormatClock(875, 65, ClockTimeSource.Both, ClockHourFormat.TwentyFourHour));
  }
}
