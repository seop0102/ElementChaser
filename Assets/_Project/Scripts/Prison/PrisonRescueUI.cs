using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerPrisonRescue))]
public class PrisonRescueUI : MonoBehaviour
{
    [Header("UI 연결")]
    [SerializeField] private Canvas rescueCanvas;
    [SerializeField] private Image progressImage;

    [Header("감옥 앞 표시 위치")]
    [SerializeField] private float frontOffset = 0.25f;
    [SerializeField] private float displayHeight = 1.2f;

    [Header("화면에서 보이는 크기")]
    [SerializeField] private float referenceScale = 0.01f;
    [SerializeField] private float referenceDistance = 10f;

    private PlayerPrisonRescue rescue;
    private Camera viewCamera;

    private void Awake()
    {
        rescue = GetComponent<PlayerPrisonRescue>();

        if (rescueCanvas == null || progressImage == null)
        {
            Debug.LogError(
                "PrisonRescueUI: Canvas와 Progress Image를 연결해 주세요.",
                this);
            enabled = false;
            return;
        }

        rescueCanvas.renderMode = RenderMode.WorldSpace;
        rescueCanvas.enabled = false;

        progressImage.type = Image.Type.Filled;
        progressImage.fillMethod = Image.FillMethod.Radial360;
        progressImage.fillOrigin = (int)Image.Origin360.Top;
        progressImage.fillClockwise = true;
        progressImage.fillAmount = 0f;
    }

    private void LateUpdate()
    {
        NetworkPrison target = rescue.UITarget;

        // 다른 플레이어의 안내 UI는 내 화면에 표시하지 않는다.
        if (!rescue.isLocalPlayer || target == null)
        {
            rescueCanvas.enabled = false;
            return;
        }

        if (viewCamera == null)
            viewCamera = Camera.main;

        if (viewCamera == null)
        {
            rescueCanvas.enabled = false;
            return;
        }

        // 카메라 쪽 감옥 면을 '앞'으로 삼는다.
        Vector3 towardCamera =
            viewCamera.transform.position - target.GroundPosition;

        towardCamera.y = 0f;

        if (towardCamera.sqrMagnitude < 0.001f)
            towardCamera = Vector3.back;

        towardCamera.Normalize();

        Vector3 halfSize = target.CageSize * 0.5f;

        // 사각형 감옥의 카메라 방향 외곽까지 거리.
        float xDistance = Mathf.Abs(towardCamera.x) > 0.001f
            ? halfSize.x / Mathf.Abs(towardCamera.x)
            : float.PositiveInfinity;

        float zDistance = Mathf.Abs(towardCamera.z) > 0.001f
            ? halfSize.z / Mathf.Abs(towardCamera.z)
            : float.PositiveInfinity;

        float edgeDistance = Mathf.Min(xDistance, zDistance);

        Vector3 position = target.GroundPosition
            + towardCamera * (edgeDistance + frontOffset)
            + Vector3.up * displayHeight;

        float depth = Vector3.Dot(
            position - viewCamera.transform.position,
            viewCamera.transform.forward);

        if (depth <= 0f)
        {
            rescueCanvas.enabled = false;
            return;
        }

        Transform canvasTransform = rescueCanvas.transform;
        canvasTransform.position = position;
        canvasTransform.rotation = viewCamera.transform.rotation;

        float scale;

        if (viewCamera.orthographic)
        {
            scale = referenceScale
                * (viewCamera.orthographicSize / 5f);
        }
        else
        {
            float fovRatio =
                Mathf.Tan(viewCamera.fieldOfView
                    * 0.5f * Mathf.Deg2Rad)
                / Mathf.Tan(30f * Mathf.Deg2Rad);

            scale = referenceScale
                * (depth / referenceDistance)
                * fovRatio;
        }

        canvasTransform.localScale = Vector3.one * scale;

        progressImage.gameObject.SetActive(
            rescue.IsShowingProgress);

        progressImage.fillAmount = rescue.UIProgress;
        rescueCanvas.enabled = true;
    }

    private void OnDisable()
    {
        if (rescueCanvas != null)
            rescueCanvas.enabled = false;
    }
}