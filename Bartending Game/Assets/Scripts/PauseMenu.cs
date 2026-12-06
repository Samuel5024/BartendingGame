using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject pauseMenuUI;
    private MouseLook playerLook;
    private MouseLook cameraLook;
    private MouseLook working;
    private bool playerLookWasWorking;
    private bool cameraLookWasWorking;
    private bool playerCursorWasLocked;
    private bool cameraCursorWasLocked;

    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerLook = playerObj.GetComponent<MouseLook>();
        }

        GameObject cameraObj = GameObject.FindWithTag("MainCamera");
        if (cameraObj != null)
        {
            cameraLook = cameraObj.GetComponent<MouseLook>();
        }

        if (playerLook == null || cameraLook == null)
        {
            Debug.LogWarning($"PauseMenu could not find both MouseLook components. Player: {playerLook != null}, Camera: {cameraLook != null}");
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        if (GameIsPaused)
        {
            SetCameraPaused(true);
        }
    }

    private void Pause()
    {
        Debug.Log("The game is paused");
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;

        playerLookWasWorking = playerLook != null && playerLook.working;
        cameraLookWasWorking = cameraLook != null && cameraLook.working;
        playerCursorWasLocked = playerLook != null && playerLook.lockCursor;
        cameraCursorWasLocked = cameraLook != null && cameraLook.lockCursor;
        SetCameraPaused(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Resume()
    {
        Debug.Log("The game is resumed");
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;

        if (playerLook != null)
        {
            playerLook.working = playerLookWasWorking;
            playerLook.lockCursor = playerCursorWasLocked;
        }

        if (cameraLook != null)
        {
            cameraLook.working = cameraLookWasWorking;
            cameraLook.lockCursor = cameraCursorWasLocked;
        }

        Cursor.visible = !(playerCursorWasLocked || cameraCursorWasLocked);
    }

    private void SetCameraPaused(bool paused)
    {
        if (playerLook != null)
        {
            playerLook.working = !paused && playerLookWasWorking;
            playerLook.lockCursor = !paused && playerCursorWasLocked;
        }

        if (cameraLook != null)
        {
            cameraLook.working = !paused && cameraLookWasWorking;
            cameraLook.lockCursor = !paused && cameraCursorWasLocked;
        }
    }
}
