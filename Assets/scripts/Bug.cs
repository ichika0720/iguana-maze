using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Bug : MonoBehaviour
{
    public int points = 10;
    public float heightOffset = 0.25f;

    private bool collected = false;
    private Collider bugCollider;

    protected virtual void Awake()
    {
        bugCollider = GetComponent<Collider>();
        bugCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
         if (other.attachedRigidbody == null) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        // 念のため即無効化（多重判定防止）
        if (bugCollider != null)
            bugCollider.enabled = false;

        OnCollected();
        Destroy(gameObject);
    }

    /// <summary>
    /// 取得時の処理（派生クラスで上書き可能）
    /// </summary>
    protected virtual void OnCollected()
    {
        GameManager.Instance.AddBug();
    }
}