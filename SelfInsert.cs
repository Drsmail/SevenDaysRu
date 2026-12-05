using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SevenDaysRu
{
    public static class SelfInsert
    {
        private const string MainMenuScene = "StartScene";
        private const string OverlayName = "SevenDaysRu_CreditCanvas";

        public static void Init()
        {
            SceneManager.sceneLoaded += (scene, _) =>
            {
                if (scene.name == MainMenuScene)
                {
                    Plugin.SafeRun(CreateCreditLabel);
                }
            };
        }

        public static void TryAttachIfInMainMenu()
        {
            if (SceneManager.GetActiveScene().name == MainMenuScene)
            {
                Plugin.SafeRun(CreateCreditLabel);
            }
        }

        private static void CreateCreditLabel()
        {
            if (GameObject.Find(OverlayName) != null)
            {
                return;
            }

            // 1. Создаём собственный Canvas (без DontDestroyOnLoad — сам удалится при выходе из меню)
            var canvasObj = new GameObject(OverlayName);
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            // 2. Создаём дочерний объект с текстом (Label)
            var labelObj = new GameObject("CreditLabel");
            labelObj.transform.SetParent(canvasObj.transform, false);

            var label = labelObj.AddComponent<TextMeshProUGUI>();
            label.text = $"Русификатор v{PluginVersion.Value} · Dr_smail";
            label.fontSize = 22f;
            label.color = new Color(1f, 1f, 1f, 0.7f);
            label.alignment = TextAlignmentOptions.BottomRight;
            label.raycastTarget = false; // клики мыши проходят сквозь текст

            if (FontPatch.CyrillicFallback != null)
            {
                label.font = FontPatch.CyrillicFallback;
            }

            // 3. Привязываем к правому нижнему углу с отступом 24px от края
            RectTransform rect = label.rectTransform;
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.sizeDelta = new Vector2(500f, 40f);
            rect.anchoredPosition = new Vector2(-24f, 18f);
        }
    }
}
