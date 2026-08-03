using System;
using System.Linq;

using HarmonyLib;

using TunicLocalizationRu;

using UnityEngine;
using UnityEngine.UI;

namespace TunicLocalization;

[HarmonyPatch(typeof(MixedTextBuilder), "buildFromString")]
public class BossTextAlignmentPatch
{

    private const string TextLine1 = "Line 1 - Name";
    private const string TextLine2 = "Line 2 - Glyphs";


    [HarmonyPostfix]
    public static void Postfix(MixedTextBuilder __instance)
    {
        if (__instance == null || __instance.gameObject == null) return;

        try
        {
            string componentName = __instance.gameObject.name;

            if (componentName.Equals(TextLine1, StringComparison.OrdinalIgnoreCase) || 
                componentName.Equals(TextLine2, StringComparison.OrdinalIgnoreCase))
            {
                Transform customTextTransform = __instance.transform.Find("CustomLocalizedText");
                if (customTextTransform == null) return;

                GameObject containerObj = customTextTransform.gameObject;

                RectTransform containerRect = containerObj.GetComponent<RectTransform>();
                if (containerRect == null) return;

                string parentName = "";

                if (__instance.transform.parent != null)
                {
                    if (__instance.transform.parent.gameObject != null)
                    {
                        parentName = __instance.transform.parent.gameObject.name;
                    }
                }
                
                bool isBattleMode = parentName.Equals("Boss HP Bar", StringComparison.OrdinalIgnoreCase);

                if (!isBattleMode)
                {
                    Typewriter existingTw = containerObj.GetComponent<Typewriter>();
                    if (existingTw == null)
                    {
                        Il2CppSystem.Type twType = UnhollowerRuntimeLib.Il2CppType.Of<Typewriter>();
                        Typewriter tw = containerObj.AddComponent(twType).Cast<Typewriter>();

                        if (tw != null)
                        {
                            Text textComp = containerObj.GetComponentInChildren<Text>();
                            if (textComp != null)
                            {
                                tw.StartTyping(textComp, 40f, 0.5f);
                            }
                        }
                    }
                }

                TextAnchor targetAlignment = isBattleMode ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
                containerRect.anchorMin = Vector2.zero;
                containerRect.anchorMax = Vector2.one;
                containerRect.pivot = new Vector2(0.5f, 0.5f);
                containerRect.offsetMin = Vector2.zero;
                containerRect.offsetMax = Vector2.zero;
                containerRect.anchoredPosition = Vector2.zero;

                VerticalLayoutGroup mainLayout = containerObj.GetComponent<VerticalLayoutGroup>();
                if (mainLayout != null)
                {
                    mainLayout.childAlignment = targetAlignment;
                    mainLayout.childControlWidth = true;
                    mainLayout.childForceExpandWidth = true;

                    if (isBattleMode)
                    {
                        RectOffset battlePadding = new RectOffset();
                        battlePadding.right = 50;
                        battlePadding.top = -20;

                        // Здесь переопределяется положение подписей боссов во время битвы
                        Text textComp = containerObj.GetComponentInChildren<Text>();
                        if (textComp != null)
                        {
                            if (textComp.text.Contains("спящий страж", StringComparison.OrdinalIgnoreCase))
                            {
                                battlePadding.right = 130;
                            }
                            else if (textComp.text.Contains("Учёный-вор", StringComparison.OrdinalIgnoreCase))
                            {
                                battlePadding.right = 270;
                            }
                            else if (textComp.text.Contains("машина войны", StringComparison.OrdinalIgnoreCase))
                            {
                                battlePadding.right = 190;
                            }
                            else if (textComp.text.Contains("королева", StringComparison.OrdinalIgnoreCase))
                            {
                                battlePadding.right = 200;
                            }
                        }

                        mainLayout.padding = battlePadding;
                    }
                    else
                    {
                        RectOffset announcerPadding = new RectOffset();
                        announcerPadding.top = -30;
                        mainLayout.padding = announcerPadding;
                    }
                }

                int childCount = containerObj.transform.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    Transform row = containerObj.transform.GetChild(i);
                    if (row == null) continue;

                    HorizontalLayoutGroup rowLayout = row.GetComponent<HorizontalLayoutGroup>();
                    if (rowLayout != null)
                    {
                        rowLayout.childAlignment = targetAlignment;
                        rowLayout.childControlWidth = false;
                        rowLayout.childForceExpandWidth = false;
                    }

                    Text[] texts = row.GetComponentsInChildren<Text>();
                    for (int j = 0; j < texts.Length; j++)
                    {
                        if (texts[j] != null)
                        {
                            texts[j].alignment = targetAlignment;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"[BossAnnouncer] Postfix(..) Error: {ex.Message}");
        }
    }
}
