using Mirror;
using UnityEngine;

// 힐팩 신규 생성 위치와 바닥 유지 조건 검사
// 생성될때 유효한 바닥이 아니면 불가함
// 이후에 바닥이 사라지거나 감옥이 생기면 자동으로 제거됨
public static class HealPackPlacement
{
    public static bool TryGetSpawnPosition(
        Tile tile,
        Vector3 candidatePosition,
        SphereCollider pickupShape,
        out Vector3 position)
    {
        position = default;

        if (!IsGroundValid(tile)
            || pickupShape == null
            || !(pickupShape.radius > 0f)
            || float.IsInfinity(pickupShape.radius))
        {
            return false;
        }

        BoxCollider groundCollider = tile.GetComponent<BoxCollider>();
        Bounds bounds = groundCollider.bounds;

        // 후보 좌표에서 해당 타일 윗면 확인
        Vector3 rayOrigin = new Vector3(
            candidatePosition.x,
            bounds.max.y + 0.1f,
            candidatePosition.z);

        Ray ray = new Ray(rayOrigin, Vector3.down);

        if (!groundCollider.Raycast(ray, out RaycastHit hit, bounds.size.y + 0.2f)
            || Vector3.Dot(hit.normal, Vector3.up) < 0.9f)
        {
            return false;
        }

        Vector3 scale = pickupShape.transform.lossyScale;

        float largestScale = Mathf.Max(
            Mathf.Abs(scale.x),
            Mathf.Max(Mathf.Abs(scale.y),Mathf.Abs(scale.z)));

        float radius = pickupShape.radius * largestScale;

        Vector3 center = hit.point + pickupShape.transform.TransformVector(pickupShape.center);

        // 획득 영역에 벽, 감옥, 플레이어, 다른 힐팩이 겹치는지 검사
        Collider[] overlaps = Physics.OverlapSphere(
            center,
            radius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide);

        foreach (Collider overlap in overlaps)
        {
            ItemWallInstance wall = overlap.GetComponentInParent<ItemWallInstance>();

            if (wall != null && !wall.IsRemoved)
            {
                return false;
            }

            if (overlap.GetComponentInParent<NetworkPrison>() != null
                || overlap.GetComponentInParent<PlayerHealth>() != null
                || overlap.GetComponentInParent<NetworkHealPack>() != null)
            {
                return false;
            }
        }

        position = hit.point;
        return true;
    }

    // 생성된 후 바닥이 사라졌거나 감옥이 생겼는지 검사
    public static bool IsGroundValid(Tile tile)
    {
        if (!NetworkServer.active
            || tile == null
            || !tile.isActiveAndEnabled)
        {
            return false;
        }

        BoxCollider groundCollider = tile.GetComponent<BoxCollider>();

        if (groundCollider == null
            || !groundCollider.enabled
            || groundCollider.isTrigger)
        {
            return false;
        }

        foreach (NetworkIdentity identity in NetworkServer.spawned.Values)
        {
            if (identity == null)
            {
                continue;
            }

            NetworkPrison prison = identity.GetComponent<NetworkPrison>();

            if (prison != null && prison.ServerTile == tile)
            {
                return false;
            }
        }

        return true;
    }
}