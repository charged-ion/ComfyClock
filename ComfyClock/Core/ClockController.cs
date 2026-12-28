namespace ComfyClock;

using System;
using System.Collections;

using ComfyLib;

using UnityEngine;

using static PluginConfig;

public static class ClockController {
  const int UnknownMinute = -1;

  public static ClockPanel ClockPanel { get; private set; }

  static Coroutine _updateCoroutine;
  static int _lastGameMinute = UnknownMinute;
  static int _lastLocalMinute = UnknownMinute;

  public static bool HasValidClockPanel() {
    return ClockPanel?.Panel;
  }

  public static void ToggleClockPanel() {
    if (_updateCoroutine != null) {
      Hud.m_instance.Ref()?.StopCoroutine(_updateCoroutine);
      _updateCoroutine = null;
    }

    if (HasValidClockPanel()) {
      UnityEngine.Object.Destroy(ClockPanel.Panel);
    }

    ClockPanel = null;

    if (IsModEnabled.Value && Hud.m_instance) {
      ClockPanel = new(Hud.m_instance.transform);
      ClockPanel.RectTransform
          .SetAnchorMin(new(0.5f, 1f))
          .SetAnchorMax(new(0.5f, 1f))
          .SetPivot(new(0.5f, 1f))
          .SetPosition(ClockPanelPosition.Value);

      ClockPanel.Label
          .SetColor(ClockTextColor.Value)
          .SetFontSize(ClockTextFontSize.Value);

      ClockPanel.PanelDragger.OnPanelDragEnd.AddListener(static position => ClockPanelPosition.Value = position);
      ClockPanel.Panel.SetActive(Hud.m_instance.IsVisible());

      _lastGameMinute = UnknownMinute;
      _lastLocalMinute = UnknownMinute;
      _updateCoroutine = Hud.m_instance.StartCoroutine(UpdateClockTextCoroutine());
    }
  }

  // Hud.OnDestroy() takes the panel and its coroutine with it, so only the references are dropped here.
  public static void ClearClockPanel() {
    _updateCoroutine = null;
    ClockPanel = null;
  }

  public static void SetClockPanelVisible(bool visible) {
    if (HasValidClockPanel()) {
      ClockPanel.Panel.SetActive(visible);
    }
  }

  public static void SetClockTextColor(Color color) {
    if (HasValidClockPanel()) {
      ClockPanel.Label.SetColor(color);
    }
  }

  public static void SetClockTextFontSize(float fontSize) {
    if (HasValidClockPanel()) {
      ClockPanel.Label.SetFontSize(fontSize);
    }
  }

  public static void SetClockPanelPosition(Vector2 position) {
    if (HasValidClockPanel()) {
      ClockPanel.RectTransform.SetPosition(position);
    }
  }

  public static void RefreshClockText() {
    _lastGameMinute = UnknownMinute;
    _lastLocalMinute = UnknownMinute;

    UpdateClockText();
  }

  static IEnumerator UpdateClockTextCoroutine() {
    WaitForSeconds waitInterval = new(seconds: 0.25f);

    while (true) {
      UpdateClockText();
      yield return waitInterval;
    }
  }

  static void UpdateClockText() {
    // The first update runs inside Hud.Awake(), which can be before EnvMan.Awake() has set its instance.
    if (!HasValidClockPanel() || !EnvMan.s_instance) {
      return;
    }

    int gameMinute = ClockFormatter.DayFractionToMinuteOfDay(EnvMan.s_instance.GetDayFraction());
    DateTime now = DateTime.Now;
    int localMinute = (now.Hour * 60) + now.Minute;

    if (gameMinute == _lastGameMinute && localMinute == _lastLocalMinute) {
      return;
    }

    _lastGameMinute = gameMinute;
    _lastLocalMinute = localMinute;

    ClockPanel.Label.SetText(
        ClockFormatter.FormatClock(gameMinute, localMinute, TimeSource.Value, ClockFormat.Value));
  }
}
