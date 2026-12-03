using System.Collections.Generic;
using UnityEngine;

/// Chỉ làm một việc: scale khay theo tỉ lệ màn hình rồi xếp vị trí ban đầu cho item.
public class TrayArranger : MonoBehaviour
{
    [Header("Item")]
    public List<GameObject> items = new List<GameObject>();
    [Tooltip("Kích thước 1 cell của item khi scale = 1 (đơn vị local của sprite. Vd sprite 56px, PPU 100 => 0.56)")]
    public float itemCellSize = 0.56f;
    [Tooltip("Khoảng cách giữa các cell, cùng đơn vị với itemCellSize, nhân theo scale")]
    public float cellSpacing = 0.15f;

    [Header("Scale item khi ở trong khay")]
    public bool autoScale = true;
    public float manualItemScale = 0.7f;                // dùng khi autoScale = false
    public float designWidth = 390f;                    // bề rộng thiết kế (px)
    public float minCellDesignPx = 34f;                 // giới hạn của autoScale, tính theo px thiết kế
    public float maxCellDesignPx = 52f;

    [Header("Khay")]
    public Camera cam;                                  // Orthographic, không xoay
    public SpriteRenderer trayRenderer;                 // nền khay (không bắt buộc)
    [Range(0.1f, 1f)] public float trayWidthRatio = 1f;
    [Range(0.1f, 1f)] public float trayHeightRatio = 0.42f;
    [Range(0f, 0.5f)] public float trayBottomOffsetRatio = 0f;
    public bool respectSafeArea = true;
    [Tooltip("Lề vùng đặt đồ so với khay: trái, phải, trên, dưới")]
    public Vector4 contentInset = new Vector4(0.05f, 0.05f, 0.07f, 0.41f);
    public bool centerVertically = true;

    [Header("Lệch nhẹ (tuỳ chọn, 0 = tắt)")]
    public float rotationJitter = 0f;                   // độ
    public float positionJitter = 0f;                   // đơn vị world
    public int seed = 0;

    public float ItemScale { get; private set; }
    public Rect TrayRect { get; private set; }
    public Rect ContentRect { get; private set; }

    public struct Home { public Vector3 position; public Quaternion rotation; public float scale; }
    readonly Dictionary<GameObject, Home> homes = new Dictionary<GameObject, Home>();
    public bool TryGetHome(GameObject go, out Home home) => homes.TryGetValue(go, out home);

    class Entry { public GameObject go; public int cx, cy; public Vector3 localCenter; }
    class Row { public List<Entry> list = new List<Entry>(); public float w, h; }

    [ContextMenu("Arrange")] void ArrangeMenu() { Arrange(); }

    /// Trả về false nếu các item không vừa vùng đặt đồ ở cỡ nhỏ nhất.
    public bool Arrange()
    {
        if (!cam) cam = Camera.main;
        Rect tray = ComputeTrayRect(); ApplyTray(tray);
        Rect content = ContentOf(tray);
        TrayRect = tray; ContentRect = content;

        var es = Measure(); homes.Clear();
        if (es.Count == 0) { ItemScale = manualItemScale; return true; }
        es.Sort((a, b) => a.cy != b.cy ? b.cy.CompareTo(a.cy) : b.cx.CompareTo(a.cx));

        float s = ChooseScale(es, content.width, content.height, out bool fits);
        ItemScale = s;
        if (!fits) Debug.LogWarning("TrayArranger: item không vừa khay ở cỡ nhỏ nhất. Hãy bớt món hoặc tăng vùng khay.");

        var rows = Pack(es, s, content.width, true);
        float g = cellSpacing * s;
        float y = centerVertically ? content.center.y + Height(rows, s) * 0.5f : content.yMax;
        var rnd = new System.Random(seed);

        foreach (var row in rows)
        {
            float x = content.center.x - row.w * 0.5f;
            foreach (var e in row.list)
            {
                float w = SlotW(e, s), h = SlotH(e, s);
                Vector3 center = new Vector3(x + w * 0.5f, y - row.h * 0.5f, e.go.transform.position.z);
                float rot = ((float)rnd.NextDouble() * 2f - 1f) * rotationJitter;
                Vector3 jit = new Vector3(((float)rnd.NextDouble() * 2f - 1f) * positionJitter,
                                          ((float)rnd.NextDouble() * 2f - 1f) * positionJitter, 0f);
                Quaternion q = Quaternion.Euler(0f, 0f, rot);

                var t = e.go.transform;
                SetWorldScale(t, s);
                t.rotation = q;
                t.position = center + jit - q * (e.localCenter * s);   // đưa tâm sprite về tâm ô
                homes[e.go] = new Home { position = t.position, rotation = t.rotation, scale = s };
                x += w + g;
            }
            y -= row.h + g;
        }
        return fits;
    }

    // ---------- chọn scale ----------
    float ChooseScale(List<Entry> es, float w, float h, out bool fits)
    {
        if (!autoScale) { fits = Valid(es, manualItemScale, w, h); return manualItemScale; }
        float worldW = cam.orthographicSize * 2f * cam.aspect;
        float dpu = designWidth / worldW;                       // px thiết kế trên 1 đơn vị world
        float lo = minCellDesignPx / (itemCellSize * dpu);
        float hi = maxCellDesignPx / (itemCellSize * dpu);
        if (Valid(es, hi, w, h)) { fits = true; return hi; }
        if (!Valid(es, lo, w, h)) { fits = false; return lo; }
        for (int i = 0; i < 20; i++) { float mid = (lo + hi) * 0.5f; if (Valid(es, mid, w, h)) lo = mid; else hi = mid; }
        fits = true; return lo;
    }

    // ---------- xếp hàng ----------
    float SlotW(Entry e, float s) => e.cx * itemCellSize * s + (e.cx - 1) * cellSpacing * s;
    float SlotH(Entry e, float s) => e.cy * itemCellSize * s + (e.cy - 1) * cellSpacing * s;

    List<Row> Pack(List<Entry> es, float s, float maxW, bool force)
    {
        var rows = new List<Row>(); Row cur = null; float g = cellSpacing * s;
        foreach (var e in es)
        {
            float w = SlotW(e, s), h = SlotH(e, s);
            if (w > maxW + 1e-4f && !force) return null;
            if (cur == null || cur.w + g + w > maxW) { cur = new Row(); rows.Add(cur); }
            cur.w += (cur.list.Count > 0 ? g : 0f) + w; cur.h = Mathf.Max(cur.h, h); cur.list.Add(e);
        }
        return rows;
    }
    float Height(List<Row> rows, float s) { float t = (rows.Count - 1) * cellSpacing * s; foreach (var r in rows) t += r.h; return t; }
    bool Valid(List<Entry> es, float s, float w, float h) { var r = Pack(es, s, w, false); return r != null && Height(r, s) <= h + 1e-4f; }

    // ---------- đo item ----------
    List<Entry> Measure()
    {
        var list = new List<Entry>();
        foreach (var go in items)
        {
            if (!go) continue;
            if (!TryLocalBounds(go, out Bounds b)) { Debug.LogWarning("TrayArranger: không có SpriteRenderer ở " + go.name); continue; }
            list.Add(new Entry {
                go = go, localCenter = b.center,
                cx = Mathf.Max(1, Mathf.RoundToInt(b.size.x / itemCellSize)),
                cy = Mathf.Max(1, Mathf.RoundToInt(b.size.y / itemCellSize)) });
        }
        return list;
    }
    static bool TryLocalBounds(GameObject go, out Bounds b)
    {
        b = new Bounds(); bool has = false;
        Matrix4x4 w2l = go.transform.worldToLocalMatrix;     // bỏ qua scale hiện tại của item
        foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>())
        {
            if (!sr.sprite) continue;
            Matrix4x4 m = w2l * sr.transform.localToWorldMatrix;
            Bounds sb = sr.sprite.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 c = sb.center + new Vector3((i & 1) == 0 ? -sb.extents.x : sb.extents.x,
                                                    (i & 2) == 0 ? -sb.extents.y : sb.extents.y,
                                                    (i & 4) == 0 ? -sb.extents.z : sb.extents.z);
                Vector3 p = m.MultiplyPoint3x4(c);
                if (!has) { b = new Bounds(p, Vector3.zero); has = true; } else b.Encapsulate(p);
            }
        }
        return has;
    }
    static void SetWorldScale(Transform t, float s)
    {
        Vector3 p = t.parent ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(s / p.x, s / p.y, s / (Mathf.Abs(p.z) > 1e-6f ? p.z : 1f));
    }

    // ---------- khay ----------
    Rect ComputeTrayRect()
    {
        float h = cam.orthographicSize * 2f, w = h * cam.aspect;
        Vector2 bl = (Vector2)cam.transform.position - new Vector2(w, h) * 0.5f;
        float safeB = respectSafeArea ? Screen.safeArea.yMin / Screen.height * h : 0f;
        Vector2 size = new Vector2(w * trayWidthRatio, h * trayHeightRatio);
        Vector2 center = new Vector2(bl.x + w * 0.5f, bl.y + safeB + h * trayBottomOffsetRatio + size.y * 0.5f);
        return new Rect(center - size * 0.5f, size);
    }
    void ApplyTray(Rect r)
    {
        if (!trayRenderer || !trayRenderer.sprite) return;
        var t = trayRenderer.transform; Vector3 pl = t.parent ? t.parent.lossyScale : Vector3.one;
        if (trayRenderer.drawMode == SpriteDrawMode.Simple)
        {
            Vector2 bs = trayRenderer.sprite.bounds.size;
            t.localScale = new Vector3(r.width / (bs.x * pl.x), r.height / (bs.y * pl.y), 1f);
            Vector3 l = t.lossyScale; Vector3 c = trayRenderer.sprite.bounds.center;   // hỗ trợ pivot lệch
            t.position = new Vector3(r.center.x - c.x * l.x, r.center.y - c.y * l.y, t.position.z);
        }
        else   // Sliced / Tiled: đổi size, giả định pivot ở giữa
        {
            Vector3 l = t.lossyScale;
            trayRenderer.size = new Vector2(r.width / Mathf.Abs(l.x), r.height / Mathf.Abs(l.y));
            t.position = new Vector3(r.center.x, r.center.y, t.position.z);
        }
    }
    Rect ContentOf(Rect t) => new Rect(t.x + t.width * contentInset.x, t.y + t.height * contentInset.w,
                                       t.width * (1f - contentInset.x - contentInset.y),
                                       t.height * (1f - contentInset.z - contentInset.w));

    void OnDrawGizmosSelected()
    {
        if (!cam) cam = Camera.main; if (!cam) return;
        Rect t = ComputeTrayRect(), c = ContentOf(t);
        Gizmos.color = Color.cyan; Gizmos.DrawWireCube(t.center, t.size);
        Gizmos.color = Color.yellow; Gizmos.DrawWireCube(c.center, c.size);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("arrange");
            Arrange();
        }
    }
}