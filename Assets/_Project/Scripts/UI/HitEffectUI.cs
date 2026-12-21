
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HitEffectUI : MonoBehaviour
{
    [Header("피격 UI")]
    [SerializeField] private Image hitImage;
    [SerializeField] private Sprite angelSprite;

    [Header("피격 효과")]
    [SerializeField] private float flashDuration = 0.3f;

    private Coroutine flashCoroutine;
    private bool isChaser = false;
    private bool isDeathEffectActive = false;

    private void Awake()
    {
        if (hitImage == null)
            hitImage = GetComponent<Image>();

        if (hitImage != null)
            hitImage.sprite = angelSprite;

        SetAlpha(0f);
    }

    // 술래 여부는 피격 효과 제한에만 사용
    public void SetRoleUI(bool chaser)
    {
        isChaser = chaser;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        if (hitImage != null)
            hitImage.sprite = angelSprite;

        SetAlpha(0f);
    }

    // 도망자 피격 효과
    public void Flash()
    {
        if (isChaser || isDeathEffectActive || hitImage == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetAlpha(1f);

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float alpha = 1f -
                Mathf.Clamp01(elapsed / flashDuration);

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(0f);
        flashCoroutine = null;
    }

    private void SetAlpha(float alpha)
    {
        if (hitImage == null)
            return;

        Color color = hitImage.color;
        color.a = alpha;
        hitImage.color = color;
    }

    // 사망 시 천사 효과 상시 표시
    public void ShowDeathEffect()
    {
        isDeathEffectActive = true;

        if (hitImage == null || isChaser)
            return;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        hitImage.sprite = angelSprite;
        SetAlpha(1f);
    }

    // 사망 효과 초기화
    public void HideDeathEffect()
    {
        isDeathEffectActive = false;
        SetAlpha(0f);
    }
}

