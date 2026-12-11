

using System.Collections;
using Mirror;
using Steamworks;
using TMPro;
using UnityEngine;

public class SteamNameTag : NetworkBehaviour
{
    [Header("Steam 정보")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Transform nameTagCanvas;
    [SerializeField] private SteamAvatarFace avatarFace;

    [Header("역할별 이름표 위치")]
    [SerializeField]
    private float chaserNameTagHeightOffset = 0.6f;

    private PlayerRoleSync roleSync;

    // 프리팹의 기존 이름표 위치 저장
    private Vector3 originalNameTagLocalPosition;

    // 역할 변경 확인용
    private bool? lastIsChaser = null;

    [SyncVar(hook = nameof(OnSteamIdChanged))]
    private ulong steamId;

    private Coroutine nameLoadCoroutine;

    private void Awake()
    {
        roleSync = GetComponent<PlayerRoleSync>();

        if (nameTagCanvas != null)
        {
            originalNameTagLocalPosition =
                nameTagCanvas.localPosition;
        }
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        // 자기 화면에서는 자기 닉네임 숨기기
        if (nameTagCanvas != null)
            nameTagCanvas.gameObject.SetActive(false);

        if (!SteamManager.Initialized)
        {
            Debug.LogWarning(
                "[SteamNameTag] Steam 초기화 실패"
            );
            return;
        }

        ulong mySteamId =
            SteamUser.GetSteamID().m_SteamID;

        CmdSetSteamId(mySteamId);
    }

    [Command]
    private void CmdSetSteamId(ulong id)
    {
        steamId = id;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        RefreshName();
        RefreshAvatar();

        UpdateNameTagPosition();
    }

    private void RefreshAvatar()
    {
        if (avatarFace == null || steamId == 0)
            return;

        avatarFace.SetSteamAvatar(steamId);
    }

    private void OnSteamIdChanged(
        ulong oldId,
        ulong newId)
    {
        RefreshName();
        RefreshAvatar();
    }

    private void RefreshName()
    {
        if (nameText == null)
            return;

        if (nameLoadCoroutine != null)
            StopCoroutine(nameLoadCoroutine);

        nameLoadCoroutine =
            StartCoroutine(LoadName());
    }

    private IEnumerator LoadName()
    {
        nameText.text = "Loading...";

        // Steam 초기화 대기
        float timeout = 5f;

        while (!SteamManager.Initialized &&
               timeout > 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (!SteamManager.Initialized ||
            steamId == 0)
        {
            nameText.text = "Player";
            yield break;
        }

        CSteamID id = new CSteamID(steamId);

        if (id == SteamUser.GetSteamID())
        {
            nameText.text =
                SteamFriends.GetPersonaName();

            yield break;
        }

        // 상대 Steam 프로필 정보 요청
        SteamFriends.RequestUserInformation(
            id,
            false
        );

        timeout = 10f;

        while (timeout > 0f)
        {
            string nickname =
                SteamFriends.GetFriendPersonaName(id);

            if (!string.IsNullOrEmpty(nickname) &&
                nickname != "[unknown]")
            {
                nameText.text = nickname;
                yield break;
            }

            timeout -= Time.deltaTime;

            yield return new WaitForSeconds(0.5f);
        }

        nameText.text = "Player";
    }

    // 역할에 따라 이름표 높이 변경
    private void UpdateNameTagPosition()
    {
        if (nameTagCanvas == null ||
            roleSync == null)
        {
            return;
        }

        bool isChaser = roleSync.IsChaser;

        // 역할이 바뀌지 않았다면 다시 계산하지 않음
        if (lastIsChaser.HasValue &&
            lastIsChaser.Value == isChaser)
        {
            return;
        }

        lastIsChaser = isChaser;

        // 기존 이름표 위치를 기준으로 계산
        Vector3 newPosition =
            originalNameTagLocalPosition;

        // 술래일 경우에만 높이 증가
        if (isChaser)
        {
            newPosition.y +=
                chaserNameTagHeightOffset;
        }

        nameTagCanvas.localPosition = newPosition;

        Debug.Log(
            $"[SteamNameTag] 역할: " +
            $"{(isChaser ? "Chaser" : "Runner")}, " +
            $"이름표 위치: {newPosition}"
        );
    }

    private void LateUpdate()
    {
        if (nameTagCanvas == null)
            return;

        // 역할별 이름표 높이 갱신
        UpdateNameTagPosition();

        // 자기 화면에서는 이름표 회전 처리 불필요
        if (isLocalPlayer)
            return;

        Camera cam = null;

        // 현재 클라이언트가 조종하는
        // 플레이어의 카메라 찾기
        if (NetworkClient.localPlayer != null)
        {
            cam = NetworkClient.localPlayer
                .GetComponentInChildren<Camera>(true);
        }

        if (cam == null ||
            !cam.isActiveAndEnabled)
        {
            return;
        }

        // 각 플레이어의 화면에서
        // 닉네임이 정면을 향하도록 회전
        nameTagCanvas.rotation =
            cam.transform.rotation;
    }
}
