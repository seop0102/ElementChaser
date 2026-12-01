using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(PlayerPrisonRescue))]
public class PrisonRescueUI : MonoBehaviour
{
    [Header("UI 연결")]
    [SerializeField] private Canvas rescueCanvas;
    [SerializeField] private RectTransform rescuePanel;
    [SerializeField] private Image progressImage;

    [Header("화면 표시")]
    [SerializeField]
    private Vector2 screenOffset =
        new Vector2(0f, -70f);

    [SerializeField, Min(0.1f)]
    private float uiScale = 0.65f;

    private PlayerPrisonRescue rescue;
    private Camera viewCamera;
    private readonly Plane[] viewPlanes = new Plane[6];

    private void Awake()
    {
        rescue = GetComponent<PlayerPrisonRescue>();

        if (rescueCanvas == null ||
            rescuePanel == null ||
            progressImage == null)
        {
            Debug.LogError(
                "PrisonRescueUI: UI 참조를 모두 연결해 주세요.",
                this);

            if (rescueCanvas != null)
                rescueCanvas.enabled = false;

            enabled = false;
            return;
        }

        rescueCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        rescueCanvas.enabled = false;

        progressImage.type = Image.Type.Filled;
        progressImage.fillMethod = Image.FillMethod.Radial360;
        progressImage.fillOrigin = (int)Image.Origin360.Top;
        progressImage.fillClockwise = true;
        progressImage.fillAmount = 0f;
    }

    private void LateUpdate()
    {
        // 이 컴퓨터의 로컬 플레이어에게만 표시한다.
        if (!rescue.isLocalPlayer)
        {
            rescueCanvas.enabled = false;
            return;
        }

        NetworkPrison target = rescue.UITarget;

        if (target == null)
        {
            rescueCanvas.enabled = false;
            return;
        }

        viewCamera = FindLocalCamera();

        if (viewCamera == null)
        {
            rescueCanvas.enabled = false;
            return;
        }

        // 가까운 감옥이 화면의 시야 범위에 있는지 검사한다.
        Bounds cageBounds = new Bounds(
            target.GroundPosition
                + Vector3.up * (target.CageSize.y * 0.5f),
            target.CageSize);

        GeometryUtility.CalculateFrustumPlanes(
            viewCamera, viewPlanes);

        if (!GeometryUtility.TestPlanesAABB(
                viewPlanes, cageBounds))
        {
            rescueCanvas.enabled = false;
            return;
        }

        // 감옥 위치와 관계없이 화면 중앙 근처에 배치한다.
        rescuePanel.anchorMin = new Vector2(0.5f, 0.5f);
        rescuePanel.anchorMax = new Vector2(0.5f, 0.5f);
        rescuePanel.pivot = new Vector2(0.5f, 0.5f);

        rescuePanel.anchoredPosition3D =
            new Vector3(screenOffset.x, screenOffset.y, 0f);

        rescuePanel.localRotation = Quaternion.identity;
        rescuePanel.localScale = Vector3.one * uiScale;

        progressImage.gameObject.SetActive(
            rescue.IsShowingProgress);

        progressImage.fillAmount = rescue.UIProgress;
        rescueCanvas.enabled = true;
    }

    private Camera FindLocalCamera()
    {
        Camera[] cameras =
            GetComponentsInChildren<Camera>(true);

        foreach (Camera camera in cameras)
        {
            if (camera.isActiveAndEnabled &&
                camera.targetTexture == null)
            {
                return camera;
            }
        }

        return null;
    }

    private void OnDisable()
    {
        if (rescueCanvas != null)
            rescueCanvas.enabled = false;
    }
}