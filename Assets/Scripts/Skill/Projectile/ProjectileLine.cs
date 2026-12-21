using System;
using UnityEngine;

public class ProjectileLine : ProjectileBase
{
    [SerializeField]
    private LineRenderer lineRenderer;
    [SerializeField]
    private bool isSingle = false; // LightningStrike와 Lightning 스킬 구분용

    private float lineSpeed = 1f;
    private float currentTime = 1f;
    private float duration = 0.5f;

    private bool isRendering = false;

    public event Action<ProjectileLine> OnProjectileLineCompleted;

    public override void Setup(EntityBase target, float damage)
    {
        base.Setup(target, damage);
        if(isSingle)
            transform.rotation = Utils.RotateToTarget(transform.position, target.MiddlePoint);
        isRendering = true;
    }

    public override void Process()
    {
        if (!isRendering) return;

        lineRenderer.material.mainTextureOffset += new Vector2(lineSpeed * Time.deltaTime, 0);

        currentTime -= Time.deltaTime / duration;
        lineRenderer.startWidth = currentTime;
        lineRenderer.endWidth = currentTime;

        if (currentTime <= 0f)
        {
            ResetProjectile();
            isRendering = false;
            if (isSingle)
            {
                gameObject.SetActive(false);
                return;
            }
                OnProjectileLineCompleted?.Invoke(this);
        }
    }

    private void ResetProjectile()
    {
        currentTime = 1f;
        duration = 0.5f;
        lineRenderer.startWidth = 1f;
        lineRenderer.endWidth = 1f;
    }

    public void ResetLineMatOffset()
    {
        lineRenderer.sharedMaterial.mainTextureOffset = Vector2.zero;
    }
}
