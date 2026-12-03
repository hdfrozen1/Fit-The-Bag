using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public static class SetupHomeUIV2
{
    private static Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();

    [MenuItem("Tools/Setup 9:18 Home UI (v2)")]
    public static void Execute()
    {
        LoadAssets();
        SetupCanvas();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        Debug.Log("SetupHomeUIV2 (9:18) completed successfully!");
    }

    private static void LoadAssets()
    {
        _sprites.Clear();
        string spritePath = "Assets/UI/home_spritesheet_v2.png";
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        foreach (var obj in assets)
        {
            if (obj is Sprite s)
            {
                _sprites[s.name] = s;
            }
        }
        Debug.Log($"Loaded {_sprites.Count} sprites from {spritePath}");
    }

    private static Sprite GetSprite(int index)
    {
        string key = $"home_spritesheet_v2_{index}";
        if (_sprites.TryGetValue(key, out var s)) return s;
        Debug.LogWarning($"Sprite not found: {key}");
        return null;
    }

    private static void SetupCanvas()
    {
        // 1. Create or get Canvas
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("Canvas");
        }

        // Clean existing children
        while (canvasGo.transform.childCount > 0)
        {
            Object.DestroyImmediate(canvasGo.transform.GetChild(0).gameObject);
        }

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        if (canvas == null) canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        // 2. Set CanvasScaler to 9:18 aspect ratio (782 x 1564)
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(782, 1564); // 9:18 aspect ratio (1:2)
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GraphicRaycaster raycaster = canvasGo.GetComponent<GraphicRaycaster>();
        if (raycaster == null) canvasGo.AddComponent<GraphicRaycaster>();

        // 3. Background (v2_0: 782 x 1562, exact 9:18 ratio)
        GameObject bgGo = CreateUIObject("Background", canvasGo.transform);
        SetStretch(bgGo.GetComponent<RectTransform>());
        Image bgImg = bgGo.AddComponent<Image>();
        bgImg.sprite = GetSprite(0);
        bgImg.type = Image.Type.Simple;

        // 4. Top Bar
        // 4.1 Settings / Sun Button (v2_19)
        GameObject settingsBtnGo = CreateUIObject("SettingsButton", canvasGo.transform);
        RectTransform settingsRt = settingsBtnGo.GetComponent<RectTransform>();
        SetAnchor(settingsRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f));
        settingsRt.anchoredPosition = new Vector2(75, -75);
        settingsRt.sizeDelta = new Vector2(95, 95);
        Image settingsImg = settingsBtnGo.AddComponent<Image>();
        settingsImg.sprite = GetSprite(19);
        settingsBtnGo.AddComponent<Button>();

        // 4.2 Coin Bar (v2_20)
        GameObject coinBarGo = CreateUIObject("CoinBar", canvasGo.transform);
        RectTransform coinRt = coinBarGo.GetComponent<RectTransform>();
        SetAnchor(coinRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f));
        coinRt.anchoredPosition = new Vector2(-175, -75);
        coinRt.sizeDelta = new Vector2(285, 85);
        Image coinBarImg = coinBarGo.AddComponent<Image>();
        coinBarImg.sprite = GetSprite(20);

        // Plus Button on Coin Bar (v2_25)
        GameObject plusBtnGo = CreateUIObject("PlusButton", coinBarGo.transform);
        RectTransform plusRt = plusBtnGo.GetComponent<RectTransform>();
        SetAnchor(plusRt, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        plusRt.anchoredPosition = new Vector2(-40, 0);
        plusRt.sizeDelta = new Vector2(58, 58);
        Image plusImg = plusBtnGo.AddComponent<Image>();
        plusImg.sprite = GetSprite(25);
        plusBtnGo.AddComponent<Button>();

        // 5. Header Section
        // 5.1 Notepad (v2_3: "vật phẩm" / "12/40")
        GameObject notepadGo = CreateUIObject("Notepad", canvasGo.transform);
        RectTransform notepadRt = notepadGo.GetComponent<RectTransform>();
        SetAnchor(notepadRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0.5f, 0.5f));
        notepadRt.anchoredPosition = new Vector2(115, -235);
        notepadRt.sizeDelta = new Vector2(175, 235);
        Image notepadImg = notepadGo.AddComponent<Image>();
        notepadImg.sprite = GetSprite(3);

        // 5.2 Title Card (v2_14: "Snug Pack")
        GameObject titleCardGo = CreateUIObject("TitleCard", canvasGo.transform);
        RectTransform titleCardRt = titleCardGo.GetComponent<RectTransform>();
        SetAnchor(titleCardRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        titleCardRt.anchoredPosition = new Vector2(75, -220);
        titleCardRt.sizeDelta = new Vector2(440, 140);
        Image titleCardImg = titleCardGo.AddComponent<Image>();
        titleCardImg.sprite = GetSprite(14);

        // 6. Suitcase Area (v2_1)
        GameObject suitcaseGo = CreateUIObject("Suitcase", canvasGo.transform);
        RectTransform suitcaseRt = suitcaseGo.GetComponent<RectTransform>();
        SetAnchor(suitcaseRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        suitcaseRt.anchoredPosition = new Vector2(0, 45);
        suitcaseRt.sizeDelta = new Vector2(570, 675);
        Image suitcaseImg = suitcaseGo.AddComponent<Image>();
        suitcaseImg.sprite = GetSprite(1);

        // Shoulder Apple (v2_21)
        GameObject shoulderAppleGo = CreateUIObject("ShoulderApple", suitcaseGo.transform);
        RectTransform saRt = shoulderAppleGo.GetComponent<RectTransform>();
        SetAnchor(saRt, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0.5f, 0.5f));
        saRt.anchoredPosition = new Vector2(-25, -55);
        saRt.sizeDelta = new Vector2(75, 80);
        Image saImg = shoulderAppleGo.AddComponent<Image>();
        saImg.sprite = GetSprite(21);

        // Grid inside suitcase (4 cols x 4 rows)
        GameObject gridGo = CreateUIObject("BagGridUI", suitcaseGo.transform);
        RectTransform gridRt = gridGo.GetComponent<RectTransform>();
        SetAnchor(gridRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        gridRt.anchoredPosition = new Vector2(0, -25);
        gridRt.sizeDelta = new Vector2(420, 420);

        float cellSize = 94f;
        float spacing = 10f;
        float startX = -((4 * cellSize + 3 * spacing) / 2f) + (cellSize / 2f);
        float startY = ((4 * cellSize + 3 * spacing) / 2f) - (cellSize / 2f);

        Vector2 GetCellPos(int col, int row)
        {
            return new Vector2(startX + col * (cellSize + spacing), startY - row * (cellSize + spacing));
        }

        // Empty cells (v2_22)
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
            cimg.sprite = GetSprite(22);
        }

        // Camera Slot (Row 0, Col 0 & 1: v2_24 & v2_13)
        Vector2 camPos = (GetCellPos(0, 0) + GetCellPos(1, 0)) / 2f;
        GameObject camSlot = CreateUIObject("CameraSlot", gridGo.transform);
        RectTransform camSlotRt = camSlot.GetComponent<RectTransform>();
        camSlotRt.anchoredPosition = camPos;
        camSlotRt.sizeDelta = new Vector2(cellSize * 2 + spacing, cellSize);
        Image camSlotImg = camSlot.AddComponent<Image>();
        camSlotImg.sprite = GetSprite(24);

        GameObject camItem = CreateUIObject("CameraItem", camSlot.transform);
        RectTransform camItemRt = camItem.GetComponent<RectTransform>();
        camItemRt.anchoredPosition = Vector2.zero;
        camItemRt.sizeDelta = new Vector2(170, 120);
        Image camItemImg = camItem.AddComponent<Image>();
        camItemImg.sprite = GetSprite(13);

        // Water Bottle Slot (Col 3, Row 1 & 2: v2_5 & v2_6)
        Vector2 botPos = (GetCellPos(3, 1) + GetCellPos(3, 2)) / 2f;
        GameObject botSlot = CreateUIObject("BottleSlot", gridGo.transform);
        RectTransform botSlotRt = botSlot.GetComponent<RectTransform>();
        botSlotRt.anchoredPosition = botPos;
        botSlotRt.sizeDelta = new Vector2(cellSize, cellSize * 2 + spacing);
        Image botSlotImg = botSlot.AddComponent<Image>();
        botSlotImg.sprite = GetSprite(5);

        GameObject botItem = CreateUIObject("BottleItem", botSlot.transform);
        RectTransform botItemRt = botItem.GetComponent<RectTransform>();
        botItemRt.anchoredPosition = Vector2.zero;
        botItemRt.sizeDelta = new Vector2(72, 180);
        Image botItemImg = botItem.AddComponent<Image>();
        botItemImg.sprite = GetSprite(6);

        // Sandwich Slot (Row 2, Col 0 & 1: v2_24 & v2_16)
        Vector2 sandPos = (GetCellPos(0, 2) + GetCellPos(1, 2)) / 2f;
        GameObject sandSlot = CreateUIObject("SandwichSlot", gridGo.transform);
        RectTransform sandSlotRt = sandSlot.GetComponent<RectTransform>();
        sandSlotRt.anchoredPosition = sandPos;
        sandSlotRt.sizeDelta = new Vector2(cellSize * 2 + spacing, cellSize);
        Image sandSlotImg = sandSlot.AddComponent<Image>();
        sandSlotImg.sprite = GetSprite(24);

        GameObject sandItem = CreateUIObject("SandwichItem", sandSlot.transform);
        RectTransform sandItemRt = sandItem.GetComponent<RectTransform>();
        sandItemRt.anchoredPosition = Vector2.zero;
        sandItemRt.sizeDelta = new Vector2(170, 100);
        Image sandItemImg = sandItem.AddComponent<Image>();
        sandItemImg.sprite = GetSprite(16);

        // Apple Slot (Row 3, Col 2: v2_23 & v2_21)
        Vector2 appPos = GetCellPos(2, 3);
        GameObject appSlot = CreateUIObject("AppleSlot", gridGo.transform);
        RectTransform appSlotRt = appSlot.GetComponent<RectTransform>();
        appSlotRt.anchoredPosition = appPos;
        appSlotRt.sizeDelta = new Vector2(cellSize, cellSize);
        Image appSlotImg = appSlot.AddComponent<Image>();
        appSlotImg.sprite = GetSprite(23);

        GameObject appItem = CreateUIObject("AppleItem", appSlot.transform);
        RectTransform appItemRt = appItem.GetComponent<RectTransform>();
        appItemRt.anchoredPosition = Vector2.zero;
        appItemRt.sizeDelta = new Vector2(72, 76);
        Image appItemImg = appItem.AddComponent<Image>();
        appItemImg.sprite = GetSprite(21);

        // 7. Ground Items
        // Sandwich on grass (bottom-left: v2_16)
        GameObject groundSand = CreateUIObject("GroundSandwich", canvasGo.transform);
        RectTransform gsRt = groundSand.GetComponent<RectTransform>();
        SetAnchor(gsRt, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0.5f, 0.5f));
        gsRt.anchoredPosition = new Vector2(115, 520);
        gsRt.sizeDelta = new Vector2(160, 95);
        gsRt.localRotation = Quaternion.Euler(0, 0, -10f);
        Image gsImg = groundSand.AddComponent<Image>();
        gsImg.sprite = GetSprite(16);

        // Water bottle on grass (bottom-right: v2_6)
        GameObject groundBottle = CreateUIObject("GroundBottle", canvasGo.transform);
        RectTransform gbRt = groundBottle.GetComponent<RectTransform>();
        SetAnchor(gbRt, new Vector2(1, 0), new Vector2(1, 0), new Vector2(0.5f, 0.5f));
        gbRt.anchoredPosition = new Vector2(-145, 520);
        gbRt.sizeDelta = new Vector2(75, 175);
        gbRt.localRotation = Quaternion.Euler(0, 0, 68f);
        Image gbImg = groundBottle.AddComponent<Image>();
        gbImg.sprite = GetSprite(6);

        // 8. Bottom Panel Area (v2_2)
        GameObject bottomPanelGo = CreateUIObject("BottomPanel", canvasGo.transform);
        RectTransform bpRt = bottomPanelGo.GetComponent<RectTransform>();
        SetAnchor(bpRt, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0));
        bpRt.anchoredPosition = Vector2.zero;
        bpRt.sizeDelta = new Vector2(0, 490);
        Image bpImg = bottomPanelGo.AddComponent<Image>();
        bpImg.sprite = GetSprite(2);
        bpImg.type = Image.Type.Simple;

        // 8.1 Left Slot Card with Apple (v2_17)
        GameObject leftSlotGo = CreateUIObject("SlotCard_Apple", bottomPanelGo.transform);
        RectTransform lsRt = leftSlotGo.GetComponent<RectTransform>();
        SetAnchor(lsRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        lsRt.anchoredPosition = new Vector2(-285, -115);
        lsRt.sizeDelta = new Vector2(105, 112);
        Image lsImg = leftSlotGo.AddComponent<Image>();
        lsImg.sprite = GetSprite(17);

        // 8.2 Center Play Button (v2_7: "▶ Chơi")
        GameObject playBtnGo = CreateUIObject("PlayButton", bottomPanelGo.transform);
        RectTransform playRt = playBtnGo.GetComponent<RectTransform>();
        SetAnchor(playRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        playRt.anchoredPosition = new Vector2(0, -115);
        playRt.sizeDelta = new Vector2(430, 138);
        Image playImg = playBtnGo.AddComponent<Image>();
        playImg.sprite = GetSprite(7);
        playBtnGo.AddComponent<Button>();

        // 8.3 Right Slot Card with Bottle (v2_18)
        GameObject rightSlotGo = CreateUIObject("SlotCard_Bottle", bottomPanelGo.transform);
        RectTransform rsRt = rightSlotGo.GetComponent<RectTransform>();
        SetAnchor(rsRt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f));
        rsRt.anchoredPosition = new Vector2(285, -115);
        rsRt.sizeDelta = new Vector2(105, 112);
        Image rsImg = rightSlotGo.AddComponent<Image>();
        rsImg.sprite = GetSprite(18);

        // 8.4 Level Button (v2_11: "Level")
        GameObject levelBtnGo = CreateUIObject("LevelButton", bottomPanelGo.transform);
        RectTransform levelRt = levelBtnGo.GetComponent<RectTransform>();
        SetAnchor(levelRt, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f));
        levelRt.anchoredPosition = new Vector2(-160, 130);
        levelRt.sizeDelta = new Vector2(260, 145);
        Image levelImg = levelBtnGo.AddComponent<Image>();
        levelImg.sprite = GetSprite(11);
        levelBtnGo.AddComponent<Button>();

        // 8.5 Shop Button (v2_12: "Shop")
        GameObject shopBtnGo = CreateUIObject("ShopButton", bottomPanelGo.transform);
        RectTransform shopRt = shopBtnGo.GetComponent<RectTransform>();
        SetAnchor(shopRt, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f));
        shopRt.anchoredPosition = new Vector2(160, 130);
        shopRt.sizeDelta = new Vector2(260, 145);
        Image shopImg = shopBtnGo.AddComponent<Image>();
        shopImg.sprite = GetSprite(12);
        shopBtnGo.AddComponent<Button>();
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
