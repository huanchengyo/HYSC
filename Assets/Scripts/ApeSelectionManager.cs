using UnityEngine;
using UnityEngine.UI;

public class ApeSelectionManager : MonoBehaviour
{
    [Header("Ape References")]
    public GameObject apeTop;
    public GameObject apeRight;
    public GameObject apeBottom;
    public GameObject apeLeft;

    private GameObject selectedApe = null;

    // Dictionary to store checkmark references for each ape
    private System.Collections.Generic.Dictionary<GameObject, GameObject> checkmarkMap = 
        new System.Collections.Generic.Dictionary<GameObject, GameObject>();

    // Dictionary to store attribute data for each ape
    private System.Collections.Generic.Dictionary<GameObject, ApeData> apeDataMap = 
        new System.Collections.Generic.Dictionary<GameObject, ApeData>();

    void Start()
    {
        // Find checkmark objects for each ape
        InitializeCheckmarks();
        // Initialize ape attributes
        InitializeApeAttributes();
        // Print all ape attributes
        PrintApeAttributes();
    }

    void InitializeCheckmarks()
    {
        // Find checkmark child objects for each ape
        if (apeTop != null)
        {
            Transform checkmarkTransform = apeTop.transform.Find("Checkmark");
            if (checkmarkTransform != null)
            {
                checkmarkMap[apeTop] = checkmarkTransform.gameObject;
                checkmarkTransform.gameObject.SetActive(false);
            }
        }

        if (apeRight != null)
        {
            Transform checkmarkTransform = apeRight.transform.Find("Checkmark");
            if (checkmarkTransform != null)
            {
                checkmarkMap[apeRight] = checkmarkTransform.gameObject;
                checkmarkTransform.gameObject.SetActive(false);
            }
        }

        if (apeBottom != null)
        {
            Transform checkmarkTransform = apeBottom.transform.Find("Checkmark");
            if (checkmarkTransform != null)
            {
                checkmarkMap[apeBottom] = checkmarkTransform.gameObject;
                checkmarkTransform.gameObject.SetActive(false);
            }
        }

        if (apeLeft != null)
        {
            Transform checkmarkTransform = apeLeft.transform.Find("Checkmark");
            if (checkmarkTransform != null)
            {
                checkmarkMap[apeLeft] = checkmarkTransform.gameObject;
                checkmarkTransform.gameObject.SetActive(false);
            }
        }
    }

    public void SelectApe(GameObject ape)
    {
        if (ape == null) return;

        // 在方法开始处声明一次，整个方法都可以使用
        ApeAttributesPanelManager panelManager = FindObjectOfType<ApeAttributesPanelManager>();

        // If clicking the same ape that's already selected, deselect it
        if (selectedApe == ape)
        {
            DeselectApe(ape);
            selectedApe = null;
            // 隐藏属性面板
            if (panelManager != null)
            {
                panelManager.HidePanel();
            }
            return;
        }

        // Deselect previously selected ape
        if (selectedApe != null)
        {
            DeselectApe(selectedApe);
        }

        // Select new ape
        SelectApeInternal(ape);
        selectedApe = ape;
        PrintSingleApeAttributes(ape); // 打印选中猿人的属性
        
        // 显示属性面板
        if (panelManager != null)
        {
            panelManager.ShowPanel(ape);
        }
    }

    private void SelectApeInternal(GameObject ape)
    {
        if (checkmarkMap.ContainsKey(ape) && checkmarkMap[ape] != null)
        {
            checkmarkMap[ape].SetActive(true);
        }
    }

    private void DeselectApe(GameObject ape)
    {
        if (checkmarkMap.ContainsKey(ape) && checkmarkMap[ape] != null)
        {
            checkmarkMap[ape].SetActive(false);
        }
    }

    public GameObject GetSelectedApe()
    {
        return selectedApe;
    }
    
    public void DeselectCurrentApe()
    {
        if (selectedApe != null)
        {
            DeselectApe(selectedApe);
            selectedApe = null;
        }
    }

    void InitializeApeAttributes()
    {
        // Initialize attributes for each ape with random values (1-100)
        if (apeTop != null)
        {
            apeDataMap[apeTop] = ApeData.CreateRandom();
        }

        if (apeRight != null)
        {
            apeDataMap[apeRight] = ApeData.CreateRandom();
        }

        if (apeBottom != null)
        {
            apeDataMap[apeBottom] = ApeData.CreateRandom();
        }

        if (apeLeft != null)
        {
            apeDataMap[apeLeft] = ApeData.CreateRandom();
        }
    }

    void PrintApeAttributes()
    {
        Debug.Log("=== 猿人属性 ===");
        
        if (apeTop != null && apeDataMap.ContainsKey(apeTop))
        {
            ApeData data = apeDataMap[apeTop];
            Debug.Log($"ApeTop:\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
        }

        if (apeRight != null && apeDataMap.ContainsKey(apeRight))
        {
            ApeData data = apeDataMap[apeRight];
            Debug.Log($"ApeRight:\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
        }

        if (apeBottom != null && apeDataMap.ContainsKey(apeBottom))
        {
            ApeData data = apeDataMap[apeBottom];
            Debug.Log($"ApeBottom:\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
        }

        if (apeLeft != null && apeDataMap.ContainsKey(apeLeft))
        {
            ApeData data = apeDataMap[apeLeft];
            Debug.Log($"ApeLeft:\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
        }
    }

    public ApeData GetApeData(GameObject ape)
    {
        if (ape != null && apeDataMap.ContainsKey(ape))
        {
            return apeDataMap[ape];
        }
        return null;
    }

    string GetApeName(GameObject ape)
    {
        if (ape == apeTop) return "ApeTop";
        if (ape == apeRight) return "ApeRight";
        if (ape == apeBottom) return "ApeBottom";
        if (ape == apeLeft) return "ApeLeft";
        return ape.name; // 如果都不匹配，返回GameObject的名称
    }

    void PrintSingleApeAttributes(GameObject ape)
    {
        if (ape == null || !apeDataMap.ContainsKey(ape))
        {
            return;
        }
        
        ApeData data = apeDataMap[ape];
        string apeName = GetApeName(ape); // 获取猿人名称（ApeTop/ApeRight/ApeBottom/ApeLeft）
        Debug.Log($"{apeName} 属性:\n  力量: {data.strength}, 狩猎: {data.hunting}, 技能: {data.skill}, 工具: {data.tool}, 运气: {data.luck}, 族长: {data.leader}");
    }
}

