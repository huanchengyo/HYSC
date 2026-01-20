using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ApeAttributesPanelManager : MonoBehaviour
{
    [Header("Text References")]
    public Text strengthText;
    public Text huntingText;
    public Text skillText;
    public Text toolText;
    public Text luckText;
    public Text leaderText;
    
    [Header("Value Text References")]
    public Text strengthValueText;  // 显示力量数值
    public Text huntingValueText;    // 显示狩猎数值
    public Text skillValueText;      // 显示技能数值
    public Text toolValueText;       // 显示工具数值
    public Text luckValueText;       // 显示运气数值
    public Text leaderValueText;     // 显示族长数值
    
    [Header("Progress Bar References")]
    public Image strengthProgressBar;
    public Image huntingProgressBar;
    public Image skillProgressBar;
    public Image toolProgressBar;
    public Image luckProgressBar;
    public Image leaderProgressBar;
    
    [Header("Progress Bar Settings")]
    public float progressBarMaxWidth = 200f; // 进度条的最大宽度（与背景宽度相同）
    
    [Header("Animation")]
    public PanelSlideDownAnimation slideAnimation;
    
    private ApeSelectionManager apeSelectionManager;
    
    // 属性最大值（用于计算进度条百分比）
    private const int MAX_ATTRIBUTE_VALUE = 100;
    
    void Start()
    {
        apeSelectionManager = FindObjectOfType<ApeSelectionManager>();
        if (slideAnimation != null)
        {
            slideAnimation.Hide(); // 初始隐藏
        }
        Debug.Log("初始化信息页");
        // 初始化固定标签
        InitializeLabels();
    }
    
    void InitializeLabels()
    {
        // 设置固定的标签文字（只显示名称，不显示数值）
        if (strengthText != null) strengthText.text = "力量";
        if (huntingText != null) huntingText.text = "狩猎";
        if (skillText != null) skillText.text = "技能";
        if (toolText != null) toolText.text = "工具";
        if (luckText != null) luckText.text = "运气";
        if (leaderText != null) leaderText.text = "族长";
        
        // 初始化进度条为0
        ResetProgressBars();
    }
    
    void ResetProgressBars()
    {
        ResetProgressBarWidth(strengthProgressBar);
        ResetProgressBarWidth(huntingProgressBar);
        ResetProgressBarWidth(skillProgressBar);
        ResetProgressBarWidth(toolProgressBar);
        ResetProgressBarWidth(luckProgressBar);
        ResetProgressBarWidth(leaderProgressBar);
    }
    
    void ResetProgressBarWidth(Image progressBar)
    {
        if (progressBar == null) return;
        
        RectTransform rectTransform = progressBar.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = new Vector2(0, rectTransform.sizeDelta.y);
        }
    }
    
    public void ShowPanel(GameObject ape)
    {
        if (ape == null) return;
        
        ApeData data = apeSelectionManager.GetApeData(ape);
        if (data != null)
        {
            UpdateAttributes(data);
            // 如果面板已经显示，只更新内容，不重新播放动画
            if (slideAnimation != null && !slideAnimation.IsVisible())
            {
                slideAnimation.Show();
            }
        }
    }
    
    public void HidePanel()
    {
        if (slideAnimation != null)
        {
            slideAnimation.Hide();
        }
    }
    
    void UpdateAttributes(ApeData data)
    {
        // 属性名称Text保持不变（只显示名称，在InitializeLabels中已设置）
        
        // 更新数值Text（显示在进度条右边）
        if (strengthValueText != null) strengthValueText.text = data.strength.ToString();
        if (huntingValueText != null) huntingValueText.text = data.hunting.ToString();
        if (skillValueText != null) skillValueText.text = data.skill.ToString();
        if (toolValueText != null) toolValueText.text = data.tool.ToString();
        if (luckValueText != null) luckValueText.text = data.luck.ToString();
        if (leaderValueText != null) leaderValueText.text = data.leader.ToString();
        
        // 更新进度条宽度（将属性值1-100转换为宽度）
        UpdateProgressBarWidth(strengthProgressBar, data.strength);
        UpdateProgressBarWidth(huntingProgressBar, data.hunting);
        UpdateProgressBarWidth(skillProgressBar, data.skill);
        UpdateProgressBarWidth(toolProgressBar, data.tool);
        UpdateProgressBarWidth(luckProgressBar, data.luck);
        UpdateProgressBarWidth(leaderProgressBar, data.leader);
    }
    
    void UpdateProgressBarWidth(Image progressBar, int value)
    {
        if (progressBar == null) return;
        
        RectTransform rectTransform = progressBar.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            // 计算宽度：value / 100 * 最大宽度
            float width = (value / (float)MAX_ATTRIBUTE_VALUE) * progressBarMaxWidth;
            rectTransform.sizeDelta = new Vector2(width, rectTransform.sizeDelta.y);
        }
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 检测点击的对象
            PointerEventData pointerData = new PointerEventData(EventSystem.current);
            pointerData.position = Input.mousePosition;
            
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);
            
            // 检查是否点击了猿人（通过检查是否有ApeEntity组件）
            bool clickedOnApe = false;
            foreach (RaycastResult result in results)
            {
                GameObject obj = result.gameObject;
                // 检查当前对象或其父对象是否有ApeEntity组件
                if (obj.GetComponent<ApeEntity>() != null)
                {
                    clickedOnApe = true;
                    break;
                }
                // 检查父对象
                Transform parent = obj.transform.parent;
                while (parent != null)
                {
                    if (parent.GetComponent<ApeEntity>() != null)
                    {
                        clickedOnApe = true;
                        break;
                    }
                    parent = parent.parent;
                }
                if (clickedOnApe) break;
            }
            
            // 如果点击的不是猿人，且面板显示，则隐藏并取消选中
            if (!clickedOnApe && slideAnimation != null && slideAnimation.IsVisible())
            {
                HidePanel();
                if (apeSelectionManager != null)
                {
                    apeSelectionManager.DeselectCurrentApe();
                }
            }
        }
    }
}


