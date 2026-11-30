using UnityEngine;

public class ProjectileLightningStrike : ProjectileGlobal
{
    [SerializeField]
    private GameObject projectile;

    public override void Setup(SkillBase skillBase, float damage)
    {
        base.Setup(skillBase, damage);
    }

    public override void Process()
    {
        for(int i = 0; i< enemySpawner.Enemies.Count; i++)
        {
            if (enemySpawner.Enemies[i] == null) continue;

            Instantiate(projectile, enemySpawner.Enemies[i].MiddlePoint, Quaternion.identity);
            TakeDamage(enemySpawner.Enemies[i]);
        }

        Destroy(gameObject);
    }
}
