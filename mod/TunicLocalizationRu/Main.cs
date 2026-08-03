using BepInEx;
using BepInEx.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using System;
using UnhollowerRuntimeLib;

namespace TunicLocalizationRu;


[BepInPlugin("dev.lekken.tuniclocalizationru", "Tunic Localization Ru", "1.0.0")]
public class Plugin : BasePlugin
{
    public static new ManualLogSource Log;

    public override void Load()
    {
        Log = BepInEx.Logging.Logger.CreateLogSource("TunicLocalizationRu");

        ClassInjector.RegisterTypeInIl2Cpp<InventoryDisplayPatch.GuardMarker>();
        ClassInjector.RegisterTypeInIl2Cpp<TextFade>();
        ClassInjector.RegisterTypeInIl2Cpp<Typewriter>();

        try
        {
            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly);
        }
        catch (Exception ex)
        {
            Log.LogError($"[Main] Load() -> Harmony.CreateAndPatchAll(typeof(Plugin).Assembly): {ex.Message}");
        }
    }
}
