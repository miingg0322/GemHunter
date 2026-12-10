using UnityEngine;
public abstract class ProjectileBase : MonoBehaviour
{
    [SerializeField]
    protected MovementRigidbody2D movementRigidbody2D;
    protected ProjectileCollision2D projectiCollision2D;
    private ScaleEffect scaleEffect;

    public virtual void Setup(EntityBase target, float damage)
    {
        gameObject.SetActive(true);

        //movementRigidbody2D = GetComponent<MovementRigidbody2D>();

        if(TryGetComponent(out scaleEffect))
            scaleEffect.Play(transform.localScale * 0.2f, transform.localScale);

        if(TryGetComponent(out projectiCollision2D))
            projectiCollision2D.Setup(target, damage);

    }
    public virtual void Setup(EntityBase target, float damage, int maxCount, int index)
    {
        Setup(target, damage);
    }

    public virtual void Setup(Transform spawnPoint, EntityBase target, float damage, int maxCount, int index)
    {
        Setup(target, damage);
    }

    public virtual void Setup(SkillBase skillBase, float damage) { }
    private void Update()
    {
            Process();
    }

    public abstract void Process();
}
