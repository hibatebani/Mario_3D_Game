/*
using UnityEngine;

public class CameraMenuTransition : MonoBehaviour
{
    public Camera menuCamera;
    public Camera gameplayCamera;          
    public GameplayCameraFollow gameplay;

    public Transform menuPoint;
    public Transform gameplayPoint;

    public float transitionSpeed = 2f;

    private bool transitioning = false;
    private gameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<gameManager>();

        // Initial state
        menuCamera.enabled = true;
        gameplayCamera.enabled = false;

        menuCamera.transform.position = menuPoint.position;
        menuCamera.transform.rotation = menuPoint.rotation;

        gameplay.followEnabled = false;
    }

    void Update()
    {
        if (!transitioning) return;

        menuCamera.transform.position = Vector3.Lerp(
            menuCamera.transform.position,
            gameplayPoint.position,
            Time.deltaTime * transitionSpeed
        );

        menuCamera.transform.rotation = Quaternion.Lerp(
            menuCamera.transform.rotation,
            gameplayPoint.rotation,
            Time.deltaTime * transitionSpeed
        );

        if (Vector3.Distance(menuCamera.transform.position, gameplayPoint.position) < 0.05f)
        {
            FinishTransition();
        }
    }

    void FinishTransition()
{
    transitioning = false;

    // Force-enable gameplay camera
    gameplay.gameObject.SetActive(true);

    Camera gameplayCam = gameplay.GetComponent<Camera>();
    gameplayCam.enabled = true;

    // Disable menu camera ONLY (not the GameObject)
    menuCamera.enabled = false;

    gameplay.transform.position = menuCamera.transform.position;
    gameplay.transform.rotation = menuCamera.transform.rotation;

    gameplay.followEnabled = true;

    if (gm != null)
        gm.cameraReady = true;
}


    public void StartCameraTransition()
    {
        transitioning = true;
    }
}
*/


using UnityEngine;

public class CameraMenuTransition : MonoBehaviour
{
    public Camera menuCamera;
    public Camera gameplayCamera;          
    public GameplayCameraFollow gameplay;

    public Transform menuPoint;
    public Transform gameplayPoint;

    public float transitionSpeed = 2f;

    private bool transitioning = false;
    private gameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<gameManager>();
         // Initial state
        menuCamera.enabled = true;
        gameplayCamera.enabled = false;
        // --- Auto-Fix Missing References ---
        if (menuCamera == null) menuCamera = GetComponent<Camera>();
        
        if (gameplay == null) gameplay = FindFirstObjectByType<GameplayCameraFollow>();

        // If gameplayCamera reference is missing, try to get it from gameplay script's object
        if (gameplayCamera == null && gameplay != null)
            gameplayCamera = gameplay.GetComponent<Camera>();

        // If menuPoint is missing, use current menu camera position
        if (menuPoint == null && menuCamera != null)
        {
            GameObject autoMenu = new GameObject("AutoMenuPoint");
            autoMenu.transform.position = menuCamera.transform.position;
            autoMenu.transform.rotation = menuCamera.transform.rotation;
            menuPoint = autoMenu.transform;
             Debug.Log("Auto-generated missing menuPoint");
        }
        // -----------------------------------

        // Initial state
        if (menuCamera != null) 
        {
           // menuCamera.enabled = true;
            if (menuPoint != null)
            {
                menuCamera.transform.position = menuPoint.position;
                menuCamera.transform.rotation = menuPoint.rotation;
            }
        }

         //gameplayCamera.enabled = false;

        if (gameplay != null) gameplay.followEnabled = false;
    }

    void Update()
{
    if (!transitioning) return;

    Vector3 targetPos = gameplayPoint.position;
    Quaternion targetRot = gameplayPoint.rotation;

    menuCamera.transform.position = Vector3.Lerp(
        menuCamera.transform.position,
        targetPos,
        Time.deltaTime * transitionSpeed
    );

    menuCamera.transform.rotation = Quaternion.Lerp(
        menuCamera.transform.rotation,
        targetRot,
        Time.deltaTime * transitionSpeed
    );

    if (Vector3.Distance(menuCamera.transform.position, targetPos) < 0.05f)
    {
       // menuCamera.transform.position = targetPos;
       // menuCamera.transform.rotation = targetRot;
        FinishTransition();
    }
}



  void FinishTransition()
{
    transitioning = false;

    // Force-enable gameplay camera
    gameplay.gameObject.SetActive(true);

    Camera gameplayCam = gameplay.GetComponent<Camera>();
    gameplayCam.enabled = true;

    // Disable menu camera ONLY (not the GameObject)
    menuCamera.enabled = false;

    gameplay.transform.position = menuCamera.transform.position;
    gameplay.transform.rotation = menuCamera.transform.rotation;

    gameplay.followEnabled = true;

    if (gm != null)
        gm.cameraReady = true;
}

    public void StartCameraTransition()
    {   
       
        transitioning = true;
    }
}


 
 /* 
===================================================
 old old version 
 =================================================
 using UnityEngine;

public class CameraMenuTransition : MonoBehaviour
{
    public Transform menuCameraPoint;
    public Transform gameplayCameraPoint;
    public Transform player;

    public float transitionSpeed = 2f;
    public Vector3 offset;
    public Camera gameplayCamera;

    private bool transitioning = false;
    private bool followPlayer = false;

    private gameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<gameManager>();

        transform.position = menuCameraPoint.position;
        transform.rotation = menuCameraPoint.rotation;

        followPlayer = false;
    }

    void Update()
    {
        if (!transitioning) return;

        transform.position = Vector3.Lerp(
            transform.position,
            gameplayCameraPoint.position,
            Time.deltaTime * transitionSpeed
        );

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            gameplayCameraPoint.rotation,
            Time.deltaTime * transitionSpeed
        );

        if (Vector3.Distance(transform.position, gameplayCameraPoint.position) < 0.05f)
        {
            transitioning = false;
            followPlayer = true;

            // SNAP EXACT POSITION (important)
            transform.position = gameplayCameraPoint.position;
            transform.rotation = gameplayCameraPoint.rotation;

            gm.cameraReady = true;
        }
    }

    void LateUpdate()
    {
        if (!followPlayer) return;

        // Camera follows player EXACTLY (no delay)
        transform.position = new Vector3(
            gameplayCameraPoint.position.x,
            gameplayCameraPoint.position.y,
            player.position.z + offset.z
        );

        transform.rotation = gameplayCameraPoint.rotation;
    }

   void FinishTransition()
{
    transitioning = false;

    // Copy transform so there is no jump
    gameplayCamera.transform.position = transform.position;
    gameplayCamera.transform.rotation = transform.rotation;

   
    GetComponent<Camera>().enabled = false;

    
    gameplayCamera.enabled = true;

    gameManager gm = FindFirstObjectByType<gameManager>();
    if (gm != null)
        gm.cameraReady = true;
}

void cameraReadyNotify()
{
    gameManager gm = FindFirstObjectByType<gameManager>();
    if (gm != null)
        gm.cameraReady = true;
}

    public void StartCameraTransition()
    {
        transitioning = true;
    }
}


*/