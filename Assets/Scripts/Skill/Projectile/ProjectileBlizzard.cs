using UnityEngine;

public class ProjectileBlizzard : ProjectileGlobal
{
    [SerializeField]
    private float effectDuration = 2f;
    [SerializeField]
    private float currentEffectRate = 0;

    public override void Process()
    {
        base.Process();

        transform.position = skillBase.Owner.transform.position;
        
        if (Time.time - currentAttackRate > skillBase.GetStat(StatType.AttackRate).Value)
        {
            bool playEffect = Time.time - currentEffectRate > effectDuration;
            //Debug.Log(Time.time - currentEffectRate);
            for (int i = 0; i < enemySpawner.Enemies.Count; i++)
            {
                if (enemySpawner.Enemies[i] == null) continue;

                TakeDamage(enemySpawner.Enemies[i], playEffect);
            }
            currentAttackRate = Time.time;
            if(playEffect)
                currentEffectRate = Time.time;
        }
    }
}
