using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SevenDaysRu
{
    public static class TexturePatch
    {
        private static string _texturesDir;

        private static readonly Dictionary<string, string> TextureMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["title_1_en1"] = "title_ru.png",
            ["config_set_EN"] = "config_ru.png",
            ["报幕格式en"] = "credits_ru.png"
        };

        private static readonly Dictionary<string, string> UiTextMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["START"] = "НАЧАТЬ",
            ["CONTINUE"] = "ПРОДОЛЖИТЬ",
            ["REWRITE"] = "ПЕРЕПИСАТЬ",
            ["LOAD"] = "ЗАГРУЗИТЬ",
            ["SAVE"] = "СОХРАНИТЬ",
            ["CONFIG"] = "НАСТРОЙКИ",
            ["GALLERY"] = "ГАЛЕРЕЯ",
            ["EXIT"] = "ВЫХОД",
            ["TITLE"] = "В МЕНЮ",
            ["BACK"] = "НАЗАД",
            ["PREV"] = "НАЗАД",
            ["NEXT"] = "ДАЛЕЕ",
            ["YES"] = "ДА",
            ["NO"] = "НЕТ",
            ["Defaults"] = "Сбросить",
            ["Windowed"] = "В окне",
            ["Full Screen"] = "Весь экран",
            ["On Click"] = "По клику",
            ["Next Voice"] = "До след.",
            ["All Text"] = "Весь текст",
            ["Read Text"] = "Прочитано"
        };

        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Texture2D> TextureCache = new Dictionary<string, Texture2D>(StringComparer.OrdinalIgnoreCase);

        public static void Init(string pluginDir)
        {
            _texturesDir = Path.Combine(pluginDir, "textures");
            SceneManager.sceneLoaded += (scene, _) =>
            {
                if (scene.name == "ClearScene")
                {
                    Plugin.SafeRun(ApplyClearSceneSpineTexture);
                }
            };
        }

        private static void ApplyClearSceneSpineTexture()
        {
            Texture2D ruAtlas = GetOrLoadTexture("guochang_ru.png");
            if (ruAtlas == null)
            {
                return;
            }

            foreach (Material mat in Resources.FindObjectsOfTypeAll<Material>())
            {
                if (mat != null && mat.mainTexture != null && mat.mainTexture.name == "guochang")
                {
                    mat.mainTexture = ruAtlas;
                    Plugin.Log?.LogInfo("[Texture] Подменён Spine-атлас guochang -> guochang_ru.png");
                }
            }
        }

        private static void ApplyOverride(OnLangaugeHanddle handler)
        {
            if (handler == null || handler.sprList == null || string.IsNullOrEmpty(_texturesDir))
            {
                return;
            }

            Image image = handler.GetComponent<Image>();
            if (image == null)
            {
                return;
            }

            Sprite enSprite = null;
            foreach (LanguageSprite item in handler.sprList)
            {
                if (item.choice == LanguageChoice.en && item.spr != null)
                {
                    enSprite = item.spr;
                    break;
                }
            }

            if (enSprite == null || enSprite.texture == null)
            {
                return;
            }

            if (!TextureMap.TryGetValue(enSprite.texture.name, out string fileName)
                && !TextureMap.TryGetValue(enSprite.name, out fileName))
            {
                return;
            }

            Sprite customSprite = GetOrLoadSprite(fileName, enSprite);
            if (customSprite == null)
            {
                return;
            }

            image.sprite = customSprite;
            image.SetNativeSize();
        }

        private static void ApplyTextOverride(OnLangaugeHanddle handler)
        {
            if (handler == null || handler.StringList == null)
            {
                return;
            }

            string enText = null;
            foreach (LanguageString item in handler.StringList)
            {
                if (item.choice == LanguageChoice.en && !string.IsNullOrEmpty(item._String))
                {
                    enText = item._String.Trim();
                    break;
                }
            }

            if (enText == null || !UiTextMap.TryGetValue(enText, out string ruText))
            {
                return;
            }

            Text uiText = handler.GetComponent<Text>();
            if (uiText != null)
            {
                uiText.text = ruText;
                uiText.resizeTextForBestFit = true;
                uiText.resizeTextMinSize = 14;
                uiText.resizeTextMaxSize = uiText.fontSize > 0 ? uiText.fontSize : 28;
            }

            TextMeshProUGUI tmpText = handler.GetComponent<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = ruText;
                tmpText.enableAutoSizing = true;
                tmpText.fontSizeMin = 14;
                tmpText.fontSizeMax = tmpText.fontSize > 0 ? tmpText.fontSize : 28;
            }
        }

        private static Texture2D GetOrLoadTexture(string fileName)
        {
            if (TextureCache.TryGetValue(fileName, out Texture2D cached) && cached != null)
            {
                return cached;
            }

            string path = Path.Combine(_texturesDir, fileName);
            if (!File.Exists(path))
            {
                Plugin.Log?.LogWarning($"[Texture] Файл не найден: {path}");
                return null;
            }

            byte[] bytes = File.ReadAllBytes(path);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(tex, bytes))
            {
                UnityEngine.Object.Destroy(tex);
                Plugin.Log?.LogError($"[Texture] Не удалось декодировать PNG: {path}");
                return null;
            }

            tex.name = Path.GetFileNameWithoutExtension(fileName);
            tex.wrapMode = TextureWrapMode.Clamp;
            UnityEngine.Object.DontDestroyOnLoad(tex);

            TextureCache[fileName] = tex;
            Plugin.Log?.LogInfo($"[Texture] Загружена текстура: {fileName} ({tex.width}x{tex.height})");
            return tex;
        }

        private static Sprite GetOrLoadSprite(string fileName, Sprite original)
        {
            if (SpriteCache.TryGetValue(fileName, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Texture2D tex = GetOrLoadTexture(fileName);
            if (tex == null)
            {
                return null;
            }

            Vector2 pivot = original.rect.width > 0 && original.rect.height > 0
                ? new Vector2(original.pivot.x / original.rect.width, original.pivot.y / original.rect.height)
                : new Vector2(0.5f, 0.5f);

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, original.pixelsPerUnit);
            sprite.name = tex.name;

            UnityEngine.Object.DontDestroyOnLoad(sprite);

            SpriteCache[fileName] = sprite;
            return sprite;
        }

        [HarmonyPatch(typeof(OnLangaugeHanddle), nameof(OnLangaugeHanddle.OnChangeLangaugeHanddle))]
        public static class OnLangaugeHanddle_OnChangeLangaugeHanddle_Patch
        {
            public static void Postfix(OnLangaugeHanddle __instance)
            {
                Plugin.SafeRun(() =>
                {
                    ApplyOverride(__instance);
                    ApplyTextOverride(__instance);
                });
            }
        }
    }
}
