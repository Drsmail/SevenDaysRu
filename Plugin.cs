using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Newtonsoft.Json;
using SevenDaysRu;
using UnityEngine.Localization.Tables;


namespace SevenDaysRu
{

    [BepInPlugin("com.dr_smail.sevendays.ru", "SevenDaysRu", PluginVersion.Value)]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log { get; private set; }
        public static Dictionary<string, string> Translations { get; private set; } = new Dictionary<string, string>();

        public static void SafeRun(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogError($"Ошибка в {action.Method.DeclaringType?.Name}.{action.Method.Name}: {ex}");
            }
        }

        private void Awake()
        {
            Log = Logger;

            try
            {
                string pluginDir = Path.GetDirectoryName(Info.Location);
                string jsonPath = Path.Combine(pluginDir, "ru.json");
                if (!File.Exists(jsonPath))
                {
                    Log.LogWarning($"Файл перевода {jsonPath} не найден, завершаю работу.");
                    return;
                }

                string json = File.ReadAllText(jsonPath);
                Translations = JsonConvert.DeserializeObject(json, typeof(Dictionary<string, string>)) as Dictionary<string, string>
                    ?? new Dictionary<string, string>();
                Log.LogInfo($"Загружено переводов: {Translations.Count}");

                FontPatch.Init();
                SelfInsert.Init();
                TexturePatch.Init(pluginDir);

                var harmony = new Harmony("com.dr_smail.sevendays.ru");
                harmony.PatchAll();
                Log.LogInfo("SevenDaysRu успешно загружен и патчи применены!");
            }
            catch (Exception ex)
            {
                Log.LogError($"Ошибка при инициализации SevenDaysRu: {ex}");
            }
        }

        private void Start()
        {
            SafeRun(FontPatch.EnsureCyrillicFallback);
            SelfInsert.TryAttachIfInMainMenu();
        }


        [HarmonyPatch(typeof(TableEntry), nameof(TableEntry.LocalizedValue), MethodType.Getter)]
        public static class TableEntry_LocalizedValue_Patch
        {
            public static Exception Finalizer(Exception __exception, MethodBase __originalMethod)
            {
                if (__exception != null)
                {
                    Plugin.Log.LogError($"Ошибка в патче {__originalMethod?.DeclaringType?.Name}: {__exception}");
                }
                return null;
            }
            public static void Postfix(TableEntry __instance, ref string __result)
            {
                if (__instance is not StringTableEntry)
                {
                    return;
                }

                string key = __instance.KeyId.ToString();
                if (Translations.TryGetValue(key, out string ru))
                {
                    __result = ru;
                }
            }
        }
    }
}
