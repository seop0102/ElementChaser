
using UnityEngine;
using System.Collections;

// 타일 등급
public enum TileGrade
{
    Normal,
    Enhanced
}

public class Tile : MonoBehaviour
{
    [Header("Tile Settings")]
    public ElementType type;
    public TileGrade grade;
    
    // 타일 등급에 따른 필요 포인트
    public int RequiredPoints
    {
        get
        {
            return grade == TileGrade.Enhanced ? 2 : 1;
        }
    }

    private Renderer tileRenderer;
    private Material originalMaterial;
    private Coroutine warningCoroutine;

    private void Awake()
    {
        tileRenderer = GetComponent<Renderer>();

        if (tileRenderer != null)
            originalMaterial = tileRenderer.sharedMaterial;
    }

    public void StartWarning(Material[] warningMaterials, float duration, float interval)
    {
        if (tileRenderer == null || warningMaterials == null || warningMaterials.Length == 0)
            return;

        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(
            WarningRoutine(warningMaterials, duration, interval)
        );
    }

    private IEnumerator WarningRoutine(
        Material[] warningMaterials,
        float duration,
        float interval)
    {
        float elapsed = 0f;
        int materialIndex = 0;

        while (elapsed < duration)
        {
            tileRenderer.sharedMaterial = warningMaterials[materialIndex];

            materialIndex = (materialIndex + 1) % warningMaterials.Length;

            yield return new WaitForSeconds(interval);
            elapsed += interval;
        }

        // 원래 타일 Material 복구
        tileRenderer.sharedMaterial = originalMaterial;
        warningCoroutine = null;
    }


    public void StopWarning()
    {
        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
            warningCoroutine = null;
        }

        if (tileRenderer != null)
            tileRenderer.sharedMaterial = originalMaterial;
    }
}
