using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Liz : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float rotateSpeed = 180f;

    Rigidbody rb;
    Animator anim;

    float inputZ;
    float inputX;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // 入力取得
        inputZ = Input.GetAxisRaw("Vertical");    // ↑ ↓
        inputX = Input.GetAxisRaw("Horizontal");  // ← →

        // Animator用（アニメ切替）
        anim.SetFloat("MoveZ", inputZ);
        anim.SetFloat("MoveX", inputX);
    }

    void FixedUpdate()
    {
        // 前後移動（前方向基準）
        if (Mathf.Abs(inputZ) > 0.01f)
        {
            Vector3 move = transform.forward * inputZ * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
        }

        // 左右回転（Y軸回転）
        if (Mathf.Abs(inputX) > 0.01f)
        {
            float rotate = inputX * rotateSpeed * Time.fixedDeltaTime;
            Quaternion rot = Quaternion.Euler(0f, rotate, 0f);
            rb.MoveRotation(rb.rotation * rot);
        }
    }
}