using System.Collections.Generic;
using UnityEngine;

public class SkillEmission : SkillBase
{
    private float attackRate = 0.05f;
    private float currentAttackRate = 0;
    private int currentProjectileCount = 0;

    private int maxCount;
    private List<GameObject> projectileList = new List<GameObject>();

    public override void OnLevelUp(int levelToChange)
    {
        base.UpdateStats(levelToChange);
        maxCount = (int)GetStat(StatType.ProjectileCount).Value;
        int currentCount = projectileList.Count;
        if (currentCount < maxCount)
        {
            for (int i = 0; i< maxCount - currentCount; i++)
            {
                GameObject projectile = GameObject.Instantiate(skillTemplate.projectile,
                    spawnPoint.position, Quaternion.identity);
                projectileList.Add(projectile);
            }
        }
    }

    public override void OnSkill()
    {
        if (isSkillAvailable)
        {
            if(Time.time - currentAttackRate > attackRate)
            {
                GameObject projectile = projectileList[currentProjectileCount];
                projectile.transform.position = spawnPoint.position;
                projectile.gameObject.SetActive(true);

                if(projectile.TryGetComponent<ProjectileCubicHoming>(out var p))
                {
                    p.Setup(owner.Target, CalculateDamage(),
                        maxCount, currentProjectileCount);
                }
                else if(projectile.TryGetComponent<ProjectileQuadraticHoming>(out var p2))
                {
                    p2.Setup(owner.transform, owner.Target, CalculateDamage(), maxCount, currentProjectileCount);
                }
                else
                    projectile.GetComponent<ProjectileBase>().Setup(owner.Target,
                        CalculateDamage());

                currentProjectileCount++;
                currentCooldownTime = Time.time;
            }

            if(currentProjectileCount >= maxCount)
            {
                isSkillAvailable = false;
                currentProjectileCount = 0;
                currentCooldownTime = Time.time;
            }
        }
    }
}
