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
    // Updated offset: Higher (6) and further back (-12) for better visibility
    // If you see the camera 'inside' the player, this number needs to be larger negative Z
    public Vector3 offset = new Vector3(0, 6, -12);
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

