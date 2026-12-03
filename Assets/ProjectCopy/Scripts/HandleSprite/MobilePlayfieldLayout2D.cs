using UnityEngine;

public class MobilePlayfieldLayout2D : MonoBehaviour
{
    [Header("Camera & World Reference")]
    public Camera targetCamera;
    public float referenceOrthoSize = 6.5f;
    public float minWorldWidth = 7.2f; // Bề rộng tối thiểu cần hiển thị để không cắt túi

    [Header("Top & Bottom Canvas Bars (Optional)")]
    public RectTransform topBarRect;     // Thanh Level 3 ở trên
    public RectTransform bottomBarRect;  // Thanh Búa / Thu nhỏ / Túi phụ ở dưới
    public float extraVerticalMarginWorld = 0.25f;

    [Header("Playfield Roots (2D Sprites)")]
    public Transform bagAndGridRoot;
    public Transform benchRoot;

    public struct PlayfieldBounds
    {
        public float minY;
        public float maxY;
        public float centerY;
        public float height;
        public float width;
    }

    private void Awake()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        ApplyLayout();
    }

    public PlayfieldBounds ApplyLayout()
    {
        // 1. Chỉnh camera để không bị hụt bề ngang trên màn hình hẹp
        float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
        float neededOrthoForWidth = minWorldWidth / (2f * Mathf.Max(0.1f, aspect));
        targetCamera.orthographicSize = Mathf.Max(referenceOrthoSize, neededOrthoForWidth);

        float camHeight = targetCamera.orthographicSize * 2f;
        float camWidth = camHeight * aspect;
        float camBottomY = targetCamera.transform.position.y - targetCamera.orthographicSize;
        float camTopY = targetCamera.transform.position.y + targetCamera.orthographicSize;

        // 2. Lấy ranh giới Y từ thanh UI trên & dưới (nếu có gán)
        float topLimitY = camTopY - extraVerticalMarginWorld;
        float bottomLimitY = camBottomY + extraVerticalMarginWorld;

        if (topBarRect != null)
        {
            Vector3[] corners = new Vector3[4];
            topBarRect.GetWorldCorners(corners);
            // corners[0] là bottom-left của topBarRect
            float barBottomWorldY = GetWorldYFromUI(corners[0].y);
            topLimitY = Mathf.Min(topLimitY, barBottomWorldY - extraVerticalMarginWorld);
        }

        if (bottomBarRect != null)
        {
            Vector3[] corners = new Vector3[4];
            bottomBarRect.GetWorldCorners(corners);
            // corners[1] là top-left của bottomBarRect
            float barTopWorldY = GetWorldYFromUI(corners[1].y);
            bottomLimitY = Mathf.Max(bottomLimitY, barTopWorldY + extraVerticalMarginWorld);
        }

        PlayfieldBounds bounds = new PlayfieldBounds
        {
            minY = bottomLimitY,
            maxY = topLimitY,
            height = Mathf.Max(1f, topLimitY - bottomLimitY),
            width = camWidth
        };
        bounds.centerY = (bounds.minY + bounds.maxY) * 0.5f;

        // Ví dụ chia vùng giữa: phần trên cho túi/lưới, phần dưới cho khay chờ
        if (bagAndGridRoot != null)
        {
            float bagPosY = bounds.maxY - bounds.height * 0.28f;
            bagAndGridRoot.position = new Vector3(0f, bagPosY, bagAndGridRoot.position.z);
        }

        if (benchRoot != null)
        {
            float benchPosY = bounds.minY + bounds.height * 0.25f;
            benchRoot.position = new Vector3(0f, benchPosY, benchRoot.position.z);
        }

        return bounds;
    }

    private float GetWorldYFromUI(float cornerY)
    {
        // Với Screen Space - Overlay, cornerY đã là screen pixel Y
        float zDist = Mathf.Abs(targetCamera.transform.position.z);
        Vector3 worldPt = targetCamera.ScreenToWorldPoint(new Vector3(0f, cornerY, zDist));
        return worldPt.y;
    }
}