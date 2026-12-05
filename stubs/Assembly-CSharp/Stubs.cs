using UnityEngine;

public enum LanguageChoice
{
    zh = 0,
    en = 1,
    ja = 2,
    vi = 3,
    pt = 4,
    es = 5
}

public struct LanguageSprite
{
    public LanguageChoice choice;
    public Sprite spr;
}

public struct LanguageString
{
    public LanguageChoice choice;
    public string _String;
}

public class OnLangaugeHanddle : MonoBehaviour
{
    public LanguageSprite[] sprList;
    public LanguageString[] StringList;

    public void OnChangeLangaugeHanddle() { }
}
