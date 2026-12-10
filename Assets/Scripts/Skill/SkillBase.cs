using System.Linq;
using UnityEngine;

public abstract class SkillBase
{
    protected SkillTemplate skillTemplate;
    protected PlayerBase owner;
    protected Transform spawnPoint;
    protected int currentLevel = 0;
    protected float currentCooldownTime = 0;
    protected bool isSkillAvailable = false;
    public string SkillName => skillTemplate.skillName;
    public SkillType SkillType => skillTemplate.skillType;
    public SkillElement Element => skillTemplate.element;
    public string Description => skillTemplate.description;
    public int CurrentLevel => currentLevel;
    public bool IsMaxLevel => currentLevel == skillTemplate.maxLevel;
    public Sprite DisableIcon => skillTemplate.disableIcon;
    public Sprite EnableIcon => skillTemplate.enableIcon;
    public PlayerBase Owner=> owner;

    // 공격 스킬 전용
    private Stat[] stats;
    public Stat GetStat(Stat stat)
        => stats.FirstOrDefault(s => s.StatType == stat.StatType);
    public Stat GetStat(StatType statType)
        => stats.FirstOrDefault(s => s.StatType == statType);

    public virtual void Setup(SkillTemplate skillTemplate, PlayerBase owner, Transform spawnPoint = null)
    {
        this.skillTemplate = skillTemplate;
        this.owner = owner;
        this.spawnPoint = spawnPoint;

        if(SkillType != SkillType.Buff)
        {
            stats = new Stat[skillTemplate.attackBaseStats.Count];
            for(int i = 0; i<stats.Length; i++)
            {
                stats[i] = new Stat();
                stats[i].CopyData(skillTemplate.attackBaseStats[i]);
            }
        }
    }

    public void TryLevelUp()
    {
        if (IsMaxLevel)
        {
            Logger.Log($"[{SkillName}] 스킬 최고 레벨 도달");
            return;
        }

        currentLevel++;

        OnLevelUp();
    }

    // 레벨업 해야하는 만큼의 레벨을 반환, 음수도 받아 레벨 다운까지 처리 가능
    public int EnhancedTryLevelUp(int level = 1)
    {
        if (level > 0 && IsMaxLevel)
        {
            Logger.Log($"[{SkillName}] 스킬 최고 레벨 도달");
            return 0;
        }

        int resultLevel = currentLevel + level;
        resultLevel = Mathf.Clamp(resultLevel, 0, skillTemplate.maxLevel);
        int levelToChange = resultLevel - currentLevel;
        if (levelToChange != 0)
            OnLevelUp(levelToChange);
        currentLevel = resultLevel;

        return levelToChange;
    }

    public void IsSkillAvailable()
    {
        if (CurrentLevel == 0 || SkillType == SkillType.Buff
            || SkillType == SkillType.Sustained) return;

        if(Time.time - currentCooldownTime > GetStat(StatType.CooldownTime).Value)
        {
            isSkillAvailable = true;
        }
    }

    protected float CalculateDamage()
    {
        float damage = GetStat(StatType.Damage).Value;
        // SkillElement enum의 각 속성 100 ~ 104
        // StatType enum에서 각 속성 보너스 역시 100 ~ 104
        // 값을 동일하게 해서 형변환으로 간단하게 사용 가능.
        damage += damage * owner.Stats.GetStat((StatType)Element).Value;

        return damage;
    }

    internal virtual void UpdateStats(int levelToChange)
    {
        // 스킬 습득 (레벨 0에서 1) 시 스탯 증가하지 않도록
        int resultLevel = currentLevel + levelToChange;
        
        if (resultLevel <= 1)
        {
            skillTemplate.attackBaseStats.ForEach(stat =>
            { GetStat(stat).BonusValue = 0; });
        }
        else
        {
            skillTemplate.attackBuffStats.ForEach(stat =>
            {
                Stat baseStat = GetStat(stat);
                baseStat.BonusValue += stat.DefaultValue * levelToChange;
                //Debug.Log($"{baseStat.StatType}: {baseStat.DefaultValue} $ {baseStat.Value} $ {baseStat.BonusValue}");
            });
        }
    }

    public abstract void OnLevelUp(int levelToChange = 1);
    public abstract void OnSkill();
}
