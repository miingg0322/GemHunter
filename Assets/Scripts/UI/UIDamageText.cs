using UnityEngine;
using TMPro;
using System.Collections;

public class UIDamageText : MonoBehaviour
{
    [SerializeField]
    private MovementRigidbody2D movement2D;
    [SerializeField]
    private TextMeshPro text;
    [SerializeField]
    private float arriveTime = 0.5f;

    private void OnDisable()
    {
        if (HitEffectManager.Instance == null)
            return;
        HitEffectManager.Instance.DeactivateDamageText(gameObject);
    }

    public void Setup(string text, Color color)
    {
        gameObject.SetActive(true);
        movement2D.MoveTo(new Vector3(Random.Range(-1f, 1f), 1, 0));
        this.text.text = text;
        this.text.color = color;
        StartCoroutine(FadeEffect.Fade(this.text, 1, 0, arriveTime, () => gameObject.SetActive(false)));
    }

}
