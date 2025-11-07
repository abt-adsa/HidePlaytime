using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace HidePlaytime
{
    [BepInPlugin("com.abt-adsa.hideplaytime", "Hide Playtime", "1.0.0")]
    [BepInProcess("Hollow Knight Silksong.exe")]
    public class HidePlaytimePlugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Logger.LogInfo("Hide Playtime mod has been loaded.");
            var harmony = new Harmony("com.yourname.hideplaytime");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(SaveSlotButton), "PresentSaveSlot")]
    public class SaveSlotButton_PresentSaveSlot_Patch
    {
        public static void Postfix(SaveSlotButton __instance)
        {
            if (__instance != null && __instance.playTimeText != null)
            {
                __instance.playTimeText.gameObject.SetActive(false);
            }
        }
    }
}
