using UnityEngine;

// 힐팩 회복, 생성 주기와 수명 설정
[CreateAssetMenu(
    fileName = "HealPackSettings",
    menuName = "ElementChaser/Item/Heal Pack/Settings")]
public sealed class HealPackSettings : ScriptableObject
{
    [Tooltip("획득에 필요한 원소 포인트")]
    [Min(1)]
    public int ElementCost = 5;

    [Tooltip("획득 시 회복량")]
    [Min(1)]
    public int HealAmount = 1;

    [Tooltip("게임 시작 후 생성 구간까지 대기 시간")]
    [Min(0f)]
    public float SpawnStartDelay = 180f;

    [Tooltip("힐팩 하나를 생성할 시간 구간")]
    [Min(0.1f)]
    public float SpawnWindowDuration = 60f;

    [Tooltip("유효 위치가 없을 때 재시도 간격")]
    [Min(0.1f)]
    public float RetryInterval = 2f;

    [Tooltip("생성 후 유지 시간")]
    [Min(0.1f)]
    public float Lifetime = 60f;
}