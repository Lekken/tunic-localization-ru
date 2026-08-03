using HarmonyLib;
using System.Text.RegularExpressions;
using UnhollowerRuntimeLib;
using UnityEngine;
using UnityEngine.UI;

namespace TunicLocalizationRu;


[HarmonyPriority(Priority.High)]
[HarmonyPatch(typeof(MixedTextBuilder), "buildFromString")]
public class MixedTextBuilderGlobalTranslationPatch
{
    private const string DialogueText = "Dialogue Text";
    private const string CustomLocalizedText = "CustomLocalizedText";

    [HarmonyPrefix]
    public static bool Prefix(MixedTextBuilder __instance, string inputString, out LocalizedAsset __state)
    {
        __state = null;

        if (__instance == null || __instance.gameObject == null) return true;

        Transform oldText = __instance.transform.Find(CustomLocalizedText);
        if (oldText != null && oldText.gameObject != null)
        {
            oldText.SetParent(null);
            UnityEngine.Object.Destroy(oldText.gameObject);
        }

        if (string.IsNullOrEmpty(inputString)) return true;
        if (__instance.gameObject.name == DialogueText) return true;
        
        // DEBUG
        Plugin.Log.LogInfo($"[MixedTextBuilder] Component: {__instance.gameObject.name}");
        Plugin.Log.LogInfo($"[MixedTextBuilder] Text: {inputString}");

        LocalizedAsset asset = TranslationRegistry.GetAsset(inputString);

        if (asset != null && asset.Pages != null && asset.Pages.Length > 0)
        {
            __state = asset;

            string previewText;
            if (asset.Pages[0] != null)
            {
                previewText = asset.Pages[0];
                Plugin.Log.LogInfo($"[MixedTextBuilder] Translate: '{previewText}'"); // DEBUG
            }

        }
        else
        {
            Plugin.Log.LogInfo($"[MixedTextBuilder] Translate: NO"); // DEBUG
        }

        return true;
    }


    [HarmonyPostfix]
    public static void Postfix(MixedTextBuilder __instance, LocalizedAsset __state)
    {
        if (__state == null || __instance == null) return;

        try
        {
            __instance.clean();
        }
        catch (System.Exception ex)
        {
            Plugin.Log.LogError($"[MixedTextBuilder] Postfix(...) -> __instance.clean() Error: {ex.Message}");
        }

        GameObject containerObj;
        try
        {
            containerObj = new UnityEngine.GameObject(CustomLocalizedText);
            containerObj.transform.SetParent(__instance.transform, false);
        }
        catch (System.Exception ex)
        {
            Plugin.Log.LogError($"[MixedTextBuilder]  Postfix(...) -> Container Error: {ex.Message}");
            return;
        }

        try
        {
            RectTransform containerRect = null;

            if (containerObj != null)
            {
                Component component = containerObj.GetComponent(Il2CppType.Of<RectTransform>());
                if (component != null)
                {
                    containerRect = component.Cast<RectTransform>();
                }
            }

            if (containerRect == null)
            {
                containerRect = containerObj.AddComponent(Il2CppType.Of<RectTransform>()).Cast<RectTransform>();
            }

            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0.5f);
            containerRect.sizeDelta = new Vector2(__state.Style.Width, __state.Style.Height);
            containerRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup mainLayout = null;

            if (containerObj != null)
            {
                Component component = containerObj.GetComponent(Il2CppType.Of<VerticalLayoutGroup>());
                if (component != null)
                {
                    mainLayout = component.Cast<VerticalLayoutGroup>();
                }
            }

            if (mainLayout == null)
            {
                mainLayout = containerObj.AddComponent(Il2CppType.Of<VerticalLayoutGroup>()).Cast<VerticalLayoutGroup>();
            }

            mainLayout.spacing = 4f;
            mainLayout.childAlignment = __state.Style.Alignment;
            mainLayout.childControlWidth = false;
            mainLayout.childControlHeight = false;
            mainLayout.childForceExpandWidth = false;
            mainLayout.childForceExpandHeight = false;
        }
        catch (System.Exception ex)
        {
            Plugin.Log.LogError($"[MixedTextBuilder] Postfix(...) -> Layout Error: {ex.Message}");
            return;
        }

        string targetText = __state.Pages[0];
        if (string.IsNullOrEmpty(targetText)) return;

        try
        {
            string[] lines = targetText.Split('\n');

            // Регулярное выражение:
            // 1. [tag] (группа "sprite")
            // 2. <color=#HEX> или <color=name> (группа "colorOpen")
            // 3. </color> (группа "colorClose")
            Regex combinedRegex = new(@"\[(?<sprite>.*?)\]|<color=(?<colorOpen>.*?)>|</color>");

            for (int l = 0; l < lines.Length; l++)
            {
                string currentLine = lines[l];

                if (string.IsNullOrEmpty(currentLine))
                {
                    GameObject spacer = new UnityEngine.GameObject($"EmptyLineSpacer_{l}");
                    spacer.transform.SetParent(containerObj.transform, false);
                    RectTransform spacerRect = spacer.AddComponent(Il2CppType.Of<RectTransform>()).Cast<RectTransform>();
                    spacerRect.sizeDelta = new Vector2(__state.Style.Width, __state.Style.FontSize);
                    continue;
                }

                GameObject rowObj = new UnityEngine.GameObject($"LineRow_{l}");
                rowObj.transform.SetParent(containerObj.transform, false);

                RectTransform rowRect = rowObj.AddComponent(Il2CppType.Of<RectTransform>()).Cast<RectTransform>();
                rowRect.sizeDelta = new Vector2(__state.Style.Width, __state.Style.FontSize * 1.3f);

                HorizontalLayoutGroup rowLayout = rowObj.AddComponent(Il2CppType.Of<HorizontalLayoutGroup>()).Cast<HorizontalLayoutGroup>();
                rowLayout.spacing = 6f;
                rowLayout.childAlignment = __state.Style.Alignment;
                rowLayout.childControlWidth = true;
                rowLayout.childControlHeight = true;
                rowLayout.childForceExpandWidth = false;
                rowLayout.childForceExpandHeight = false;

                int lastIndex = 0;
                bool isColorActive = false;
                string currentHexColor = null;

                foreach (Match match in combinedRegex.Matches(currentLine))
                {
                    string textBefore = currentLine.Substring(lastIndex, match.Index - lastIndex);
                    if (!string.IsNullOrEmpty(textBefore))
                    {
                        CreateTextChild(rowObj.transform, textBefore, __state.Style, isColorActive ? currentHexColor : null);
                    }

                    if (match.Groups["colorOpen"].Success)
                    {
                        isColorActive = true;
                        currentHexColor = match.Groups["colorOpen"].Value;
                    }
                    else if (currentLine.Substring(match.Index, match.Length) == "</color>")
                    {
                        isColorActive = false;
                        currentHexColor = null;
                    }
                    else if (match.Groups["sprite"].Success)
                    {
                        string tagName = match.Groups["sprite"].Value;
                        Sprite iconSprite = SpriteLoader.GetSprite(tagName);

                        if (iconSprite != null)
                        {
                            CreateImageChild(rowObj.transform, iconSprite, __state.Style, isColorActive ? currentHexColor : null);
                        }
                        else
                        {
                            CreateTextChild(rowObj.transform, $"[{tagName}]", __state.Style, isColorActive ? currentHexColor : null);
                        }
                    }

                    lastIndex = match.Index + match.Length;
                }

                string textAfter = currentLine.Substring(lastIndex);
                if (!string.IsNullOrEmpty(textAfter))
                {
                    CreateTextChild(rowObj.transform, textAfter, __state.Style, isColorActive ? currentHexColor : null);
                }
            }
        }
        catch (System.Exception ex)
        {
            Plugin.Log.LogError($"[MixedTextBuilder] Postfix(...) -> Regex Error: {ex.Message}");
        }
    }

    private static void CreateTextChild(Transform parent, string content, TextLayoutStyle style, string overrideHexColor = null)
    {
        GameObject textObj = new UnityEngine.GameObject("TextPart");
        textObj.transform.SetParent(parent, false);

        if (textObj.GetComponent(Il2CppType.Of<CanvasRenderer>()) == null)
        {
            textObj.AddComponent(Il2CppType.Of<CanvasRenderer>());
        }

        Text textComponent = textObj.AddComponent(Il2CppType.Of<Text>()).Cast<Text>();
        textComponent.font = FontLoader.LoadFont();
        textComponent.text = content;

        textComponent.fontStyle = style.FontStyle;
        textComponent.fontSize = style.FontSize;
        textComponent.verticalOverflow = VerticalWrapMode.Overflow;
        textComponent.horizontalOverflow = style.WrapMode;

        if (!string.IsNullOrEmpty(overrideHexColor) && ColorUtility.TryParseHtmlString(overrideHexColor, out Color parsedColor))
        {
            textComponent.color = parsedColor;
        }
        else
        {
            textComponent.color = style.FontColor;
        }

        ContentSizeFitter fitter = textObj.AddComponent(Il2CppType.Of<ContentSizeFitter>()).Cast<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private static void CreateImageChild(Transform parent, Sprite sprite, TextLayoutStyle style, string overrideHexColor = null)
    {
        GameObject imgObj = new UnityEngine.GameObject($"Icon_{sprite.name}");
        imgObj.transform.SetParent(parent, false);

        if (imgObj.GetComponent(Il2CppType.Of<CanvasRenderer>()) == null)
        {
            imgObj.AddComponent(Il2CppType.Of<CanvasRenderer>());
        }

        Image imgComponent = imgObj.AddComponent(Il2CppType.Of<Image>()).Cast<Image>();
        imgComponent.sprite = sprite;

        if (!string.IsNullOrEmpty(overrideHexColor) && ColorUtility.TryParseHtmlString(overrideHexColor, out Color parsedColor))
        {
            imgComponent.color = parsedColor;
        }
        else
        {
            imgComponent.color = Color.white;
        }

        LayoutElement layoutElement = imgObj.AddComponent(Il2CppType.Of<LayoutElement>()).Cast<LayoutElement>();
        layoutElement.preferredWidth = style.FontSize * 1.1f;
        layoutElement.preferredHeight = style.FontSize * 1.1f;
    }
}