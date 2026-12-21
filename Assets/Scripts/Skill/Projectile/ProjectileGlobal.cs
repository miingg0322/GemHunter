using UnityEngine;

public class ProjectileGlobal : ProjectileBase
{
    [SerializeField]
    private Transform hitEffect;
    [SerializeField]
    private UIDamageText damageText;

    protected ISpawner enemySpawner;

    protected SkillBase skillBase;
    protected float currentDuration;
    protected float currentAttackRate = 0;
    protected float damage;
    protected float duration;
    protected float attackRate;

    public override void Setup(SkillBase skillBase, float damage)
    {
        if (enemySpawner == null)
        {
            enemySpawner = GameObject.FindGameObjectWithTag("Spawner").GetComponent<ISpawner>();
        }
        this.skillBase = skillBase;
        this.damage = damage;

        if (skillBase.GetStat(StatType.Duration) != null)
            duration = skillBase.GetStat(StatType.Duration).Value;

        if(skillBase.GetStat(StatType.AttackRate) != null)
            attackRate = skillBase.GetStat(StatType.AttackRate).Value;
        currentDuration = Time.time;

        //Debug.Log($"Duration: {duration}, current: {currentDuration}");
    }

    // skillBase.GetStat(StatType.Duration) 캐싱해서 사용하도록 개선할 것
    public override void Process()
    {
        //Debug.Log($"{Time.time - currentDuration} / {duration}");

        if (skillBase.GetStat(StatType.Duration) != null && Time.time - currentDuration > duration)
        {
            gameObject.SetActive(false);
        }
    }

    protected void TakeDamage(EntityBase entity, bool playEffect = true)
    {
        if(playEffect)
            HitEffectManager.Instance.PlayHitEffect(skillBase.Element, entity.MiddlePoint, damage);
        /*if (hitEffect != null)
        {
            Instantiate(hitEffect, entity.MiddlePoint, Quaternion.identity);
        }
        if (damageText != null)
        {
            UIDamageText clone = Instantiate(damageText, entity.MiddlePoint, Quaternion.identity);
            clone.Setup(damage.ToString("F0"), Color.white);
        }*/

        entity.TakeDamage(damage);
    }
}
