using UnityEngine;
using UnityEngine.UI;

public class ApeEntity : MonoBehaviour
{
    [Header("Ape Data")]
    public ApeData data;
    
    [Header("UI Components")]
    private Image apeImage;
    private GameObject checkmark;
    
    void Awake()
    {
        apeImage = GetComponent<Image>();
        Transform checkmarkTransform = transform.Find("Checkmark");
        if (checkmarkTransform != null)
        {
            checkmark = checkmarkTransform.gameObject;
            checkmark.SetActive(false);
        }
    }
    
    // 初始化猿人数据并设置图片
    public void Initialize(ApeData apeData, Sprite sprite)
    {
        data = apeData;
        if (apeImage != null && sprite != null)
        {
            apeImage.sprite = sprite;
        }
    }
    
    // 显示选中标记
    public void ShowCheckmark()
    {
        if (checkmark != null)
        {
            checkmark.SetActive(true);
        }
    }
    
    // 隐藏选中标记
    public void HideCheckmark()
    {
        if (checkmark != null)
        {
            checkmark.SetActive(false);
        }
    }
    
    // 获取或设置是否选中
    public bool IsSelected { get; private set; }
    
    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        if (selected)
            ShowCheckmark();
        else
            HideCheckmark();
    }
}

