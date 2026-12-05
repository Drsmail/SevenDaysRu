using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
    public abstract class TMP_Asset : ScriptableObject { }

    public class TMP_FontAsset : TMP_Asset
    {
        public List<TMP_FontAsset> fallbackFontAssetTable { get; set; }
        public static TMP_FontAsset CreateFontAsset(Font font) => null;
    }

    public class TMP_Settings : ScriptableObject
    {
        public static List<TMP_FontAsset> fallbackFontAssets => null;
    }

    public enum TextAlignmentOptions
    {
        BottomRight = 1028
    }

    public abstract class TMP_Text : MaskableGraphic
    {
        public virtual string text { get; set; }
        public TMP_FontAsset font { get; set; }
        public float fontSize { get; set; }
        public TextAlignmentOptions alignment { get; set; }
        public bool enableAutoSizing { get; set; }
        public float fontSizeMin { get; set; }
        public float fontSizeMax { get; set; }
    }

    public class TextMeshProUGUI : TMP_Text { }
}
