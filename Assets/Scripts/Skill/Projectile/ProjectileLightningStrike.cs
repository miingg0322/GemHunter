using System.Collections.Generic;
using UnityEngine;

public class ProjectileLightningStrike : ProjectileGlobal
{
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private int limitCount = 150;
    [SerializeField]
    private float skipChance = 0.4f;

    private List<ProjectileLine> projectiles = new List<ProjectileLine>();
    private MemoryPool<ProjectileLine> memoryPool;

    private bool spawnable = false;

    public override void Setup(SkillBase skillBase, float damage)
    {
        base.Setup(skillBase, damage);
        if (memoryPool == null)
            memoryPool = new MemoryPool<ProjectileLine>(projectilePrefab);
        spawnable = true;
    }

    public override void Process()
    {
        if (skillBase == null) return;

        if (spawnable)
            SpawnProjectiles();
    }

    private void SpawnProjectiles()
    {
        spawnable = false;

        if(projectiles.Count>0)
            projectiles.Clear();

        var enemies = enemySpawner.Enemies;
        int index = 0; 
        
        bool limited = enemies.Count > limitCount;
        for (index = 0; index < enemies.Count; index++)
        {
            if (enemies[index] == null) continue;
         
            if (limited && Random.value < skipChance) continue;

            var projectileLine = memoryPool.ActivatePoolItemComponent(enemies[index].MiddlePoint, transform);
            projectiles.Add(projectileLine);
            projectileLine.OnProjectileLineCompleted += HandleProjectileLine;
            projectileLine.Setup(enemies[index], damage);
        }

    }

    private void HandleProjectileLine(ProjectileLine projectileLine)
    {
        projectileLine.OnProjectileLineCompleted -= HandleProjectileLine;
        memoryPool.DeactivatePoolItem(projectileLine.gameObject);
        projectiles.Remove(projectileLine);

        if(projectiles.Count == 0)
        {
            projectileLine.ResetLineMatOffset();
        }
    }

}
