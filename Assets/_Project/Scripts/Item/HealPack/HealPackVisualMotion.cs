using Mirror;
using UnityEngine;

// 힐팩 외형만 공중에서 둥둥 떠있게[
public sealed class HealPackVisualMotion : MonoBehaviour
{
    [Tooltip("위아래로 움직이는 높이")]
    [SerializeField, Min(0f)]
    private float _amplitude = 0.1f;

    [Tooltip("움직임이 한 번 반복되는 시간")]
    [SerializeField, Min(0.1f)]
    private float _cycleDuration = 2f;

    private NetworkHealPack _healPack;
    private Vector3 _initialPosition;

    private void Awake()
    {
        this._initialPosition = this.transform.localPosition;

        this._healPack = this.GetComponentInParent<NetworkHealPack>();

        if (this._healPack == null)
        {
            Debug.LogError("힐팩의 Visual에 연결하세요", this);
            this.enabled = false;
        }
    }

    private void Update()
    {
        if (this._healPack == null
            || (!this._healPack.isServer && !this._healPack.isClient))
        {
            return;
        }

        float duration = Mathf.Max(0.1f, this._cycleDuration);

        double time = NetworkTime.time + this._healPack.netId * 0.37d;

        float progress = (float)((time % duration) / duration);

        float offset = Mathf.Sin( progress * Mathf.PI * 2f) * this._amplitude;

        Vector3 position = this._initialPosition;
        position.y += offset;

        this.transform.localPosition = position;
    }
}