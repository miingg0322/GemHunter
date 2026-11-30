using System;
using UnityEngine;

public class ProjectileHoming : ProjectileBase
{
    private EntityBase target;
    private ISpawner enemySpawner;

    public override void Setup(EntityBase target, float damage)
    {
        if (enemySpawner == null)
        {
            enemySpawner = GameObject.FindGameObjectWithTag("Spawner").GetComponent<ISpawner>();
        }

        base.Setup(target, damage);
        this.target = target;
    }

    public override void Process()
    {
        if (target == null)
        {
            FindTarget();
            return;
        }

        transform.rotation = Utils.RotateToTarget(transform.position, target.MiddlePoint, 90);
        movementRigidbody2D.MoveTo((target.MiddlePoint - transform.position).normalized);
    }

    private void FindTarget()
    {
        if (enemySpawner.Enemies.Count > 0)
        {
            target = enemySpawner.Enemies[0];
            GetComponent<ProjectileCollision2D>().SetTarget(target);
        }
        else Destroy(gameObject);
    }
}
