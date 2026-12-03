using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public static class SetupSettingsUIV2
{
    private static Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
    private static TMP_FontAsset _fontAsset;

    [MenuItem("Tools/Setup 9:18 Settings UI (v2)")]
    public static void Execute()
    {
        LoadAssets();
        BuildSettingsCanvas();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        Debug.Log("SetupSettingsUIV2 (9:18) completed successfully!");
    }

    private static void LoadAssets()
    {
        _sprites.Clear();
        string spritePath = "Assets/UI/settings_spritesheet_v2.png";
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        foreach (var obj in assets)
        {
            if (obj is Sprite s)
            {
                _sprites[s.name] = s;
            }
        }
        Debug.Log($"Loaded {_sprites.Count} sprites from {spritePath}");

        _fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (_fontAsset == null)
        {
            Debug.LogWarning("LiberationSans SDF not found, trying default font.");
        }
    }

    private static Sprite GetSprite(int index)
    {
        string key = $"settings_spritesheet_v2_{index}";
        if (_sprites.TryGetValue(key, out var s)) return s;
        Debug.LogWarning($"Sprite not found: {key}");
        return null;
    }

    private static void BuildSettingsCanvas()
    {
        // 1. Create or get SettingsCanvas
        GameObject canvasGo = GameObject.Find("SettingsCanvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("SettingsCanvas");
        }

        while (canvasGo.transform.childCount > 0)
        {
            Object.DestroyImmediate(canvasGo.transform.GetChild(0).gameObject);
        }

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null) canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10; // On top of main UI Canvas

        // 2. Set CanvasScaler to 9:18 aspect ratio (782 x 1564)
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(782, 1564); // 9:18 aspect ratio (1:2)
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GraphicRaycaster raycaster = canvasGo.GetComponent<GraphicRaycaster>();
        if (raycaster == null) canvasGo.AddComponent<GraphicRaycaster>();

        Color greenText = new Color(42f / 255f, 58f / 255f, 18f / 255f);
        Color subtitleBrown = new Color(90f / 255f, 58f / 255f, 36f / 255f);

        // 3. Meadow Background (v2_0: 782 x 1562, exact 9:18 ratio)
        GameObject bgGo = CreateUIObject("Background", canvasGo.transform);
        SetStretch(bgGo.GetComponent<RectTransform>());
        Image bgImg = bgGo.AddComponent<Image>();
        bgImg.sprite = GetSprite(0);
        bgImg.type = Image.Type.Simple;

        // 4. Dark Dim Overlay
        GameObject overlayGo = CreateUIObject("DimOverlay", canvasGo.transform);
        SetStretch(overlayGo.GetComponent<RectTransform>());
        Image overlayImg = overlayGo.AddComponent<Image>();
        overlayImg.color = new Color(20f / 255f, 35f / 255f, 10f / 255f, 0.52f);

        // 5. Settings Card (v2_1: 662 x 884 with "Cài đặt" and dashed separator)
        GameObject cardGo = CreateUIObject("SettingsCard", canvasGo.transform);
        RectTransform cardRt = cardGo.GetComponent<RectTransform>();
        SetAnchor(cardRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        cardRt.anchoredPosition = new Vector2(0, 25);
        cardRt.sizeDelta = new Vector2(662, 884);
        Image cardImg = cardGo.AddComponent<Image>();
        cardImg.sprite = GetSprite(1);

        // 5.1 Close Button (X) at Top-Right (v2_11: 90 x 100)
        GameObject closeBtnGo = CreateUIObject("CloseButton", cardGo.transform);
        RectTransform closeRt = closeBtnGo.GetComponent<RectTransform>();
        SetAnchor(closeRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f));
        closeRt.anchoredPosition = new Vector2(-28, -25);
        closeRt.sizeDelta = new Vector2(86, 96);
        Image closeImg = closeBtnGo.AddComponent<Image>();
        closeImg.sprite = GetSprite(11);
        closeBtnGo.AddComponent<Button>();

        // 5.2 Setting Row 1: "Nhạc nền" (v2_5: 570 x 134)
        GameObject row1Go = CreateUIObject("Row_Music", cardGo.transform);
        RectTransform row1Rt = row1Go.GetComponent<RectTransform>();
        SetAnchor(row1Rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        row1Rt.anchoredPosition = new Vector2(0, -282);
        row1Rt.sizeDelta = new Vector2(570, 134);
        Image row1Img = row1Go.AddComponent<Image>();
        row1Img.sprite = GetSprite(5);

        // Toggle Switch ON (v2_12: Green pill, 164 x 84)
        GameObject toggle1Go = CreateUIObject("Toggle_Music", row1Go.transform);
        RectTransform t1Rt = toggle1Go.GetComponent<RectTransform>();
        SetAnchor(t1Rt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        t1Rt.anchoredPosition = new Vector2(-105, 0);
        t1Rt.sizeDelta = new Vector2(150, 75);
        Image t1Img = toggle1Go.AddComponent<Image>();
        t1Img.sprite = GetSprite(12);
        toggle1Go.AddComponent<Button>();

        // Text "BẬT"
        GameObject t1TextGo = CreateUIObject("Text_BAT", toggle1Go.transform);
        RectTransform t1tRt = t1TextGo.GetComponent<RectTransform>();
        SetAnchor(t1tRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        t1tRt.anchoredPosition = new Vector2(40, -1);
        t1tRt.sizeDelta = new Vector2(65, 40);
        TextMeshProUGUI t1Text = t1TextGo.AddComponent<TextMeshProUGUI>();
        t1Text.font = _fontAsset;
        t1Text.text = "BẬT";
        t1Text.fontStyle = FontStyles.Bold;
        t1Text.fontSize = 22;
        t1Text.color = greenText;
        t1Text.alignment = TextAlignmentOptions.Center;

        // Knob on Right (v2_14: White circle, 60 x 60)
        GameObject knob1Go = CreateUIObject("Knob", toggle1Go.transform);
        RectTransform k1Rt = knob1Go.GetComponent<RectTransform>();
        SetAnchor(k1Rt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        k1Rt.anchoredPosition = new Vector2(-36, 0);
        k1Rt.sizeDelta = new Vector2(55, 55);
        Image k1Img = knob1Go.AddComponent<Image>();
        k1Img.sprite = GetSprite(14);

        // 5.3 Setting Row 2: "Âm thanh" (v2_7: 570 x 134)
        GameObject row2Go = CreateUIObject("Row_SFX", cardGo.transform);
        RectTransform row2Rt = row2Go.GetComponent<RectTransform>();
        SetAnchor(row2Rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        row2Rt.anchoredPosition = new Vector2(0, -442);
        row2Rt.sizeDelta = new Vector2(570, 134);
        Image row2Img = row2Go.AddComponent<Image>();
        row2Img.sprite = GetSprite(7);

        // Toggle Switch OFF (v2_13: Tan pill, 164 x 84)
        GameObject toggle2Go = CreateUIObject("Toggle_SFX", row2Go.transform);
        RectTransform t2Rt = toggle2Go.GetComponent<RectTransform>();
        SetAnchor(t2Rt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        t2Rt.anchoredPosition = new Vector2(-105, 0);
        t2Rt.sizeDelta = new Vector2(150, 75);
        Image t2Img = toggle2Go.AddComponent<Image>();
        t2Img.sprite = GetSprite(13);
        toggle2Go.AddComponent<Button>();

        // Knob on Left (v2_14: White circle, 60 x 60)
        GameObject knob2Go = CreateUIObject("Knob", toggle2Go.transform);
        RectTransform k2Rt = knob2Go.GetComponent<RectTransform>();
        SetAnchor(k2Rt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        k2Rt.anchoredPosition = new Vector2(36, 0);
        k2Rt.sizeDelta = new Vector2(55, 55);
        Image k2Img = knob2Go.AddComponent<Image>();
        k2Img.sprite = GetSprite(14);

        // Text "TẮT"
        GameObject t2TextGo = CreateUIObject("Text_TAT", toggle2Go.transform);
        RectTransform t2tRt = t2TextGo.GetComponent<RectTransform>();
        SetAnchor(t2tRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        t2tRt.anchoredPosition = new Vector2(-40, -1);
        t2tRt.sizeDelta = new Vector2(65, 40);
        TextMeshProUGUI t2Text = t2TextGo.AddComponent<TextMeshProUGUI>();
        t2Text.font = _fontAsset;
        t2Text.text = "TẮT";
        t2Text.fontStyle = FontStyles.Bold;
        t2Text.fontSize = 22;
        t2Text.color = subtitleBrown;
        t2Text.alignment = TextAlignmentOptions.Center;

        // 5.4 Continue Button "▶  Tiếp tục" (v2_3: 566 x 146)
        GameObject continueBtnGo = CreateUIObject("ContinueButton", cardGo.transform);
        RectTransform contRt = continueBtnGo.GetComponent<RectTransform>();
        SetAnchor(contRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        contRt.anchoredPosition = new Vector2(0, -618);
        contRt.sizeDelta = new Vector2(566, 146);
        Image contImg = continueBtnGo.AddComponent<Image>();
        contImg.sprite = GetSprite(3);
        continueBtnGo.AddComponent<Button>();

        // 5.5 Restart Button "⟲  Chơi lại" (v2_9: 566 x 124)
        GameObject restartBtnGo = CreateUIObject("RestartButton", cardGo.transform);
        RectTransform restRt = restartBtnGo.GetComponent<RectTransform>();
        SetAnchor(restRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        restRt.anchoredPosition = new Vector2(0, -777);
        restRt.sizeDelta = new Vector2(566, 124);
        Image restImg = restartBtnGo.AddComponent<Image>();
        restImg.sprite = GetSprite(9);
        restartBtnGo.AddComponent<Button>();
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void SetAnchor(RectTransform rt, Vector2 min, Vector2 max, Vector2 pivot)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = pivot;
    }

    private static void SetStretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
