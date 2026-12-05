using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SevenDaysRu
{
    public static class FontPatch
    {
        public static TMP_FontAsset CyrillicFallback { get; private set; }

        public static void Init()
        {
            SceneManager.sceneLoaded += (_, _) => Plugin.SafeRun(EnsureCyrillicFallback);
        }

        public static void EnsureCyrillicFallback()
        {
            if (CyrillicFallback == null)
            {
                Font sourceFont = FindSourceFont();
                if (sourceFont == null)
                {
                    return;
                }

                CyrillicFallback = TMP_FontAsset.CreateFontAsset(sourceFont);
                CyrillicFallback.name = $"{sourceFont.name} (SevenDaysRu Fallback)";
                UnityEngine.Object.DontDestroyOnLoad(CyrillicFallback);
                Plugin.Log.LogInfo($"[Font] Создан кириллический fallback-шрифт из: {sourceFont.name}");
            }

            // 1. Общий запасной шрифт для всего TextMeshPro
            if (TMP_Settings.fallbackFontAssets != null && !TMP_Settings.fallbackFontAssets.Contains(CyrillicFallback))
            {
                TMP_Settings.fallbackFontAssets.Insert(0, CyrillicFallback);
            }

            // 2. Запасной шрифт на каждом шрифте сцены (перед сломанным jiangcheng400W)
            foreach (TMP_FontAsset fontAsset in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (fontAsset == null || fontAsset == CyrillicFallback)
                {
                    continue;
                }

                fontAsset.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
                if (!fontAsset.fallbackFontAssetTable.Contains(CyrillicFallback))
                {
                    fontAsset.fallbackFontAssetTable.Insert(0, CyrillicFallback);
                }
            }
        }

        private static Font FindSourceFont()
        {
            Font[] loadedFonts = Resources.FindObjectsOfTypeAll<Font>();
            return loadedFonts.FirstOrDefault(f => f != null && f.name.Contains("ResourceHanRoundedCN-Bold"))
                ?? loadedFonts.FirstOrDefault(f => f != null);
        }
    }
}
