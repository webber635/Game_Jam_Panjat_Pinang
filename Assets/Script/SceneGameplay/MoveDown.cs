using UnityEngine;

public class MoveDown : MonoBehaviour
{
    [Header("Kecepatan Tambahan (Opsional)")]
    public float extraSpeed = 0f; // Biarkan 0 untuk objek biasa

    void Update()
    {
        // Kecepatan global + kecepatan ekstra objek ini
        float currentSpeed = GameManager.instance.globalSpeed + extraSpeed;

        transform.Translate(Vector3.down * currentSpeed * Time.deltaTime);

        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }
}