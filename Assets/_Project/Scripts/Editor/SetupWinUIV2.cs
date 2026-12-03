using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public static class SetupWinUIV2
{
    private static Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
    private static TMP_FontAsset _fontAsset;

    [MenuItem("Tools/Setup 9:18 Win UI (v2)")]
    public static void Execute()
    {
        LoadAssets();
        BuildWinCanvas();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        Debug.Log("SetupWinUIV2 (9:18) completed successfully!");
    }

    private static void LoadAssets()
    {
        _sprites.Clear();
        string spritePath = "Assets/UI/win_spritesheet_v2.png";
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
        string key = $"win_spritesheet_v2_{index}";
        if (_sprites.TryGetValue(key, out var s)) return s;
        Debug.LogWarning($"Sprite not found: {key}");
        return null;
    }

    private static void BuildWinCanvas()
    {
        // 1. Create or get WinCanvas
        GameObject canvasGo = GameObject.Find("WinCanvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("WinCanvas");
        }

        while (canvasGo.transform.childCount > 0)
        {
            Object.DestroyImmediate(canvasGo.transform.GetChild(0).gameObject);
        }

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null) canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20; // Top-most overlay for Win screen

        // 2. Set CanvasScaler to 9:18 aspect ratio (782 x 1564)
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(782, 1564); // 9:18 aspect ratio (1:2)
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GraphicRaycaster raycaster = canvasGo.GetComponent<GraphicRaycaster>();
        if (raycaster == null) canvasGo.AddComponent<GraphicRaycaster>();

        Color darkBrown = new Color(59f / 255f, 38f / 255f, 22f / 255f);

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
        overlayImg.color = new Color(20f / 255f, 35f / 255f, 10f / 255f, 0.55f);

        // 5. Win Modal Container (Centered)
        GameObject modalGo = CreateUIObject("WinModal", canvasGo.transform);
        RectTransform modalRt = modalGo.GetComponent<RectTransform>();
        SetAnchor(modalRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        modalRt.anchoredPosition = new Vector2(0, 0);
        modalRt.sizeDelta = new Vector2(720, 1150);

        // 5.1 Sunburst Glow (v2_1: 466 x 466)
        GameObject sunburstGo = CreateUIObject("SunburstGlow", modalGo.transform);
        RectTransform sbRt = sunburstGo.GetComponent<RectTransform>();
        SetAnchor(sbRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        sbRt.anchoredPosition = new Vector2(0, 275);
        sbRt.sizeDelta = new Vector2(480, 480);
        Image sbImg = sunburstGo.AddComponent<Image>();
        sbImg.sprite = GetSprite(1);

        // 5.2 Center Big Star (v2_2: 276 x 262)
        GameObject centerStarGo = CreateUIObject("CenterStar", modalGo.transform);
        RectTransform csRt = centerStarGo.GetComponent<RectTransform>();
        SetAnchor(csRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        csRt.anchoredPosition = new Vector2(0, 275);
        csRt.sizeDelta = new Vector2(265, 252);
        Image csImg = centerStarGo.AddComponent<Image>();
        csImg.sprite = GetSprite(2);

        // 5.3 Left Star (v2_5: 170 x 162)
        GameObject leftStarGo = CreateUIObject("LeftStar", modalGo.transform);
        RectTransform lsRt = leftStarGo.GetComponent<RectTransform>();
        SetAnchor(lsRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        lsRt.anchoredPosition = new Vector2(-165, 245);
        lsRt.sizeDelta = new Vector2(150, 142);
        lsRt.localRotation = Quaternion.Euler(0, 0, 15f);
        Image lsImg = leftStarGo.AddComponent<Image>();
        lsImg.sprite = GetSprite(5);

        // 5.4 Right Star (v2_5: 170 x 162)
        GameObject rightStarGo = CreateUIObject("RightStar", modalGo.transform);
        RectTransform rsRt = rightStarGo.GetComponent<RectTransform>();
        SetAnchor(rsRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        rsRt.anchoredPosition = new Vector2(165, 245);
        rsRt.sizeDelta = new Vector2(150, 142);
        rsRt.localRotation = Quaternion.Euler(0, 0, -15f);
        Image rsImg = rightStarGo.AddComponent<Image>();
        rsImg.sprite = GetSprite(5);

        // 5.5 Sparkles (v2_15: 54 x 54)
        CreateSparkle(modalGo.transform, new Vector2(-205, 360), 48f);
        CreateSparkle(modalGo.transform, new Vector2(215, 350), 42f);
        CreateSparkle(modalGo.transform, new Vector2(0, 440), 36f);
        CreateSparkle(modalGo.transform, new Vector2(-75, 420), 24f);
        CreateSparkle(modalGo.transform, new Vector2(85, 415), 26f);

        // 5.6 Banner "HOÀN THÀNH" (v2_3: 678 x 166)
        GameObject bannerGo = CreateUIObject("VictoryBanner", modalGo.transform);
        RectTransform bannerRt = bannerGo.GetComponent<RectTransform>();
        SetAnchor(bannerRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        bannerRt.anchoredPosition = new Vector2(0, 80);
        bannerRt.sizeDelta = new Vector2(650, 160);
        Image bannerImg = bannerGo.AddComponent<Image>();
        bannerImg.sprite = GetSprite(3);

        // 5.7 Reward Section: Two capsules side by side
        // Left: Coin Capsule (v2_12: 262 x 120)
        GameObject coinCapGo = CreateUIObject("Reward_Coin", modalGo.transform);
        RectTransform ccRt = coinCapGo.GetComponent<RectTransform>();
        SetAnchor(ccRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        ccRt.anchoredPosition = new Vector2(-145, -55);
        ccRt.sizeDelta = new Vector2(255, 115);
        Image ccImg = coinCapGo.AddComponent<Image>();
        ccImg.sprite = GetSprite(12);

        GameObject coinTextGo = CreateUIObject("Amount", coinCapGo.transform);
        RectTransform ctxtRt = coinTextGo.GetComponent<RectTransform>();
        SetAnchor(ctxtRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        ctxtRt.anchoredPosition = new Vector2(-45, -2);
        ctxtRt.sizeDelta = new Vector2(120, 50);
        TextMeshProUGUI cText = coinTextGo.AddComponent<TextMeshProUGUI>();
        cText.font = _fontAsset;
        cText.text = "+50";
        cText.fontStyle = FontStyles.Bold;
        cText.fontSize = 38;
        cText.color = darkBrown;
        cText.alignment = TextAlignmentOptions.MidlineLeft;

        // Right: Star / Trophy Capsule (v2_13: 302 x 120)
        GameObject xpCapGo = CreateUIObject("Reward_Trophy", modalGo.transform);
        RectTransform xpRt = xpCapGo.GetComponent<RectTransform>();
        SetAnchor(xpRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        xpRt.anchoredPosition = new Vector2(145, -55);
        xpRt.sizeDelta = new Vector2(265, 115);
        Image xpImg = xpCapGo.AddComponent<Image>();
        xpImg.sprite = GetSprite(13);

        GameObject xpTextGo = CreateUIObject("Amount", xpCapGo.transform);
        RectTransform xptxtRt = xpTextGo.GetComponent<RectTransform>();
        SetAnchor(xptxtRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        xptxtRt.anchoredPosition = new Vector2(-45, -2);
        xptxtRt.sizeDelta = new Vector2(120, 50);
        TextMeshProUGUI xText = xpTextGo.AddComponent<TextMeshProUGUI>();
        xText.font = _fontAsset;
        xText.text = "+100";
        xText.fontStyle = FontStyles.Bold;
        xText.fontSize = 38;
        xText.color = darkBrown;
        xText.alignment = TextAlignmentOptions.MidlineLeft;

        // 5.8 Next Level Button "MÀN TIẾP THEO" (v2_6: 598 x 158)
        GameObject nextBtnGo = CreateUIObject("NextLevelButton", modalGo.transform);
        RectTransform nextRt = nextBtnGo.GetComponent<RectTransform>();
        SetAnchor(nextRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        nextRt.anchoredPosition = new Vector2(0, -215);
        nextRt.sizeDelta = new Vector2(585, 154);
        Image nextImg = nextBtnGo.AddComponent<Image>();
        nextImg.sprite = GetSprite(6);
        nextBtnGo.AddComponent<Button>();

        // 5.9 Bottom Buttons: Home & Replay (v2_8 & v2_9: 282 x 152)
        // Home Button "Trang chủ" (v2_8)
        GameObject homeBtnGo = CreateUIObject("HomeButton", modalGo.transform);
        RectTransform homeRt = homeBtnGo.GetComponent<RectTransform>();
        SetAnchor(homeRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        homeRt.anchoredPosition = new Vector2(-150, -385);
        homeRt.sizeDelta = new Vector2(265, 142);
        Image homeImg = homeBtnGo.AddComponent<Image>();
        homeImg.sprite = GetSprite(8);
        homeBtnGo.AddComponent<Button>();

        // Replay Button "Chơi lại" (v2_9)
        GameObject replayBtnGo = CreateUIObject("ReplayButton", modalGo.transform);
        RectTransform replayRt = replayBtnGo.GetComponent<RectTransform>();
        SetAnchor(replayRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        replayRt.anchoredPosition = new Vector2(150, -385);
        replayRt.sizeDelta = new Vector2(265, 142);
        Image replayImg = replayBtnGo.AddComponent<Image>();
        replayImg.sprite = GetSprite(9);
        replayBtnGo.AddComponent<Button>();
    }

    private static void CreateSparkle(Transform parent, Vector2 pos, float size)
    {
        GameObject spGo = CreateUIObject("Sparkle", parent);
        RectTransform rt = spGo.GetComponent<RectTransform>();
        SetAnchor(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        Image img = spGo.AddComponent<Image>();
        img.sprite = GetSprite(15);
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
