/*using UnityEngine;

public class GameplayCameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 4, -8);
    public float followSpeed = 10f;

    void LateUpdate()
    {
        Vector3 targetPosition = player.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }
}
*/
using UnityEngine;

public class GameplayCameraFollow : MonoBehaviour
{
    public Transform player;
    // Increased offset to better fit Mario model size
    public Vector3 offset = new Vector3(0, 5, -10);
    public float followSpeed = 10f;

    [HideInInspector] public bool followEnabled = false;

    void LateUpdate()
    {
        if (!followEnabled || player == null) return;

        Vector3 targetPosition = player.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }
    void OnEnable()
{
    Camera cam = GetComponent<Camera>();
    if (cam != null)
        cam.enabled = true;
}

}

