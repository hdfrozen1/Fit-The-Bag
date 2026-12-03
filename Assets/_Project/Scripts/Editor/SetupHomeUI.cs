using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public static class SetupHomeUI
{
    private static Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();
    private static TMP_FontAsset _fontAsset;

    [MenuItem("Tools/Rebuild Home UI")]
    public static void Execute()
    {
        LoadAssets();
        SetupCanvas();
        EditorUtility.SetDirty(Selection.activeGameObject ?? Object.FindFirstObjectByType<Canvas>()?.gameObject);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        Debug.Log("SetupHomeUI completed successfully!");
    }

    private static void LoadAssets()
    {
        _sprites.Clear();
        string spritePath = "Assets/UI/home_spritesheet.png";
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
        string key = $"home_spritesheet_{index}";
        if (_sprites.TryGetValue(key, out var s)) return s;
        Debug.LogWarning($"Sprite not found: {key}");
        return null;
    }

    private static void SetupCanvas()
    {
        // Find or create Canvas
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("Canvas");
        }

        // Clean existing UI children if any
        while (canvasGo.transform.childCount > 0)
        {
            Object.DestroyImmediate(canvasGo.transform.GetChild(0).gameObject);
        }

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null) canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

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

        // 1. Full Background
        GameObject bgGo = CreateUIObject("Background", canvasGo.transform);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        SetStretch(bgRt);
        Image bgImg = bgGo.AddComponent<Image>();
        bgImg.sprite = GetSprite(0);
        bgImg.type = Image.Type.Simple;

        // 2. Top Bar
        // 2.1 Settings Button
        GameObject settingsBtnGo = CreateUIObject("SettingsButton", canvasGo.transform);
        RectTransform settingsRt = settingsBtnGo.GetComponent<RectTransform>();
        SetAnchor(settingsRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f));
        settingsRt.anchoredPosition = new Vector2(85, -85);
        settingsRt.sizeDelta = new Vector2(95, 95);
        Image settingsImg = settingsBtnGo.AddComponent<Image>();
        settingsImg.sprite = GetSprite(12);
        settingsBtnGo.AddComponent<Button>();

        // Settings Icon (Sun/Gear)
        GameObject sunIconGo = CreateUIObject("Icon", settingsBtnGo.transform);
        RectTransform sunRt = sunIconGo.GetComponent<RectTransform>();
        SetAnchor(sunRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        sunRt.anchoredPosition = Vector2.zero;
        sunRt.sizeDelta = new Vector2(50, 54);
        Image sunImg = sunIconGo.AddComponent<Image>();
        sunImg.sprite = GetSprite(22);
        sunImg.color = darkBrown;

        // 2.2 Coin Capsule
        GameObject coinBarGo = CreateUIObject("CoinBar", canvasGo.transform);
        RectTransform coinRt = coinBarGo.GetComponent<RectTransform>();
        SetAnchor(coinRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f));
        coinRt.anchoredPosition = new Vector2(-185, -85);
        coinRt.sizeDelta = new Vector2(285, 85);
        Image coinBarImg = coinBarGo.AddComponent<Image>();
        coinBarImg.sprite = GetSprite(13);

        // Coin Icon
        GameObject coinIconGo = CreateUIObject("CoinIcon", coinBarGo.transform);
        RectTransform coinIconRt = coinIconGo.GetComponent<RectTransform>();
        SetAnchor(coinIconRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f));
        coinIconRt.anchoredPosition = new Vector2(45, 0);
        coinIconRt.sizeDelta = new Vector2(52, 52);
        Image coinIconImg = coinIconGo.AddComponent<Image>();
        coinIconImg.sprite = GetSprite(19);

        // Amount Text
        GameObject amountGo = CreateUIObject("AmountText", coinBarGo.transform);
        RectTransform amountRt = amountGo.GetComponent<RectTransform>();
        SetAnchor(amountRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f));
        amountRt.anchoredPosition = new Vector2(85, -2);
        amountRt.sizeDelta = new Vector2(110, 50);
        TextMeshProUGUI amountText = amountGo.AddComponent<TextMeshProUGUI>();
        amountText.font = _fontAsset;
        amountText.text = "320";
        amountText.fontStyle = FontStyles.Bold;
        amountText.fontSize = 36;
        amountText.color = darkBrown;
        amountText.alignment = TextAlignmentOptions.MidlineLeft;

        // Plus Button
        GameObject plusBtnGo = CreateUIObject("PlusButton", coinBarGo.transform);
        RectTransform plusRt = plusBtnGo.GetComponent<RectTransform>();
        SetAnchor(plusRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        plusRt.anchoredPosition = new Vector2(-42, 0);
        plusRt.sizeDelta = new Vector2(56, 56);
        Image plusImg = plusBtnGo.AddComponent<Image>();
        plusImg.sprite = GetSprite(18);
        plusBtnGo.AddComponent<Button>();

        GameObject plusTextGo = CreateUIObject("PlusText", plusBtnGo.transform);
        RectTransform plusTextRt = plusTextGo.GetComponent<RectTransform>();
        SetStretch(plusTextRt);
        TextMeshProUGUI plusText = plusTextGo.AddComponent<TextMeshProUGUI>();
        plusText.font = _fontAsset;
        plusText.text = "+";
        plusText.fontStyle = FontStyles.Bold;
        plusText.fontSize = 38;
        plusText.color = greenText;
        plusText.alignment = TextAlignmentOptions.Center;

        // 3. Header: Notepad & Title Banner
        // 3.1 Notepad
        GameObject notepadGo = CreateUIObject("Notepad", canvasGo.transform);
        RectTransform notepadRt = notepadGo.GetComponent<RectTransform>();
        SetAnchor(notepadRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f));
        notepadRt.anchoredPosition = new Vector2(125, -270);
        notepadRt.sizeDelta = new Vector2(175, 235);
        Image notepadImg = notepadGo.AddComponent<Image>();
        notepadImg.sprite = GetSprite(3);

        // Apple Icon on Notepad
        GameObject npAppleGo = CreateUIObject("AppleIcon", notepadGo.transform);
        RectTransform npAppleRt = npAppleGo.GetComponent<RectTransform>();
        SetAnchor(npAppleRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        npAppleRt.anchoredPosition = new Vector2(0, -60);
        npAppleRt.sizeDelta = new Vector2(58, 62);
        Image npAppleImg = npAppleGo.AddComponent<Image>();
        npAppleImg.sprite = GetSprite(14);

        // "vật phẩm" Text
        GameObject vatPhamGo = CreateUIObject("ItemLabel", notepadGo.transform);
        RectTransform vatPhamRt = vatPhamGo.GetComponent<RectTransform>();
        SetAnchor(vatPhamRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        vatPhamRt.anchoredPosition = new Vector2(0, -112);
        vatPhamRt.sizeDelta = new Vector2(150, 26);
        TextMeshProUGUI vatPhamText = vatPhamGo.AddComponent<TextMeshProUGUI>();
        vatPhamText.font = _fontAsset;
        vatPhamText.text = "vật phẩm";
        vatPhamText.fontStyle = FontStyles.Bold;
        vatPhamText.fontSize = 20;
        vatPhamText.color = darkBrown;
        vatPhamText.alignment = TextAlignmentOptions.Center;

        // "12/40" Text
        GameObject countGo = CreateUIObject("CountText", notepadGo.transform);
        RectTransform countRt = countGo.GetComponent<RectTransform>();
        SetAnchor(countRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        countRt.anchoredPosition = new Vector2(0, -140);
        countRt.sizeDelta = new Vector2(150, 28);
        TextMeshProUGUI countText = countGo.AddComponent<TextMeshProUGUI>();
        countText.font = _fontAsset;
        countText.text = "12/40";
        countText.fontStyle = FontStyles.Bold;
        countText.fontSize = 23;
        countText.color = darkBrown;
        countText.alignment = TextAlignmentOptions.Center;

        // Progress Bar
        GameObject pbBgGo = CreateUIObject("ProgressBarBg", notepadGo.transform);
        RectTransform pbBgRt = pbBgGo.GetComponent<RectTransform>();
        SetAnchor(pbBgRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        pbBgRt.anchoredPosition = new Vector2(0, -172);
        pbBgRt.sizeDelta = new Vector2(115, 16);
        Image pbBgImg = pbBgGo.AddComponent<Image>();
        pbBgImg.sprite = GetSprite(32);

        GameObject pbFillGo = CreateUIObject("ProgressBarFill", pbBgGo.transform);
        RectTransform pbFillRt = pbFillGo.GetComponent<RectTransform>();
        SetAnchor(pbFillRt, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f));
        pbFillRt.anchoredPosition = new Vector2(3, 0);
        pbFillRt.sizeDelta = new Vector2(38, 10);
        Image pbFillImg = pbFillGo.AddComponent<Image>();
        pbFillImg.sprite = GetSprite(33);

        // 3.2 Title Card
        GameObject titleCardGo = CreateUIObject("TitleCard", canvasGo.transform);
        RectTransform titleCardRt = titleCardGo.GetComponent<RectTransform>();
        SetAnchor(titleCardRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        titleCardRt.anchoredPosition = new Vector2(85, -250);
        titleCardRt.sizeDelta = new Vector2(460, 145);
        Image titleCardImg = titleCardGo.AddComponent<Image>();
        titleCardImg.sprite = GetSprite(9);

        // "Snug Pack" Text
        GameObject titleTextGo = CreateUIObject("TitleText", titleCardGo.transform);
        RectTransform titleTextRt = titleTextGo.GetComponent<RectTransform>();
        SetAnchor(titleTextRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        titleTextRt.anchoredPosition = new Vector2(0, -42);
        titleTextRt.sizeDelta = new Vector2(400, 56);
        TextMeshProUGUI titleText = titleTextGo.AddComponent<TextMeshProUGUI>();
        titleText.font = _fontAsset;
        titleText.text = "Snug Pack";
        titleText.fontStyle = FontStyles.Bold;
        titleText.fontSize = 50;
        titleText.color = darkBrown;
        titleText.alignment = TextAlignmentOptions.Center;

        // "Cozy packing puzzle" Text
        GameObject subTextGo = CreateUIObject("SubtitleText", titleCardGo.transform);
        RectTransform subTextRt = subTextGo.GetComponent<RectTransform>();
        SetAnchor(subTextRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        subTextRt.anchoredPosition = new Vector2(0, -92);
        subTextRt.sizeDelta = new Vector2(400, 30);
        TextMeshProUGUI subText = subTextGo.AddComponent<TextMeshProUGUI>();
        subText.font = _fontAsset;
        subText.text = "Cozy packing puzzle";
        subText.fontStyle = FontStyles.Bold;
        subText.fontSize = 20;
        subText.color = subtitleBrown;
        subText.alignment = TextAlignmentOptions.Center;

        // 4. Center Backpack / Suitcase
        GameObject suitcaseGo = CreateUIObject("Suitcase", canvasGo.transform);
        RectTransform suitcaseRt = suitcaseGo.GetComponent<RectTransform>();
        SetAnchor(suitcaseRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        suitcaseRt.anchoredPosition = new Vector2(0, 85);
        suitcaseRt.sizeDelta = new Vector2(585, 690);
        Image suitcaseImg = suitcaseGo.AddComponent<Image>();
        suitcaseImg.sprite = GetSprite(1);

        // Apple on top-right shoulder of suitcase
        GameObject shoulderAppleGo = CreateUIObject("ShoulderApple", suitcaseGo.transform);
        RectTransform saRt = shoulderAppleGo.GetComponent<RectTransform>();
        SetAnchor(saRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f));
        saRt.anchoredPosition = new Vector2(-28, -60);
        saRt.sizeDelta = new Vector2(80, 85);
        Image saImg = shoulderAppleGo.AddComponent<Image>();
        saImg.sprite = GetSprite(14);

        // Grid inside suitcase (4 cols x 4 rows)
        GameObject gridGo = CreateUIObject("BagGridUI", suitcaseGo.transform);
        RectTransform gridRt = gridGo.GetComponent<RectTransform>();
        SetAnchor(gridRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        gridRt.anchoredPosition = new Vector2(0, -25);
        gridRt.sizeDelta = new Vector2(430, 430);

        // 4x4 Grid layout coordinates
        // Row 0: Camera (Col 0,1), Col 2 (empty), Col 3 (empty)
        // Row 1: Col 0 (empty), Col 1 (empty), Col 2 (empty), Col 3 (Water bottle top)
        // Row 2: Sandwich (Col 0,1), Col 2 (empty), Col 3 (Water bottle bottom)
        // Row 3: Col 0 (empty), Col 1 (empty), Col 2 (Apple), Col 3 (empty)
        float cellSize = 96f;
        float spacing = 12f;
        float startX = -((4 * cellSize + 3 * spacing) / 2f) + (cellSize / 2f);
        float startY = ((4 * cellSize + 3 * spacing) / 2f) - (cellSize / 2f);

        Vector2 GetCellPos(int col, int row)
        {
            return new Vector2(startX + col * (cellSize + spacing), startY - row * (cellSize + spacing));
        }

        // Empty cells
        var emptyCoords = new List<(int c, int r)>
        {
            (2, 0), (3, 0),
            (0, 1), (1, 1), (2, 1),
            (2, 2),
            (0, 3), (1, 3), (3, 3)
        };

        foreach (var (c, r) in emptyCoords)
        {
            GameObject cell = CreateUIObject($"Cell_{c}_{r}", gridGo.transform);
            RectTransform crt = cell.GetComponent<RectTransform>();
            crt.anchoredPosition = GetCellPos(c, r);
            crt.sizeDelta = new Vector2(cellSize, cellSize);
            Image cimg = cell.AddComponent<Image>();
            cimg.sprite = GetSprite(15);
        }

        // Camera Slot (Row 0, Col 0 & 1)
        Vector2 camPos = (GetCellPos(0, 0) + GetCellPos(1, 0)) / 2f;
        GameObject camSlot = CreateUIObject("CameraSlot", gridGo.transform);
        RectTransform camSlotRt = camSlot.GetComponent<RectTransform>();
        camSlotRt.anchoredPosition = camPos;
        camSlotRt.sizeDelta = new Vector2(cellSize * 2 + spacing, cellSize);
        Image camSlotImg = camSlot.AddComponent<Image>();
        camSlotImg.sprite = GetSprite(17);

        GameObject camItem = CreateUIObject("CameraItem", camSlot.transform);
        RectTransform camItemRt = camItem.GetComponent<RectTransform>();
        camItemRt.anchoredPosition = Vector2.zero;
        camItemRt.sizeDelta = new Vector2(175, 125);
        Image camItemImg = camItem.AddComponent<Image>();
        camItemImg.sprite = GetSprite(8);

        // Water Bottle Slot (Col 3, Row 1 & 2)
        Vector2 botPos = (GetCellPos(3, 1) + GetCellPos(3, 2)) / 2f;
        GameObject botSlot = CreateUIObject("BottleSlot", gridGo.transform);
        RectTransform botSlotRt = botSlot.GetComponent<RectTransform>();
        botSlotRt.anchoredPosition = botPos;
        botSlotRt.sizeDelta = new Vector2(cellSize, cellSize * 2 + spacing);
        Image botSlotImg = botSlot.AddComponent<Image>();
        botSlotImg.sprite = GetSprite(4);

        GameObject botItem = CreateUIObject("BottleItem", botSlot.transform);
        RectTransform botItemRt = botItem.GetComponent<RectTransform>();
        botItemRt.anchoredPosition = Vector2.zero;
        botItemRt.sizeDelta = new Vector2(75, 185);
        Image botItemImg = botItem.AddComponent<Image>();
        botItemImg.sprite = GetSprite(5);

        // Sandwich Slot (Row 2, Col 0 & 1)
        Vector2 sandPos = (GetCellPos(0, 2) + GetCellPos(1, 2)) / 2f;
        GameObject sandSlot = CreateUIObject("SandwichSlot", gridGo.transform);
        RectTransform sandSlotRt = sandSlot.GetComponent<RectTransform>();
        sandSlotRt.anchoredPosition = sandPos;
        sandSlotRt.sizeDelta = new Vector2(cellSize * 2 + spacing, cellSize);
        Image sandSlotImg = sandSlot.AddComponent<Image>();
        sandSlotImg.sprite = GetSprite(17);

        GameObject sandItem = CreateUIObject("SandwichItem", sandSlot.transform);
        RectTransform sandItemRt = sandItem.GetComponent<RectTransform>();
        sandItemRt.anchoredPosition = Vector2.zero;
        sandItemRt.sizeDelta = new Vector2(175, 105);
        Image sandItemImg = sandItem.AddComponent<Image>();
        sandItemImg.sprite = GetSprite(10);

        // Apple Slot (Row 3, Col 2)
        Vector2 appPos = GetCellPos(2, 3);
        GameObject appSlot = CreateUIObject("AppleSlot", gridGo.transform);
        RectTransform appSlotRt = appSlot.GetComponent<RectTransform>();
        appSlotRt.anchoredPosition = appPos;
        appSlotRt.sizeDelta = new Vector2(cellSize, cellSize);
        Image appSlotImg = appSlot.AddComponent<Image>();
        appSlotImg.sprite = GetSprite(16);

        GameObject appItem = CreateUIObject("AppleItem", appSlot.transform);
        RectTransform appItemRt = appItem.GetComponent<RectTransform>();
        appItemRt.anchoredPosition = Vector2.zero;
        appItemRt.sizeDelta = new Vector2(75, 80);
        Image appItemImg = appItem.AddComponent<Image>();
        appItemImg.sprite = GetSprite(14);

        // 5. Items on Grass
        // Sandwich on grass (bottom-left)
        GameObject groundSand = CreateUIObject("GroundSandwich", canvasGo.transform);
        RectTransform gsRt = groundSand.GetComponent<RectTransform>();
        SetAnchor(gsRt, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0.5f, 0.5f));
        gsRt.anchoredPosition = new Vector2(120, 595);
        gsRt.sizeDelta = new Vector2(165, 95);
        gsRt.localRotation = Quaternion.Euler(0, 0, -10f);
        Image gsImg = groundSand.AddComponent<Image>();
        gsImg.sprite = GetSprite(10);

        // Water bottle on grass (bottom-right)
        GameObject groundBottle = CreateUIObject("GroundBottle", canvasGo.transform);
        RectTransform gbRt = groundBottle.GetComponent<RectTransform>();
        SetAnchor(gbRt, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0.5f, 0.5f));
        gbRt.anchoredPosition = new Vector2(-150, 595);
        gbRt.sizeDelta = new Vector2(80, 185);
        gbRt.localRotation = Quaternion.Euler(0, 0, 70f);
        Image gbImg = groundBottle.AddComponent<Image>();
        gbImg.sprite = GetSprite(5);

        // 6. Bottom Panel Area
        GameObject bottomPanelGo = CreateUIObject("BottomPanel", canvasGo.transform);
        RectTransform bpRt = bottomPanelGo.GetComponent<RectTransform>();
        SetAnchor(bpRt, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0));
        bpRt.anchoredPosition = Vector2.zero;
        bpRt.sizeDelta = new Vector2(0, 535);
        Image bpImg = bottomPanelGo.AddComponent<Image>();
        bpImg.sprite = GetSprite(2);
        bpImg.type = Image.Type.Simple;

        // 6.1 Left Slot (Apple card)
        GameObject leftSlotGo = CreateUIObject("SlotCard_Apple", bottomPanelGo.transform);
        RectTransform lsRt = leftSlotGo.GetComponent<RectTransform>();
        SetAnchor(lsRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        lsRt.anchoredPosition = new Vector2(-295, -125);
        lsRt.sizeDelta = new Vector2(110, 118);
        Image lsImg = leftSlotGo.AddComponent<Image>();
        lsImg.sprite = GetSprite(11);

        GameObject lsIcon = CreateUIObject("Icon", leftSlotGo.transform);
        RectTransform lsIconRt = lsIcon.GetComponent<RectTransform>();
        lsIconRt.anchoredPosition = Vector2.zero;
        lsIconRt.sizeDelta = new Vector2(68, 72);
        Image lsIconImg = lsIcon.AddComponent<Image>();
        lsIconImg.sprite = GetSprite(14);

        // 6.2 Center Play Button
        GameObject playBtnGo = CreateUIObject("PlayButton", bottomPanelGo.transform);
        RectTransform playRt = playBtnGo.GetComponent<RectTransform>();
        SetAnchor(playRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        playRt.anchoredPosition = new Vector2(0, -125);
        playRt.sizeDelta = new Vector2(440, 142);
        Image playImg = playBtnGo.AddComponent<Image>();
        playImg.sprite = GetSprite(6);
        playBtnGo.AddComponent<Button>();

        // Play Button Text with Arrow
        GameObject playTextGo = CreateUIObject("PlayText", playBtnGo.transform);
        RectTransform playTextRt = playTextGo.GetComponent<RectTransform>();
        SetStretch(playTextRt);
        TextMeshProUGUI playText = playTextGo.AddComponent<TextMeshProUGUI>();
        playText.font = _fontAsset;
        playText.text = "▶  Chơi";
        playText.fontStyle = FontStyles.Bold;
        playText.fontSize = 46;
        playText.color = greenText;
        playText.alignment = TextAlignmentOptions.Center;

        // 6.3 Right Slot (Bottle card)
        GameObject rightSlotGo = CreateUIObject("SlotCard_Bottle", bottomPanelGo.transform);
        RectTransform rsRt = rightSlotGo.GetComponent<RectTransform>();
        SetAnchor(rsRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        rsRt.anchoredPosition = new Vector2(295, -125);
        rsRt.sizeDelta = new Vector2(110, 118);
        Image rsImg = rightSlotGo.AddComponent<Image>();
        rsImg.sprite = GetSprite(11);

        GameObject rsIcon = CreateUIObject("Icon", rightSlotGo.transform);
        RectTransform rsIconRt = rsIcon.GetComponent<RectTransform>();
        rsIconRt.anchoredPosition = Vector2.zero;
        rsIconRt.sizeDelta = new Vector2(48, 100);
        Image rsIconImg = rsIcon.AddComponent<Image>();
        rsIconImg.sprite = GetSprite(5);

        // 6.4 Level Button (Bottom Left)
        GameObject levelBtnGo = CreateUIObject("LevelButton", bottomPanelGo.transform);
        RectTransform levelRt = levelBtnGo.GetComponent<RectTransform>();
        SetAnchor(levelRt, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f));
        levelRt.anchoredPosition = new Vector2(-165, 145);
        levelRt.sizeDelta = new Vector2(265, 150);
        Image levelImg = levelBtnGo.AddComponent<Image>();
        levelImg.sprite = GetSprite(7);
        levelBtnGo.AddComponent<Button>();

        // Flag icon
        GameObject flagGo = CreateUIObject("FlagIcon", levelBtnGo.transform);
        RectTransform flagRt = flagGo.GetComponent<RectTransform>();
        SetAnchor(flagRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        flagRt.anchoredPosition = new Vector2(-55, -2);
        flagRt.sizeDelta = new Vector2(44, 52);
        Image flagImg = flagGo.AddComponent<Image>();
        flagImg.sprite = GetSprite(20);
        flagImg.color = darkBrown;

        // "Level" Text
        GameObject levelTextGo = CreateUIObject("Label", levelBtnGo.transform);
        RectTransform levelTextRt = levelTextGo.GetComponent<RectTransform>();
        SetAnchor(levelTextRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        levelTextRt.anchoredPosition = new Vector2(30, -2);
        levelTextRt.sizeDelta = new Vector2(130, 50);
        TextMeshProUGUI levelText = levelTextGo.AddComponent<TextMeshProUGUI>();
        levelText.font = _fontAsset;
        levelText.text = "Level";
        levelText.fontStyle = FontStyles.Bold;
        levelText.fontSize = 34;
        levelText.color = darkBrown;
        levelText.alignment = TextAlignmentOptions.MidlineLeft;

        // 6.5 Shop Button (Bottom Right)
        GameObject shopBtnGo = CreateUIObject("ShopButton", bottomPanelGo.transform);
        RectTransform shopRt = shopBtnGo.GetComponent<RectTransform>();
        SetAnchor(shopRt, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f));
        shopRt.anchoredPosition = new Vector2(165, 145);
        shopRt.sizeDelta = new Vector2(265, 150);
        Image shopImg = shopBtnGo.AddComponent<Image>();
        shopImg.sprite = GetSprite(7);
        shopBtnGo.AddComponent<Button>();

        // Shop Cart icon
        GameObject cartGo = CreateUIObject("CartIcon", shopBtnGo.transform);
        RectTransform cartRt = cartGo.GetComponent<RectTransform>();
        SetAnchor(cartRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        cartRt.anchoredPosition = new Vector2(-55, -2);
        cartRt.sizeDelta = new Vector2(44, 50);
        Image cartImg = cartGo.AddComponent<Image>();
        cartImg.sprite = GetSprite(21);
        cartImg.color = darkBrown;

        // "Shop" Text
        GameObject shopTextGo = CreateUIObject("Label", shopBtnGo.transform);
        RectTransform shopTextRt = shopTextGo.GetComponent<RectTransform>();
        SetAnchor(shopTextRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        shopTextRt.anchoredPosition = new Vector2(30, -2);
        shopTextRt.sizeDelta = new Vector2(130, 50);
        TextMeshProUGUI shopText = shopTextGo.AddComponent<TextMeshProUGUI>();
        shopText.font = _fontAsset;
        shopText.text = "Shop";
        shopText.fontStyle = FontStyles.Bold;
        shopText.fontSize = 34;
        shopText.color = darkBrown;
        shopText.alignment = TextAlignmentOptions.MidlineLeft;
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
