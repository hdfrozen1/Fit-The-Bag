using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabaseSO", menuName = "Scriptable Objects/ItemDatabaseSO")]
public class ItemDatabaseSO : ScriptableObject
{
    public List<ItemDefinition> allItems; // Danh sách hàng trăm món đồ

    public List<GridInformation> allPossibleGrid; // tất cả các grid 

    // Viết 1 hàm tìm kiếm nhanh
    public ItemDefinition GetItemByID(string id)
    {
        return allItems.Find(item => item.itemID == id);
    }

    // hàm tìm kiếm grid

    public GridInformation GetGridBySize(GridSize size)
    {
        return allPossibleGrid.Find(grid =>grid.gridSize == size);
    }
}
