using UnityEngine;
using UnityEngine.UI;

public class ImageCell : MonoBehaviour
{
    [Tooltip("1 = full , 0 = empty")]
    public int Value = 0;
    [Header("Color Setting")]
    [SerializeField]private Color highLightColor;
    [SerializeField]private Color normalColor;
    private Image spriteRenderer;
    private void Awake() {
        spriteRenderer = GetComponent<Image>();
        normalColor = spriteRenderer.color;
    }
    public void ChangeColorToAvaiable()
    {
        spriteRenderer.color = highLightColor;
    }
    public void ChangeColorToNormal()
    {
        spriteRenderer.color = normalColor;
    }
}
