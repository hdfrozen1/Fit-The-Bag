using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public HandleSpriteScaler handleSpriteScaler;
    private static GameManager _instance;
    public static GameManager Instance => _instance;
    private List<ItemDragHandler> allItemDrag = new List<ItemDragHandler>();
    [SerializeField] private ItemDatabaseSO allItems;
    public LevelSO[] AllLevels;
    public int CurrentLevel;
    [Header("Cấu hình Lưới")]
    public float cellSize = 1f;
    public float distanceBetweenCell = 0;
    public BagGrid bagGrid;
    [Header("Trạng thái Scale")]
    public float smallScale = 0.5f; // Kích thước khi nằm ngoài túi (thu nhỏ)
    public float normalScale = 1f;  // Kích thước khi cầm lên bằng đúng ô lưới
    public GameObject CellPrefab;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }
    void Start()
    {
        LevelSO currentLevel = AllLevels[CurrentLevel];
        GenerateBag(currentLevel);

        handleSpriteScaler.localScale = allItems.GetGridBySize(currentLevel.gridSizeToSpawn).scale;
        normalScale = handleSpriteScaler.localScale;
        handleSpriteScaler.BagBgScaleX = allItems.GetGridBySize(currentLevel.gridSizeToSpawn).BagBgScaleX;
        handleSpriteScaler.BagBgScaleY = allItems.GetGridBySize(currentLevel.gridSizeToSpawn).BagBgScaleY;
        handleSpriteScaler.BagBgScaleZ = allItems.GetGridBySize(currentLevel.gridSizeToSpawn).BagBgScaleZ;

        handleSpriteScaler.PutBagGridToCenterBagBg();

        for (int i = 0; i < currentLevel.itemsToSpawnIDs.Count; i++)
        {
            CreateItem(currentLevel.itemsToSpawnIDs[i]);
        }

    }
    void GenerateBag(LevelSO currentLevel)
    {
        bagGrid.BagShape = allItems.GetGridBySize(currentLevel.gridSizeToSpawn).shapeData;
        bagGrid.cellSize = this.cellSize;
        bagGrid.distanceBetweenCell = this.distanceBetweenCell;
        bagGrid.Init();
    }
    public void CombineItem(ItemDragHandler item1, ItemDragHandler item2)
    {
        string item1ID = item1.ID;
        string item2ID = item2.ID;
        if (allItems.GetItemByID(item1ID).mergeTargetID == item2ID)
        {
            string itemResultID = allItems.GetItemByID(item1ID).resultItemID;
            CreateItem(itemResultID);
            item1.gameObject.SetActive(false);
            item2.gameObject.SetActive(false);
        }

    }
    public void CreateItem(string itemId)
    {
        ItemDefinition currentItemData = allItems.GetItemByID(itemId);
        if (currentItemData == null)
        {
            return;
        }
        GameObject currentGameObject = new GameObject(currentItemData.itemName);
        ItemDragHandler currentItem = currentGameObject.AddComponent<ItemDragHandler>();
        // khoi tao trang thai scale va cell con
        currentItem.cellPrefab = CellPrefab;
        currentItem.smallScale = smallScale;
        currentItem.normalScale = normalScale;
        // khoi tao du lieu
        currentItem.ID = currentItemData.itemID;
        currentItem.itemData = currentItemData;
        currentItem.bagRoot = bagGrid.transform;
        currentItem.cellSize = cellSize;
        currentItem.distanceBetweenCell = distanceBetweenCell;
        currentItem.Init(); // nguyên nội dung hàm start
        allItemDrag.Add(currentItem);
    }
    public void CheckWin()
    {
        bool isWin = true;
        foreach (ItemDragHandler item in allItemDrag)
        {
            if (!item.IsInTheBag)
            {
                isWin = false;
                break;
            }
        }
        if (isWin)
        {
            //show ui win
            Debug.Log("Winning");
        }
    }
}
