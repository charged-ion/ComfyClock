namespace ComfyClock;

using System.Reflection;

using BepInEx;

using HarmonyLib;

using static PluginConfig;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class ComfyClock : BaseUnityPlugin {
  public const string PluginGuid = "chargedmolecule.valheim.comfyclock";
  public const string PluginName = "ComfyClock";
  public const string PluginVersion = "1.0.1";

  void Awake() {
    BindConfig(Config);

    Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), harmonyInstanceId: PluginGuid);
  }
}
