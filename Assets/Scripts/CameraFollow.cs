using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform player;      // a játékos
    public float smoothSpeed = 0.125f; // kamera mozgásának simasága
    public Vector3 offset;        // kamera eltolása a playerhez képest

    void LateUpdate()
    {
        if (player == null) return;

        // a kívánt pozíció = player + offset
        Vector3 desiredPosition = new Vector3(player.position.x + offset.x, player.position.y + offset.y, transform.position.z);
        // sima átmenet
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}

