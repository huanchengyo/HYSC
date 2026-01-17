using UnityEngine;

[System.Serializable]
public class ApeData
{
    public int strength;      // 力量
    public int hunting;       // 狩猎
    public int skill;         // 技能
    public int tool;          // 工具
    public int luck;          // 运气
    public int leader;        // 族长
    
    public ApeData(int value = 50)
    {
        strength = value;
        hunting = value;
        skill = value;
        tool = value;
        luck = value;
        leader = value;
    }
    
    // 随机初始化所有属性（1-100）
    public static ApeData CreateRandom()
    {
        ApeData data = new ApeData();
        data.strength = Random.Range(1, 101);
        data.hunting = Random.Range(1, 101);
        data.skill = Random.Range(1, 101);
        data.tool = Random.Range(1, 101);
        data.luck = Random.Range(1, 101);
        data.leader = Random.Range(1, 101);
        return data;
    }
}

