using UnityEngine;

[System.Serializable]
public enum ApeGender
{
    Male,   // 男性
    Female  // 女性
}

[System.Serializable]
public class ApeData
{
    public int strength;      // 力量
    public int hunting;       // 狩猎
    public int skill;         // 技能
    public int tool;          // 工具
    public int luck;          // 运气
    public int leader;        // 族长
    
    // 新增属性
    public ApeGender gender;   // 性别
    public int age;            // 年龄（回合数）
    public bool isPregnant;    // 是否怀孕（仅女性）
    public int maxAge;         // 最大寿命（回合数）
    
    public ApeData(int value = 50)
    {
        strength = value;
        hunting = value;
        skill = value;
        tool = value;
        luck = value;
        leader = value;
        gender = ApeGender.Male;
        age = 0;
        isPregnant = false;
        maxAge = 20;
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
        
        // 随机性别
        data.gender = Random.Range(0, 2) == 0 ? ApeGender.Male : ApeGender.Female;
        data.age = 0;
        data.isPregnant = false;
        data.maxAge = Random.Range(15, 26); // 寿命15-25回合
        
        return data;
    }
}

