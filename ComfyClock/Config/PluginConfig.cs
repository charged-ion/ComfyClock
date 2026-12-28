namespace ComfyClock;

using BepInEx.Configuration;

using ComfyLib;

using UnityEngine;

public static class PluginConfig {
  public static ConfigEntry<bool> IsModEnabled { get; private set; }
  public static ConfigEntry<ClockHourFormat> ClockFormat { get; private set; }
  public static ConfigEntry<ClockTimeSource> TimeSource { get; private set; }
  public static ConfigEntry<Color> ClockTextColor { get; private set; }
  public static ConfigEntry<float> ClockTextFontSize { get; private set; }
  public static ConfigEntry<Vector2> ClockPanelPosition { get; private set; }

  public static void BindConfig(ConfigFile config) {
    IsModEnabled =
        config.BindInOrder(
            "_Global",
            "isModEnabled",
            true,
            "Globally enable or disable this mod.");

    IsModEnabled.OnSettingChanged(ClockController.ToggleClockPanel);

    ClockFormat =
        config.BindInOrder(
            "Clock",
            "clockFormat",
            ClockHourFormat.TwentyFourHour,
            "Show the time as a 12 hour clock (2:35 PM) or a 24 hour clock (14:35).");

    ClockFormat.OnSettingChanged(ClockController.RefreshClockText);

    TimeSource =
        config.BindInOrder(
            "Clock",
            "timeSource",
            ClockTimeSource.GameTime,
            "Show the in-game time of day, the real local time of this computer, or both.");

    TimeSource.OnSettingChanged(ClockController.RefreshClockText);

    ClockTextColor =
        config.BindInOrder(
            "Clock",
            "clockTextColor",
            Color.white,
            "Color of the clock text.");

    ClockTextColor.OnSettingChanged(ClockController.SetClockTextColor);

    ClockTextFontSize =
        config.BindInOrder(
            "Clock",
            "clockTextFontSize",
            20f,
            "Font size of the clock text.",
            new AcceptableValueRange<float>(8f, 64f));

    ClockTextFontSize.OnSettingChanged(ClockController.SetClockTextFontSize);

    ClockPanelPosition =
        config.BindInOrder(
            "Clock",
            "clockPanelPosition",
            new Vector2(0f, -10f),
            "Position of the clock text, as an offset from the top-center of the screen.");

    ClockPanelPosition.OnSettingChanged(ClockController.SetClockPanelPosition);
  }
}
