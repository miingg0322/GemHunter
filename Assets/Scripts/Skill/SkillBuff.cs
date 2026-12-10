using UnityEngine;

public class SkillBuff : SkillBase
{
    public override void OnLevelUp(int levelToChange)
    {
        skillTemplate.buffStatList.ForEach(stat =>
        {
            owner.Stats.GetStat(stat).BonusValue += stat.DefaultValue * levelToChange;
        });
    }

    public override void OnSkill()
    {
        
    }
}
