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
    
    [Header("Animation")]
    public PanelSlideDownAnimation slideAnimation;
    
    private ApeSelectionManager apeSelectionManager;
    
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
 
        // 设置固定的标签文字
        if (strengthText != null) strengthText.text = "力量：";
        if (huntingText != null) huntingText.text = "狩猎：";
        if (skillText != null) skillText.text = "技能：";
        if (toolText != null) toolText.text = "工具：";
        if (luckText != null) luckText.text = "运气：";
        if (leaderText != null) leaderText.text = "族长：";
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
        // 更新数值部分，保留固定标签
        if (strengthText != null) strengthText.text = $"力量：{data.strength}";
        if (huntingText != null) huntingText.text = $"狩猎：{data.hunting}";
        if (skillText != null) skillText.text = $"技能：{data.skill}";
        if (toolText != null) toolText.text = $"工具：{data.tool}";
        if (luckText != null) luckText.text = $"运气：{data.luck}";
        if (leaderText != null) leaderText.text = $"族长：{data.leader}";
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


