using Mirror;
using UnityEngine;

// 동기화된 요구 원소에 맞는 힐팩 외형 표시
[DisallowMultipleComponent]
[RequireComponent(typeof(NetworkHealPack))]
public sealed class HealPackVisual : NetworkBehaviour
{
    [Tooltip("물 원소를 요구할 때 표시할 모델")]
    [SerializeField] private GameObject _waterVisual;

    [Tooltip("불 원소를 요구할 때 표시할 모델")]
    [SerializeField] private GameObject _fireVisual;

    [Tooltip("풀 원소를 요구할 때 표시할 모델")]
    [SerializeField] private GameObject _grassVisual;

    [Tooltip("바람 원소를 요구할 때 표시할 모델")]
    [SerializeField] private GameObject _windVisual;

    private NetworkHealPack _healPack;

    private void Awake()
    {
        this._healPack = this.GetComponent<NetworkHealPack>();
        this.HideAll();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        this.HideAll();

        // 요구 원소는 생성 전에 정해지며, 이 시점에는 동기화가 완료됨
        GameObject visual = null;

        switch (this._healPack.RequiredElement)
        {
            case ElementType.Water:
                visual = this._waterVisual;
                break;

            case ElementType.Fire:
                visual = this._fireVisual;
                break;

            case ElementType.Grass:
                visual = this._grassVisual;
                break;

            case ElementType.Wind:
                visual = this._windVisual;
                break;
        }

        if (visual == null)
        {
            Debug.LogError($"힐팩 외형을 연결하세요: {this._healPack.RequiredElement}",this);
            return;
        }

        visual.SetActive(true);
    }

    public override void OnStopClient()
    {
        this.HideAll();

        base.OnStopClient();
    }

    private void HideAll()
    {
        SetModelVisible(this._waterVisual, false);
        SetModelVisible(this._fireVisual, false);
        SetModelVisible(this._grassVisual, false);
        SetModelVisible(this._windVisual, false);
    }

    private static void SetModelVisible(GameObject model, bool isVisible)
    {
        if (model != null)
        {
            model.SetActive(isVisible);
        }
    }
}