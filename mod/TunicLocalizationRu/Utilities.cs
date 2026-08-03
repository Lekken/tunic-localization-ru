using System;
using System.Collections.Generic;
using UnhollowerBaseLib;
using UnhollowerRuntimeLib;
using UnityEngine;
using UnityEngine.UI;

namespace TunicLocalizationRu;


// ============================================================================
// FontLoader
// ============================================================================

public static class FontLoader
{
    private static Font s_cachedFont = null;

    public static Font LoadFont()
    {
        if (s_cachedFont != null)
        {
            return s_cachedFont;
        }

        try
        {
            UnityEngine.Object fontResource = Resources.GetBuiltinResource(Il2CppType.Of<Font>(), "Arial.ttf");
            s_cachedFont = fontResource != null ? fontResource.Cast<Font>() : null;

            if (s_cachedFont != null)
            {
                return s_cachedFont;
            }

            Il2CppReferenceArray<UnityEngine.Object> allObjects = Resources.FindObjectsOfTypeAll(Il2CppType.Of<Font>());
            if (allObjects != null && allObjects.Length > 0)
            {
                s_cachedFont = allObjects[0].Cast<Font>();
                for (int i = 0; i < allObjects.Length; i++)
                {
                    UnityEngine.Object obj = allObjects[i];
                    if (obj == null) continue;

                    Font font = obj.Cast<Font>();
                    if (font != null && font.name == "Arial")
                    {
                        s_cachedFont = font;
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"[FontLoader] LoadFont() Error: {ex.Message}");
        }

        if (s_cachedFont == null)
        {
            Plugin.Log.LogError("[FontLoader] Font not found!");
        }

        return s_cachedFont;
    }
}

// ============================================================================
// SpriteLoader
// ============================================================================

public static class SpriteLoader
{
    private static readonly Dictionary<string, Sprite> SpriteCache = new(StringComparer.OrdinalIgnoreCase);

    public static Sprite GetSprite(string tagName)
    {
        if (string.IsNullOrEmpty(tagName)) return null;

        string realSpriteName = TagToSpriteMapping.GetSpriteName(tagName);

        if (SpriteCache.TryGetValue(realSpriteName, out Sprite cachedSprite))
        {
            return cachedSprite;
        }

        try
        {
            Il2CppReferenceArray<UnityEngine.Object> allSprites = Resources.FindObjectsOfTypeAll(Il2CppType.Of<Sprite>());

            for (int i = 0; i < allSprites.Length; i++)
            {
                UnityEngine.Object obj = allSprites[i];
                if (obj == null) continue;

                Sprite sprite = obj.Cast<Sprite>();
                if (sprite != null && !string.IsNullOrEmpty(sprite.name))
                {
                    string currentSpriteName = sprite.name.ToString();

                    if (string.Equals(currentSpriteName, realSpriteName, StringComparison.OrdinalIgnoreCase))
                    {
                        SpriteCache[realSpriteName] = sprite;
                        return sprite;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"[SpriteLoader] GetSprite(...) Error: {ex.Message}");
        }

        Plugin.Log.LogError($"[SpriteRegistry] Sprite '{realSpriteName}' not found!");
        return null;
    }
}

// ============================================================================
// Animation: Typewriter
// ============================================================================

public class Typewriter : MonoBehaviour
{
    private Text _targetTextComponent;
    private string _fullText;
    private float _currentLength;
    private float _speed = 30f;
    private float _startDelay = 0f;

    public bool IsActive { get; private set; }

    public void StartTyping(Text textComp, float typingSpeed = 30f, float delay = 0f)
    {
        if (textComp == null) return;

        _targetTextComponent = textComp;
        _fullText = _targetTextComponent.text.ToString();
        _speed = typingSpeed;
        _startDelay = delay;
        _currentLength = 0f;
        IsActive = true;
        _targetTextComponent.text = "";
    }

    public void Skip()
    {
        if (!IsActive) return;
        IsActive = false;
        if (_targetTextComponent == null) return;
        _targetTextComponent.text = _fullText;
    }

    private void Update()
    {
        if (!IsActive || _targetTextComponent == null || string.IsNullOrEmpty(_fullText)) return;

        if (_startDelay > 0f)
        {
            _startDelay -= Time.unscaledDeltaTime;
            return;
        }

        _currentLength += (Time.unscaledDeltaTime * _speed);

        if (_currentLength >= _fullText.Length)
        {
            _currentLength = _fullText.Length;
            IsActive = false;
        }

        int count = Mathf.Clamp(Mathf.FloorToInt(_currentLength), 0, _fullText.Length);
        _targetTextComponent.text = _fullText.Substring(0, count);
    }
}

// ============================================================================
// Animation: Text Fade
// ============================================================================
public class TextFade : MonoBehaviour
{
    private float _targetDelay = 0f;
    private readonly float _fadeDuration = 0.6f;

    private CanvasGroup _canvasGroup;
    private float _timer = 0f;
    private bool _isRunning = false;

    private void Awake()
    {
        Il2CppSystem.Type canvasGroupType = UnhollowerRuntimeLib.Il2CppType.Of<CanvasGroup>();
        _canvasGroup = gameObject.AddComponent(canvasGroupType).Cast<CanvasGroup>();

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }
    }

    public void StartFade(float delay)
    {
        _targetDelay = delay;
        _timer = 0f;
        _isRunning = true;

        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0f;
        }
    }

    private void Update()
    {
        if (_isRunning == false) return;
        if (_canvasGroup == null) return;

        _timer += Time.unscaledDeltaTime;

        if (_timer < _targetDelay)
        {
            _canvasGroup.alpha = 0f;
            return;
        }

        float progress = _timer - _targetDelay;
        if (progress < _fadeDuration)
        {
            _canvasGroup.alpha = progress / _fadeDuration;
        }
        else
        {
            _canvasGroup.alpha = 1f;
            _isRunning = false;
        }
    }
}