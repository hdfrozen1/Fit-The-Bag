using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class HandleSpriteScaler : MonoBehaviour
{
    public BagGrid BagGrid;
    public GameObject CarpetBg;
    public GameObject BagBg;
    [Header("Grid base infomation")]
    public float localScale; // scale tham chiếu
    private float newScale; // scale mới tính theo kích thước màn hình mới

    [Header("BagBg scale")]
    public float BagBgScaleX;
    public float BagBgScaleY;
    public float BagBgScaleZ;

    private void Start() {
        if(BagGrid == null)
        {
            BagGrid = FindFirstObjectByType<BagGrid>();
        }
    }

    public void PutBagGridToCenterBagBg()
    {
        BagBg.transform.localScale = new Vector3(BagBgScaleX,BagBgScaleY,BagBgScaleZ);
        Vector2 delta = BagGrid.Center - new Vector2(BagGrid.transform.position.x,BagGrid.transform.position.y);
        delta *= localScale;
        Vector2 newBagGridPos = new Vector2(BagBg.transform.localPosition.x-delta.x,BagBg.transform.localPosition.y-delta.y);
        
        BagGrid.transform.position = new Vector3(newBagGridPos.x,newBagGridPos.y,BagGrid.transform.localPosition.z);
        BagGrid.transform.localScale *= localScale;
    }
}
