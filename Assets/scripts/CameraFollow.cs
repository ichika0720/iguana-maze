using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("追従対象")]
    public Transform target;

    [Header("カメラオフセット")]
    public Vector3 offset = new Vector3(0, 2, -4);

    [Header("追従設定")]
    public float positionSmoothTime = 0.12f; // 位置補間の滑らかさ
    public float rotationSmoothTime = 0.12f; // 回転補間の滑らかさ

    private Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        // オフセットを少し回転に追従させる場合（Y軸のみ）
        Vector3 desiredPosition = target.position + Quaternion.Euler(0, target.eulerAngles.y, 0) * offset;

        // 位置を滑らかに補間
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, positionSmoothTime);

        // 回転を滑らかにプレイヤー方向へ
        Vector3 lookDirection = target.position - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmoothTime);
        }
    }
}