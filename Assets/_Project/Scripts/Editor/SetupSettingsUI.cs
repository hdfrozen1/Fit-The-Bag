using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public static class SetupSettingsUI
{
    private static Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
    private static TMP_FontAsset _fontAsset;

    [MenuItem("Tools/Rebuild Settings UI")]
    public static void Execute()
    {
        LoadAssets();
        BuildSettingsCanvas();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        Debug.Log("SetupSettingsUI completed successfully!");
    }

    private static void LoadAssets()
    {
        _sprites.Clear();
        string spritePath = "Assets/UI/settings_spritesheet.png";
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
        string key = $"settings_spritesheet_{index}";
        if (_sprites.TryGetValue(key, out var s)) return s;
        Debug.LogWarning($"Sprite not found: {key}");
        return null;
    }

    private static void BuildSettingsCanvas()
    {
        // 1. Create or clear SettingsCanvas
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

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(782, 1690);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GraphicRaycaster raycaster = canvasGo.GetComponent<GraphicRaycaster>();
        if (raycaster == null) canvasGo.AddComponent<GraphicRaycaster>();

        Color darkBrown = new Color(59f / 255f, 38f / 255f, 22f / 255f);
        Color subtitleBrown = new Color(90f / 255f, 58f / 255f, 36f / 255f);
        Color greenText = new Color(42f / 255f, 58f / 255f, 18f / 255f);

        // 2. Background and Dim Overlay
        // Dimmed meadow background
        GameObject bgGo = CreateUIObject("Background", canvasGo.transform);
        SetStretch(bgGo.GetComponent<RectTransform>());
        Image bgImg = bgGo.AddComponent<Image>();
        bgImg.sprite = GetSprite(0);
        bgImg.type = Image.Type.Simple;

        // Dark dim overlay
        GameObject overlayGo = CreateUIObject("DimOverlay", canvasGo.transform);
        SetStretch(overlayGo.GetComponent<RectTransform>());
        Image overlayImg = overlayGo.AddComponent<Image>();
        overlayImg.color = new Color(20f / 255f, 35f / 255f, 10f / 255f, 0.52f);

        // 3. Settings Card (Modal Window)
        GameObject cardGo = CreateUIObject("SettingsCard", canvasGo.transform);
        RectTransform cardRt = cardGo.GetComponent<RectTransform>();
        SetAnchor(cardRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        cardRt.anchoredPosition = new Vector2(0, 32);
        cardRt.sizeDelta = new Vector2(662, 836);
        Image cardImg = cardGo.AddComponent<Image>();
        cardImg.sprite = GetSprite(1);

        // 3.1 Close Button (X) at Top-Right
        GameObject closeBtnGo = CreateUIObject("CloseButton", cardGo.transform);
        RectTransform closeRt = closeBtnGo.GetComponent<RectTransform>();
        SetAnchor(closeRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f));
        closeRt.anchoredPosition = new Vector2(-28, -25);
        closeRt.sizeDelta = new Vector2(86, 96);
        Image closeImg = closeBtnGo.AddComponent<Image>();
        closeImg.sprite = GetSprite(5);
        closeBtnGo.AddComponent<Button>();

        GameObject closeIconGo = CreateUIObject("Icon_X", closeBtnGo.transform);
        RectTransform closeIconRt = closeIconGo.GetComponent<RectTransform>();
        SetAnchor(closeIconRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        closeIconRt.anchoredPosition = new Vector2(0, 2);
        closeIconRt.sizeDelta = new Vector2(28, 28);
        Image closeIconImg = closeIconGo.AddComponent<Image>();
        closeIconImg.sprite = GetSprite(15);
        closeIconImg.color = darkBrown;

        // 3.2 Title "Cài đặt"
        GameObject titleGo = CreateUIObject("TitleText", cardGo.transform);
        RectTransform titleRt = titleGo.GetComponent<RectTransform>();
        SetAnchor(titleRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        titleRt.anchoredPosition = new Vector2(0, -110);
        titleRt.sizeDelta = new Vector2(400, 70);
        TextMeshProUGUI titleText = titleGo.AddComponent<TextMeshProUGUI>();
        titleText.font = _fontAsset;
        titleText.text = "Cài đặt";
        titleText.fontStyle = FontStyles.Bold;
        titleText.fontSize = 58;
        titleText.color = darkBrown;
        titleText.alignment = TextAlignmentOptions.Center;

        // 3.3 Dashed Line under Title
        GameObject dashGo = CreateUIObject("DashedSeparator", cardGo.transform);
        RectTransform dashRt = dashGo.GetComponent<RectTransform>();
        SetAnchor(dashRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        dashRt.anchoredPosition = new Vector2(0, -170);
        dashRt.sizeDelta = new Vector2(560, 8);
        Image dashImg = dashGo.AddComponent<Image>();
        dashImg.sprite = GetSprite(16);
        dashImg.type = Image.Type.Tiled;

        // 3.4 Setting Row 1: "Nhạc nền" (Music)
        GameObject row1Go = CreateUIObject("Row_Music", cardGo.transform);
        RectTransform row1Rt = row1Go.GetComponent<RectTransform>();
        SetAnchor(row1Rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        row1Rt.anchoredPosition = new Vector2(0, -285);
        row1Rt.sizeDelta = new Vector2(560, 128);
        Image row1Img = row1Go.AddComponent<Image>();
        row1Img.sprite = GetSprite(3);

        // Music Circle Icon
        GameObject musicCircleGo = CreateUIObject("MusicCircle", row1Go.transform);
        RectTransform mcRt = musicCircleGo.GetComponent<RectTransform>();
        SetAnchor(mcRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        mcRt.anchoredPosition = new Vector2(65, 0);
        mcRt.sizeDelta = new Vector2(80, 80);
        Image mcImg = musicCircleGo.AddComponent<Image>();
        mcImg.sprite = GetSprite(6);

        GameObject musicNoteGo = CreateUIObject("MusicNote", musicCircleGo.transform);
        RectTransform mnRt = musicNoteGo.GetComponent<RectTransform>();
        SetAnchor(mnRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        mnRt.anchoredPosition = Vector2.zero;
        mnRt.sizeDelta = new Vector2(36, 37);
        Image mnImg = musicNoteGo.AddComponent<Image>();
        mnImg.sprite = GetSprite(12);
        mnImg.color = darkBrown;

        // Music Label
        GameObject musicLabelGo = CreateUIObject("Label", row1Go.transform);
        RectTransform mlRt = musicLabelGo.GetComponent<RectTransform>();
        SetAnchor(mlRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        mlRt.anchoredPosition = new Vector2(135, -2);
        mlRt.sizeDelta = new Vector2(230, 50);
        TextMeshProUGUI mlText = musicLabelGo.AddComponent<TextMeshProUGUI>();
        mlText.font = _fontAsset;
        mlText.text = "Nhạc nền";
        mlText.fontStyle = FontStyles.Bold;
        mlText.fontSize = 36;
        mlText.color = darkBrown;
        mlText.alignment = TextAlignmentOptions.MidlineLeft;

        // Toggle Switch ON
        GameObject toggle1Go = CreateUIObject("Toggle_Music", row1Go.transform);
        RectTransform t1Rt = toggle1Go.GetComponent<RectTransform>();
        SetAnchor(t1Rt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        t1Rt.anchoredPosition = new Vector2(-105, 0);
        t1Rt.sizeDelta = new Vector2(150, 75);
        Image t1Img = toggle1Go.AddComponent<Image>();
        t1Img.sprite = GetSprite(8); // Green pill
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

        // Knob on Right
        GameObject knob1Go = CreateUIObject("Knob", toggle1Go.transform);
        RectTransform k1Rt = knob1Go.GetComponent<RectTransform>();
        SetAnchor(k1Rt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        k1Rt.anchoredPosition = new Vector2(-36, 0);
        k1Rt.sizeDelta = new Vector2(55, 55);
        Image k1Img = knob1Go.AddComponent<Image>();
        k1Img.sprite = GetSprite(10);

        // 3.5 Setting Row 2: "Âm thanh" (SFX)
        GameObject row2Go = CreateUIObject("Row_SFX", cardGo.transform);
        RectTransform row2Rt = row2Go.GetComponent<RectTransform>();
        SetAnchor(row2Rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        row2Rt.anchoredPosition = new Vector2(0, -435);
        row2Rt.sizeDelta = new Vector2(560, 128);
        Image row2Img = row2Go.AddComponent<Image>();
        row2Img.sprite = GetSprite(3);

        // Sound Circle Icon
        GameObject soundCircleGo = CreateUIObject("SoundCircle", row2Go.transform);
        RectTransform scRt = soundCircleGo.GetComponent<RectTransform>();
        SetAnchor(scRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        scRt.anchoredPosition = new Vector2(65, 0);
        scRt.sizeDelta = new Vector2(80, 80);
        Image scImg = soundCircleGo.AddComponent<Image>();
        scImg.sprite = GetSprite(7);

        GameObject speakerGo = CreateUIObject("SpeakerIcon", soundCircleGo.transform);
        RectTransform spkRt = speakerGo.GetComponent<RectTransform>();
        SetAnchor(spkRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        spkRt.anchoredPosition = Vector2.zero;
        spkRt.sizeDelta = new Vector2(34, 34);
        Image spkImg = speakerGo.AddComponent<Image>();
        spkImg.sprite = GetSprite(13);
        spkImg.color = darkBrown;

        // Sound Label
        GameObject soundLabelGo = CreateUIObject("Label", row2Go.transform);
        RectTransform slRt = soundLabelGo.GetComponent<RectTransform>();
        SetAnchor(slRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        slRt.anchoredPosition = new Vector2(135, -2);
        slRt.sizeDelta = new Vector2(230, 50);
        TextMeshProUGUI slText = soundLabelGo.AddComponent<TextMeshProUGUI>();
        slText.font = _fontAsset;
        slText.text = "Âm thanh";
        slText.fontStyle = FontStyles.Bold;
        slText.fontSize = 36;
        slText.color = darkBrown;
        slText.alignment = TextAlignmentOptions.MidlineLeft;

        // Toggle Switch OFF
        GameObject toggle2Go = CreateUIObject("Toggle_SFX", row2Go.transform);
        RectTransform t2Rt = toggle2Go.GetComponent<RectTransform>();
        SetAnchor(t2Rt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        t2Rt.anchoredPosition = new Vector2(-105, 0);
        t2Rt.sizeDelta = new Vector2(150, 75);
        Image t2Img = toggle2Go.AddComponent<Image>();
        t2Img.sprite = GetSprite(9); // Tan/grey pill
        toggle2Go.AddComponent<Button>();

        // Knob on Left
        GameObject knob2Go = CreateUIObject("Knob", toggle2Go.transform);
        RectTransform k2Rt = knob2Go.GetComponent<RectTransform>();
        SetAnchor(k2Rt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        k2Rt.anchoredPosition = new Vector2(36, 0);
        k2Rt.sizeDelta = new Vector2(55, 55);
        Image k2Img = knob2Go.AddComponent<Image>();
        k2Img.sprite = GetSprite(10);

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

        // 3.6 Continue Button "Tiếp tục"
        GameObject continueBtnGo = CreateUIObject("ContinueButton", cardGo.transform);
        RectTransform contRt = continueBtnGo.GetComponent<RectTransform>();
        SetAnchor(contRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        contRt.anchoredPosition = new Vector2(0, -605);
        contRt.sizeDelta = new Vector2(560, 134);
        Image contImg = continueBtnGo.AddComponent<Image>();
        contImg.sprite = GetSprite(2); // Green pill
        continueBtnGo.AddComponent<Button>();

        // Icon Play Arrow + Text "Tiếp tục"
        GameObject contContentGo = CreateUIObject("Content", continueBtnGo.transform);
        RectTransform contContentRt = contContentGo.GetComponent<RectTransform>();
        SetAnchor(contContentRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        contContentRt.anchoredPosition = Vector2.zero;
        contContentRt.sizeDelta = new Vector2(320, 70);

        GameObject playArrowGo = CreateUIObject("PlayArrow", contContentGo.transform);
        RectTransform paRt = playArrowGo.GetComponent<RectTransform>();
        SetAnchor(paRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        paRt.anchoredPosition = new Vector2(20, 0);
        paRt.sizeDelta = new Vector2(40, 48);
        Image paImg = playArrowGo.AddComponent<Image>();
        paImg.sprite = GetSprite(11);
        paImg.color = greenText;

        GameObject contTextGo = CreateUIObject("Text", contContentGo.transform);
        RectTransform ctRt = contTextGo.GetComponent<RectTransform>();
        SetAnchor(ctRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        ctRt.anchoredPosition = new Vector2(-10, -2);
        ctRt.sizeDelta = new Vector2(250, 60);
        TextMeshProUGUI ctText = contTextGo.AddComponent<TextMeshProUGUI>();
        ctText.font = _fontAsset;
        ctText.text = "Tiếp tục";
        ctText.fontStyle = FontStyles.Bold;
        ctText.fontSize = 48;
        ctText.color = greenText;
        ctText.alignment = TextAlignmentOptions.MidlineLeft;

        // 3.7 Restart Button "Chơi lại"
        GameObject restartBtnGo = CreateUIObject("RestartButton", cardGo.transform);
        RectTransform restRt = restartBtnGo.GetComponent<RectTransform>();
        SetAnchor(restRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        restRt.anchoredPosition = new Vector2(0, -750);
        restRt.sizeDelta = new Vector2(560, 114);
        Image restImg = restartBtnGo.AddComponent<Image>();
        restImg.sprite = GetSprite(4); // Cream button
        restartBtnGo.AddComponent<Button>();

        // Replay Icon + Text "Chơi lại"
        GameObject restContentGo = CreateUIObject("Content", restartBtnGo.transform);
        RectTransform restContentRt = restContentGo.GetComponent<RectTransform>();
        SetAnchor(restContentRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        restContentRt.anchoredPosition = new Vector2(0, -2);
        restContentRt.sizeDelta = new Vector2(280, 60);

        GameObject replayIconGo = CreateUIObject("ReplayIcon", restContentGo.transform);
        RectTransform riRt = replayIconGo.GetComponent<RectTransform>();
        SetAnchor(riRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        riRt.anchoredPosition = new Vector2(20, 0);
        riRt.sizeDelta = new Vector2(38, 37);
        Image riImg = replayIconGo.AddComponent<Image>();
        riImg.sprite = GetSprite(14);
        riImg.color = darkBrown;

        GameObject restTextGo = CreateUIObject("Text", restContentGo.transform);
        RectTransform rtRt = restTextGo.GetComponent<RectTransform>();
        SetAnchor(rtRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        rtRt.anchoredPosition = new Vector2(-10, -2);
        rtRt.sizeDelta = new Vector2(210, 50);
        TextMeshProUGUI rtText = restTextGo.AddComponent<TextMeshProUGUI>();
        rtText.font = _fontAsset;
        rtText.text = "Chơi lại";
        rtText.fontStyle = FontStyles.Bold;
        rtText.fontSize = 38;
        rtText.color = darkBrown;
        rtText.alignment = TextAlignmentOptions.MidlineLeft;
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
