using UnityEngine;

public class ProjectileBlizzard : ProjectileGlobal
{
    public override void Process()
    {
        base.Process();

        transform.position = skillBase.Owner.transform.position;

        if(Time.time - currentAttackRate > skillBase.GetStat(StatType.AttackRate).Value)
        {
            for (int i = 0; i < enemySpawner.Enemies.Count; i++)
            {
                if (enemySpawner.Enemies[i] == null) continue;

                TakeDamage(enemySpawner.Enemies[i]);
            }
            currentAttackRate = Time.time;
        }
    }
}
