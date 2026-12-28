namespace ComfyClock;

using HarmonyLib;

[HarmonyPatch(typeof(Hud))]
static class HudPatch {
  [HarmonyPostfix]
  [HarmonyPatch(nameof(Hud.Awake))]
  static void AwakePostfix() {
    ClockController.ToggleClockPanel();
  }

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Hud.SetVisible))]
  static void SetVisiblePostfix(Hud __instance) {
    ClockController.SetClockPanelVisible(__instance.IsVisible());
  }

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Hud.OnDestroy))]
  static void OnDestroyPostfix() {
    ClockController.ClearClockPanel();
  }
}
