
using Mirror;
using UnityEngine;

public class PlayerAnimationSync : NetworkBehaviour
{
    private Animator animator;

    private bool lastSentMoving;
    private bool lastSentSprinting;

    [SyncVar(hook = nameof(OnMovingChanged))]
    private bool isMoving;

    [SyncVar(hook = nameof(OnSprintingChanged))]
    private bool isSprinting;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        ApplyAnimation(isMoving);
        ApplyRunSpeed(isSprinting);
    }

    public void SetMoving(bool moving)
    {
        if (!isLocalPlayer)
            return;

        if (lastSentMoving == moving)
            return;

        lastSentMoving = moving;

        // 로컬 애니메이션 즉시 적용
        ApplyAnimation(moving);

        // 서버에 이동 상태 전달
        CmdSetMoving(moving);
    }

    [Command]
    private void CmdSetMoving(bool moving)
    {
        isMoving = moving;
    }

    private void OnMovingChanged(bool oldValue, bool newValue)
    {
        ApplyAnimation(newValue);
    }

    private void ApplyAnimation(bool moving)
    {
        if (animator == null)
            return;

        animator.SetFloat("Speed", moving ? 1f : 0f);
    }

    // Shift 달리기 상태 동기화
    public void SetSprinting(bool sprinting)
    {
        if (!isLocalPlayer)
            return;

        if (lastSentSprinting == sprinting)
            return;

        lastSentSprinting = sprinting;

        // 로컬에서 즉시 속도 변경
        ApplyRunSpeed(sprinting);

        // 다른 플레이어에게도 동기화
        CmdSetSprinting(sprinting);
    }

    [Command]
    private void CmdSetSprinting(bool sprinting)
    {
        isSprinting = sprinting;
    }

    private void OnSprintingChanged(bool oldValue, bool newValue)
    {
        ApplyRunSpeed(newValue);
    }

    private void ApplyRunSpeed(bool sprinting)
    {
        if (animator == null)
            return;

        animator.SetFloat(
            "RunSpeedMultiplier",
            sprinting ? 2f : 1f
        );
    }

    // 기존 공격·피격 애니메이션 유지
    public void PlayAttackAnimation()
    {
        if (animator == null)
            return;

        animator.SetTrigger("Attack");
    }

    public void PlayHitAnimation()
    {
        if (animator == null)
            return;

        animator.SetTrigger("Hit");
    }

    private void Update()
    {
        if (animator == null || !isClient)
            return;

        if (!isMoving && !isLocalPlayer)
            return;

        bool moving = isLocalPlayer ? lastSentMoving : isMoving;

        if (!moving)
            return;

        AnimatorStateInfo state =
            animator.GetCurrentAnimatorStateInfo(0);

        // Run 상태가 끝나면 다시 재생
        if (state.IsName("Run") &&
            !animator.IsInTransition(0) &&
            state.normalizedTime >= 1f)
        {
            animator.Play("Run", 0, 0f);
        }
    }
}

