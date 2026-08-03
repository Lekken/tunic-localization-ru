using BepInEx;
using BepInEx.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnhollowerBaseLib;
using UnhollowerRuntimeLib;
using UnityEngine;
using UnityEngine.UI;

namespace TunicLocalizationRu;


[HarmonyPatch]
public class InventoryDisplayPatch
{
    public class GuardMarker(System.IntPtr handle) : MonoBehaviour(handle) { }

    [HarmonyPatch(typeof(InventoryDisplay), "updateType", [typeof(Item.ItemType), typeof(LayoutGroup), typeof(ItemIcon), typeof(bool)])]
    [HarmonyPostfix]
    public static void UpdateType_Postfix(Item.ItemType type, LayoutGroup root)
    {
        if (root == null) return;

        Transform sectionParent = root.transform.parent;
        if (sectionParent == null) return;

        int childCount = sectionParent.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = sectionParent.GetChild(i);
            if (child == null || !child.gameObject.name.Contains("glyphtext")) continue;
            if (child.gameObject.GetComponent<GuardMarker>() != null) continue;

            RectTransform rect = child.GetComponent<RectTransform>();
            if (rect == null) continue;

            switch (type)
            {
                case Item.ItemType.GEAR:
                    child.localScale = new(2.6f, 1.4f, 1.0f);
                    rect.anchoredPosition = new(rect.anchoredPosition.x, rect.anchoredPosition.y + 20f);
                    child.gameObject.AddComponent<GuardMarker>();
                    break;

                case Item.ItemType.SUPPLIES:
                    child.localScale = new(1.2f, 1.1f, 1.0f);
                    rect.anchoredPosition = new(rect.anchoredPosition.x, rect.anchoredPosition.y + 10f);
                    child.gameObject.AddComponent<GuardMarker>();
                    break;

                case Item.ItemType.EQUIPMENT:
                    child.localScale = new(1.3f, 1.1f, 1.0f);
                    rect.anchoredPosition = new(rect.anchoredPosition.x, rect.anchoredPosition.y + 10f);
                    child.gameObject.AddComponent<GuardMarker>();
                    break;

                default: // MONEY, WELL_SUPPLIES, TRINKETS, OFFERINGS, FLASK
                    break;
            }
        }
    }

    [HarmonyPatch(typeof(InventoryDisplay), "updateInventory", MethodType.Normal)]
    [HarmonyPostfix]
    public static void UpdateInventory_Postfix(InventoryDisplay __instance)
    {
        if (__instance == null) return;

        // Bits
        if (__instance.moneyQuantityText != null)
        {
            Transform bitsSectionParent = __instance.moneyQuantityText.transform.parent;
            if (bitsSectionParent != null)
            {
                Transform titleTextTransform = bitsSectionParent.Find("glyphtext - bits");
                if (titleTextTransform != null && titleTextTransform.gameObject.GetComponent<GuardMarker>() == null)
                {
                    titleTextTransform.localScale = new(1.8f, 1.1f, 1.0f);
                    RectTransform rect = titleTextTransform.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        rect.anchoredPosition = new(rect.anchoredPosition.x - 6f, rect.anchoredPosition.y + 6f);
                        titleTextTransform.gameObject.AddComponent<GuardMarker>();
                    }
                }
            }
        }

        // Cards
        if (__instance.trinketsRoot != null)
        {
            Transform parentTransform = __instance.trinketsRoot.transform.parent;
            if (parentTransform != null)
            {
                Transform titleTextTransform = parentTransform.Find("glyphtext - cards");
                if (titleTextTransform != null && titleTextTransform.gameObject.GetComponent<GuardMarker>() == null)
                {
                    titleTextTransform.localScale = new(1.3f, 1.1f, 1.0f);
                    RectTransform rect = titleTextTransform.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        rect.anchoredPosition = new(rect.anchoredPosition.x, rect.anchoredPosition.y + 6f);
                        titleTextTransform.gameObject.AddComponent<GuardMarker>();
                    }
                }
            }
        }
    }
}
