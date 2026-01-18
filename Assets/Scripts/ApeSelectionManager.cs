using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ApeSelectionManager : MonoBehaviour
{
    [Header("Prefab Reference")]
    public GameObject apePrefab; // 猿人预制体（需要在Unity中拖拽）
    
    [Header("Container")]
    public Transform apeContainer; // 猿人容器的父对象（通常是Canvas，需要在Unity中拖拽）
    
    [Header("Ape Sprites")]
    public Sprite[] apeSprites; // 猿人图片数组（在Inspector中拖拽4张图片：person1-4）
    
    // 动态管理的猿人列表
    private List<ApeEntity> allApes = new List<ApeEntity>();
    private ApeEntity selectedApe = null;
    
    void Start()
    {
        // 检查配置
        if (apePrefab == null)
        {
            Debug.LogError("ApeSelectionManager: apePrefab 未设置！请在Unity编辑器中拖拽预制体。");
            return;
        }
        
        if (apeContainer == null)
        {
            Debug.LogError("ApeSelectionManager: apeContainer 未设置！请在Unity编辑器中拖拽Canvas。");
            return;
        }
        
        if (apeSprites == null || apeSprites.Length == 0)
        {
            Debug.LogError("ApeSelectionManager: 未设置 apeSprites！请在Inspector中拖拽图片。");
            return;
        }
        
        // 初始化4个猿人
        InitializeStartApes();
        
        // 打印所有猿人属性
        PrintApeAttributes();
    }
    
    // 初始化开局的4个猿人
    void InitializeStartApes()
    {
        // 获取Canvas的RectTransform来获取屏幕尺寸
        RectTransform canvasRect = apeContainer.GetComponent<RectTransform>();
        if (canvasRect == null)
        {
            Debug.LogError("ApeSelectionManager: apeContainer 没有 RectTransform 组件！");
            return;
        }
        
        // 屏幕宽度（参考分辨率1080）
        float screenWidth = canvasRect.rect.width;
        float radius = screenWidth / 4f; // 半径 = 屏幕宽度的1/4
        
        // 计算4个位置（均匀分布在圆周上：0°, 90°, 180°, 270°）
        Vector2[] positions = new Vector2[4];
        for (int i = 0; i < 4; i++)
        {
            float angle = (i * 90f) * Mathf.Deg2Rad; // 转换为弧度
            positions[i] = new Vector2(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius
            );
        }
        
        // 创建4个猿人
        for (int i = 0; i < 4; i++)
        {
            CreateApe(positions[i]);
        }
    }
    
    // 动态创建猿人
    public ApeEntity CreateApe(Vector2 position)
    {
        // 实例化预制体
        GameObject apeObj = Instantiate(apePrefab, apeContainer);
        RectTransform rectTransform = apeObj.GetComponent<RectTransform>();
        
        // 设置位置
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = position;
        }
        else
        {
            apeObj.transform.localPosition = new Vector3(position.x, position.y, 0);
        }
        
        // 获取或添加ApeEntity组件
        ApeEntity entity = apeObj.GetComponent<ApeEntity>();
        if (entity == null)
        {
            entity = apeObj.AddComponent<ApeEntity>();
        }
        
        // 创建随机数据
        ApeData apeData = ApeData.CreateRandom();
        
        // 随机选择一张图片
        Sprite randomSprite = null;
        if (apeSprites != null && apeSprites.Length > 0)
        {
            randomSprite = apeSprites[Random.Range(0, apeSprites.Length)];
        }
        
        // 初始化猿人
        entity.Initialize(apeData, randomSprite);
        
        // 添加到列表
        allApes.Add(entity);
        
        // 确保有Button组件用于点击
        Button button = apeObj.GetComponent<Button>();
        if (button == null)
        {
            button = apeObj.AddComponent<Button>();
        }
        
        // 设置点击事件
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => SelectApe(entity));
        
        Debug.Log($"创建猿人: 性别={apeData.gender}, 年龄={apeData.age}, 寿命={apeData.maxAge}, 怀孕={apeData.isPregnant}");
        
        return entity;
    }
    
    // 删除猿人
    public void RemoveApe(ApeEntity ape)
    {
        if (ape == null) return;
        
        if (selectedApe == ape)
        {
            DeselectCurrentApe();
        }
        
        allApes.Remove(ape);
        Destroy(ape.gameObject);
    }
    
    // 选择猿人（使用ApeEntity）
    public void SelectApe(ApeEntity ape)
    {
        if (ape == null) return;
        
        SelectApe(ape.gameObject);
    }
    
    // 选择猿人（使用GameObject，保持与ApeAttributesPanelManager的兼容性）
    public void SelectApe(GameObject ape)
    {
        if (ape == null) return;
        
        ApeEntity entity = ape.GetComponent<ApeEntity>();
        if (entity == null)
        {
            Debug.LogWarning("SelectApe: GameObject 没有 ApeEntity 组件！");
            return;
        }
        
        ApeAttributesPanelManager panelManager = FindObjectOfType<ApeAttributesPanelManager>();
        
        // 如果点击的是已选中的猿人，取消选择
        if (selectedApe == entity)
        {
            DeselectCurrentApe();
            if (panelManager != null)
            {
                panelManager.HidePanel();
            }
            return;
        }
        
        // 取消之前的选择
        if (selectedApe != null)
        {
            selectedApe.SetSelected(false);
        }
        
        // 选择新的猿人
        selectedApe = entity;
        selectedApe.SetSelected(true);
        
        // 打印属性
        PrintSingleApeAttributes(ape);
        
        // 显示属性面板
        if (panelManager != null)
        {
            panelManager.ShowPanel(ape);
        }
    }
    
    // 获取选中的猿人（GameObject）
    public GameObject GetSelectedApe()
    {
        return selectedApe != null ? selectedApe.gameObject : null;
    }
    
    // 获取选中的猿人（ApeEntity）
    public ApeEntity GetSelectedApeEntity()
    {
        return selectedApe;
    }
    
    // 取消选择当前猿人
    public void DeselectCurrentApe()
    {
        if (selectedApe != null)
        {
            selectedApe.SetSelected(false);
            selectedApe = null;
        }
    }
    
    // 获取猿人数据
    public ApeData GetApeData(GameObject ape)
    {
        if (ape == null) return null;
        
        ApeEntity entity = ape.GetComponent<ApeEntity>();
        return entity != null ? entity.data : null;
    }
    
    // 获取所有猿人
    public List<ApeEntity> GetAllApes()
    {
        return allApes;
    }
    
    // 打印所有猿人属性
    void PrintApeAttributes()
    {
        Debug.Log("=== 所有猿人属性 ===");
        for (int i = 0; i < allApes.Count; i++)
        {
            ApeEntity entity = allApes[i];
            if (entity != null && entity.data != null)
            {
                ApeData data = entity.data;
                Debug.Log($"猿人{i + 1}:\n  性别: {data.gender}, 年龄: {data.age}/{data.maxAge}, 怀孕: {data.isPregnant}\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
            }
        }
    }
    
    // 打印单个猿人属性
    void PrintSingleApeAttributes(GameObject ape)
    {
        if (ape == null) return;
        
        ApeEntity entity = ape.GetComponent<ApeEntity>();
        if (entity == null || entity.data == null) return;
        
        ApeData data = entity.data;
        Debug.Log($"选中猿人属性:\n  性别: {data.gender}, 年龄: {data.age}/{data.maxAge}, 怀孕: {data.isPregnant}\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
    }
}

