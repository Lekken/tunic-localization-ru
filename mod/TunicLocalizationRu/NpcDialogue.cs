using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace TunicLocalizationRu;


[HarmonyPatch]
public class NpcDialogue
{
    private const string LocalizedNpcText = "LocalizedNpcText";

    private static LanguageLine s_rawScriptAsset;
    private static LocalizedAsset s_currentDialogueAsset;
    private static string s_originalDialogueText;
    private static string[] s_currentPages = null;
    private static int s_currentPageIndex = 0;

    [HarmonyPatch(typeof(NPCDialogue), "beforeEnable")]
    [HarmonyPostfix]
    public static void BeforeEnable_Postfix(NPCDialogue __instance)
    {
        if (__instance == null || s_currentPages == null || s_currentDialogueAsset == null) return;

        if (__instance.dialogueTextBuilder != null)
        {
            __instance.dialogueTextBuilder.gameObject.SetActive(false);
        }

        Transform dialogPanel = __instance.transform;
        VerticalLayoutGroup verticalLayout = __instance.GetComponentInChildren<UnityEngine.UI.VerticalLayoutGroup>();

        if (verticalLayout != null)
        {
            dialogPanel = verticalLayout.transform;
        }

        Text textComponent;
        Transform customTextTransform = dialogPanel.Find(LocalizedNpcText);
        TextLayoutStyle style = s_currentDialogueAsset.Style;

        if (customTextTransform == null)
        {
            GameObject textObj = new(LocalizedNpcText);
            textObj.transform.SetParent(dialogPanel, false);

            if (textObj.GetComponent<CanvasRenderer>() == null)
            {
                textObj.AddComponent<CanvasRenderer>();
            }

            textComponent = textObj.AddComponent<Text>();
            textComponent.font = FontLoader.LoadFont();
            textComponent.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(style.Width, style.Height);
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = Vector3.one;
            customTextTransform = textObj.transform;
        }
        else
        {
            customTextTransform.gameObject.SetActive(true);
            customTextTransform.localScale = Vector3.one;
            textComponent = customTextTransform.GetComponent<Text>();

            RectTransform rect = customTextTransform.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.sizeDelta = new Vector2(style.Width, style.Height);
                rect.anchoredPosition = Vector2.zero;
            }
        }

        if (textComponent != null)
        {
            textComponent.fontStyle = style.FontStyle;
            textComponent.color = style.FontColor;
            textComponent.alignment = style.Alignment;
            textComponent.horizontalOverflow = style.WrapMode;
            textComponent.fontSize = style.FontSize;

            if (s_currentPageIndex < s_currentPages.Length)
            {
                Typewriter tw = textComponent.gameObject.GetComponent<Typewriter>();
                if (tw == null)
                {
                    Il2CppSystem.Type twType = UnhollowerRuntimeLib.Il2CppType.Of<Typewriter>();
                    tw = textComponent.gameObject.AddComponent(twType).Cast<Typewriter>();
                }

                if (tw != null)
                {
                    textComponent.text = s_currentPages[s_currentPageIndex];
                    tw.StartTyping(textComponent, 30f, 0f);
                }
            }
        }

        customTextTransform.SetSiblingIndex(0);
    }

    [HarmonyPatch(typeof(NPCDialogue), "Update")]
    [HarmonyPostfix]
    public static void Update_Postfix(NPCDialogue __instance)
    {
        if (__instance == null) return;

        if (s_currentPages == null)
        {
            if (__instance.dialogueTextBuilder != null && !__instance.dialogueTextBuilder.gameObject.activeSelf)
            {
                __instance.dialogueTextBuilder.gameObject.SetActive(true);
            }

            Transform customTextTransform = __instance.transform.Find(LocalizedNpcText);
            if (customTextTransform == null)
            {
                Component layoutGroup = __instance.GetComponentInChildren<UnityEngine.UI.VerticalLayoutGroup>();
                if (layoutGroup != null)
                {
                    customTextTransform = layoutGroup.transform.Find(LocalizedNpcText);
                }
            }

            if (customTextTransform != null && customTextTransform.gameObject.activeSelf)
            {
                customTextTransform.gameObject.SetActive(false);
            }

            return;
        }
    }

    [HarmonyPatch(typeof(NPCDialogue), "DisplayDialogue")]
    [HarmonyPrefix]
    public static void DisplayDialogue_Prefix(NPCDialogue __instance, LanguageLine script)
    {
        if (script == null || string.IsNullOrEmpty(script.text)) return;
        if (script.text == " ") return;

        Plugin.Log.LogInfo($"[NPCDialogue] Dialogue: '{script.text}'"); // DEBUG

        LocalizedAsset asset = TranslationRegistry.GetAsset(script.text);

        if (asset != null && asset.Pages != null && asset.Pages.Length > 0)
        {
            s_currentPages = asset.Pages;
            s_currentPageIndex = 0;
            s_currentDialogueAsset = asset;
            s_rawScriptAsset = script;
            s_originalDialogueText = script.text;
            script.text = " ";

            // DEBUG
            string fullDialogueText = string.Join(" | ", asset.Pages);
            Plugin.Log.LogInfo($"[NPCDialogue] Translate: '{fullDialogueText}'");

            if (__instance != null)
            {
                __instance.delimitingStrings = null;
            }
        }
        else
        {
            Plugin.Log.LogInfo($"[NPCDialogue] Translate: NO"); // DEBUG

            s_currentPages = null;
            s_currentDialogueAsset = null;
            s_rawScriptAsset = null;
        }
    }

    [HarmonyPatch(typeof(NPCDialogue), "ButtonPress")]
    [HarmonyPrefix]
    public static bool ButtonPress_Prefix(NPCDialogue __instance)
    {
        if (s_currentPages == null || __instance == null) return true;

        Transform customTextTransform = __instance.transform.Find(LocalizedNpcText);
        if (customTextTransform == null)
        {
            Component layoutGroup = __instance.GetComponentInChildren<UnityEngine.UI.VerticalLayoutGroup>();
            if (layoutGroup != null)
            {
                customTextTransform = layoutGroup.transform.Find(LocalizedNpcText);
            }
        }

        Text textComp = customTextTransform != null ? customTextTransform.GetComponent<Text>() : null;
        if (textComp == null) return true;

        Typewriter tw = textComp.gameObject.GetComponent<Typewriter>();
        if (tw == null)
        {
            Il2CppSystem.Type twType = UnhollowerRuntimeLib.Il2CppType.Of<Typewriter>();
            tw = textComp.gameObject.AddComponent(twType).Cast<Typewriter>();
        }
        else
        {
            if (tw.IsActive)
            {
                tw.Skip();
                return false;
            }
        }

        if (s_currentPageIndex < s_currentPages.Length - 1)
        {
            s_currentPageIndex++;
            textComp.text = s_currentPages[s_currentPageIndex];

            if (tw != null)
            {
                tw.StartTyping(textComp, 30f, 0f);
            }

            return false;
        }

        s_currentPages = null;

        if (customTextTransform != null)
        {
            customTextTransform.gameObject.SetActive(false);
        }

        if (s_rawScriptAsset != null && !string.IsNullOrEmpty(s_originalDialogueText))
        {
            s_rawScriptAsset.text = s_originalDialogueText;
            s_originalDialogueText = null;
            s_rawScriptAsset = null;
            s_currentDialogueAsset = null;
        }

        return true;
    }
}