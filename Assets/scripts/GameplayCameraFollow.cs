using UnityEngine;

public class GameplayCameraFollow : MonoBehaviour
{
    public Transform player;
    public Transform cameraGameplayPoint;

    public float followSpeed = 10f;

    private Vector3 dynamicOffset;
    [HideInInspector] public bool followEnabled = false;

    void Start()
    {
        if (player == null || cameraGameplayPoint == null)
        {
            Debug.LogError("Player or Camera_Gameplay_Point is missing!");
            return;
        }

        
        dynamicOffset = cameraGameplayPoint.position - player.position;

        
        transform.position = cameraGameplayPoint.position;
        transform.rotation = cameraGameplayPoint.rotation;

        followEnabled = true;
    }

    void LateUpdate()
    {
        if (!followEnabled || player == null) return;

        Vector3 targetPosition = player.position + dynamicOffset;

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


/*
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
*/
