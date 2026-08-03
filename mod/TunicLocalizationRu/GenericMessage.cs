using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TunicLocalizationRu;


[HarmonyPatch(typeof(GenericMessage))]
public class GenericMessageLocalizationPatches
{
    private static string s_currentMessageKey = string.Empty;
    private static bool s_isBigMessage = false;
    private static Vector2 s_savedOriginalPanelRect = Vector2.zero;

    private static readonly HashSet<string> BigMessages = new(StringComparer.OrdinalIgnoreCase)
    {
        "wi% 3 kEz wE sEld #E Ar.",
        "weh Es sow nor"
    };

    private static bool CheckBigMessage(string key)
    {
        if (string.IsNullOrEmpty(key)) return false;

        s_isBigMessage = false;

        foreach (string substring in BigMessages)
        {
            if (key.Contains(substring))
            {
                s_isBigMessage = true;
                break;
            }
        }

        return s_isBigMessage;
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(GenericMessage.ShowMessage), new System.Type[] { typeof(LanguageLine) })]
    public static void ShowMessageLinePrefix(LanguageLine line)
    {
        if (line != null) s_currentMessageKey = line.text;
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(GenericMessage.ShowMessage), new System.Type[] { typeof(string) })]
    public static void ShowMessageStrPrefix(string line)
    {
        if (!string.IsNullOrEmpty(line)) s_currentMessageKey = line;
    }

    [HarmonyPostfix]
    [HarmonyPatch("beforeEnable")]
    public static void BeforeEnablePostfix(GenericMessage __instance)
    {
        if (__instance == null) return;

        try
        {
            CheckBigMessage(s_currentMessageKey);

            if (__instance.okButton != null && __instance.okButton.transform.parent != null)
            {
                GameObject buttonContainer = __instance.okButton.transform.parent.gameObject;
                LayoutElement le = buttonContainer.GetComponent<LayoutElement>();
                if (le == null)
                {
                    le = buttonContainer.AddComponent<LayoutElement>();
                }
                le.ignoreLayout = true;
            }

            Transform dialogPanel = __instance.transform;
            if (__instance.okButton != null && __instance.okButton.transform.parent != null)
            {
                dialogPanel = __instance.okButton.transform.parent.parent;
            }

            if (dialogPanel != null)
            {
                ContentSizeFitter fitter = dialogPanel.GetComponent<ContentSizeFitter>();
                if (fitter != null) fitter.enabled = false;
            }
        }
        catch (Exception ex) 
        {
            Plugin.Log.LogError($"[GenericMessage] BeforeEnablePostfix(...) Error: {ex.Message}");
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch("Update")]
    public static void UpdatePostfix(GenericMessage __instance)
    {
        if (__instance == null) return;

        try
        {
            if (!__instance.gameObject.activeInHierarchy) return;

            Transform dialogPanel = __instance.transform;
            if (__instance.okButton != null && __instance.okButton.transform.parent != null)
            {
                dialogPanel = __instance.okButton.transform.parent.parent;
            }

            if (dialogPanel == null) return;

            ContentSizeFitter fitter = dialogPanel.GetComponent<ContentSizeFitter>();
            if (fitter != null && fitter.enabled) return;

            RectTransform panelRect = dialogPanel.GetComponent<RectTransform>();
            if (panelRect != null)
            {
                panelRect.sizeDelta = s_isBigMessage ? new Vector2(800f, 600f) : new Vector2(800f, 400f);
            }

            if (__instance.okButton != null && __instance.okButton.transform.parent != null)
            {
                Transform buttonContainer = __instance.okButton.transform.parent;
                RectTransform buttonRect = buttonContainer.GetComponent<RectTransform>();

                if (buttonRect != null)
                {
                    HorizontalLayoutGroup horizLayout = buttonContainer.gameObject.GetComponent<HorizontalLayoutGroup>();
                    if (horizLayout != null) horizLayout.enabled = false;

                    VerticalLayoutGroup vertLayout = buttonContainer.gameObject.GetComponent<VerticalLayoutGroup>();
                    if (vertLayout != null) vertLayout.enabled = false;

                    buttonRect.pivot = new Vector2(0.5f, 0f);
                    buttonRect.anchorMin = new Vector2(0.5f, 0f);
                    buttonRect.anchorMax = new Vector2(0.5f, 0f);

                    buttonRect.offsetMin = new Vector2(0f, buttonRect.offsetMin.y);
                    buttonRect.offsetMax = new Vector2(0f, buttonRect.offsetMax.y);

                    float buttonRaiseOffset = 160f;
                    buttonRect.anchoredPosition = new Vector2(0f, buttonRaiseOffset);
                }
            }
        }
        catch (Exception ex) 
        {
            Plugin.Log.LogError($"[GenericMessage] UpdatePostfix(...) Error: {ex.Message}");
        }
    }
}