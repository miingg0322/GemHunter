using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ProjectileVoid : ProjectileGlobal
{
    [SerializeField]
    private List<GameObject> projectiles = new List<GameObject>();

    private float radius = 1f;


    public override void Setup(SkillBase skillBase, float damage)
    {
        foreach (GameObject projectile in projectiles)
        {
            projectile.transform.position = transform.position;
        }
        Vector3 targetPosition = skillBase.Owner.Target.MiddlePoint;
        movementRigidbody2D.MoveTo((targetPosition - transform.position).normalized);
        base.Setup(skillBase, damage);
    }

    public override void Process()
    {
        if (skillBase == null) return;
        base.Process();

        if (Time.time - currentAttackRate > attackRate)
        {
            for (int i = 0; i< projectiles.Count; i++)
            {
                float angle = 360 / projectiles.Count * i;
                Vector3 position = transform.position + Utils.GetPositionFromAngle(radius, angle);
                projectiles[i].transform.position = position;
                projectiles[i].SetActive(true);
                Vector3 direction = (projectiles[i].transform.position - transform.position).normalized;
                projectiles[i].GetComponent<MovementRigidbody2D>().MoveTo(direction);
                projectiles[i].GetComponent<ProjectileCollision2D>().Setup(skillBase.Owner.Target, damage);
            }
            currentAttackRate = Time.time;
        }
    }
}
