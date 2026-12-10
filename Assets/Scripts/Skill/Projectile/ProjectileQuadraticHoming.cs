using UnityEngine;

public class ProjectileQuadraticHoming : ProjectileBase
{
    private Vector2 start, end, point;
    private float percent = 0, duration = 1f, r = 5;
    private EntityBase target;
    private Transform spawnPoint;

    public override void Setup(Transform spawnPoint, EntityBase target, float damage, int maxCount, int index)
    {
        base.Setup(target, damage);

        this.spawnPoint = spawnPoint;
        this.target = target;

        transform.position = spawnPoint.position;

        start = transform.position;
        end = target.MiddlePoint;

        percent = 0;

        float angle = 360 / maxCount * index;
        angle += Utils.GetAngleFromPosition(start, end);
        point = Utils.GetNewPoint(start, angle, r);
    }

    public override void Process()
    {
        if (percent >= 1f)
        {
            //gameObject.SetActive(false);
        }
        if (target != null) end = target.MiddlePoint;

        percent += Time.deltaTime / duration;
        transform.position = Utils.QuadraticCurve(start, point, end, percent);
    }
}
