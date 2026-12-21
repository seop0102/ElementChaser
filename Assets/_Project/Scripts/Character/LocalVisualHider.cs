
using Mirror;
using UnityEngine;

public class LocalVisualHider : NetworkBehaviour
{
    [Header("로컬에서 숨길 장식")]
    [SerializeField] private GameObject angelHalo;
    [SerializeField] private GameObject devilHorns;

    [Header("로컬에서 숨길 Steam 프로필")]
    [SerializeField] private SkinnedMeshRenderer faceRenderer;

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        // 자기 캐릭터의 장식만 숨김
        HideRenderers(angelHalo);
        HideRenderers(devilHorns);

        // 자기 캐릭터의 얼굴 렌더러 숨김
        if (faceRenderer != null)
            faceRenderer.enabled = false;

        Debug.Log("[LocalVisualHider] 로컬 장식 및 프로필 숨김 완료");
    }

    private void HideRenderers(GameObject target)
    {
        if (target == null)
            return;

        Renderer[] renderers =
            target.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = false;
        }
    }
}
