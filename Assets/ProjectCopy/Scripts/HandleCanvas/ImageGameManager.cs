using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ImageGameManager : MonoBehaviour
{
    private static ImageGameManager _instance;
    public static ImageGameManager Instance => _instance;
    private List<ImageItemDragHandler> allItemDrag = new List<ImageItemDragHandler>();
    [SerializeField] private ItemDatabaseSO allItems;
    public LevelSO[] AllLevels;
    public int CurrentLevel;
    [Header("Cấu hình Lưới")]
    public float cellSize = 1f;
    public float distanceBetweenCell = 0;
    public Transform bagRoot;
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
        for (int i = 0; i < currentLevel.itemsToSpawnIDs.Count; i++)
        {
            CreateItem(currentLevel.itemsToSpawnIDs[i]);
        }

    }
    public void CombineItem(ImageItemDragHandler item1,ImageItemDragHandler item2)
    {
        string item1ID = item1.ID;
        string item2ID = item2.ID;
        if(allItems.GetItemByID(item1ID).mergeTargetID == item2ID)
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
        GameObject currentGameObject = new GameObject(currentItemData.itemName);
        ImageItemDragHandler currentItem = currentGameObject.AddComponent<ImageItemDragHandler>();
        // khoi tao trang thai scale va cell con
        currentItem.cellPrefab = CellPrefab;
        currentItem.smallScale = smallScale;
        currentItem.normalScale = normalScale;
        // khoi tao du lieu
        currentItem.ID = currentItemData.itemID;
        currentItem.itemData = currentItemData;
        currentItem.bagRoot = bagRoot;
        currentItem.cellSize = cellSize;
        currentItem.distanceBetweenCell = distanceBetweenCell;
        currentItem.Init(); // nguyên nội dung hàm start
        allItemDrag.Add(currentItem);
    }
    public void CheckWin()
    {
        bool isWin = true;
        foreach(ImageItemDragHandler item in allItemDrag)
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
