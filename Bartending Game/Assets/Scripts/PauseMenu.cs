using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject pauseMenuUI;
    public GameObject optionsMenuUI;
    private MouseLook playerLook;
    private MouseLook cameraLook;

    private void Start()
    {
        playerLook = GameObject.FindGameObjectWithTag("Player").GetComponent<MouseLook>();
        cameraLook = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<MouseLook>();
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
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;

        playerLook.working = false;
        cameraLook.working = false;
        playerLook.lockCursor = false;
        cameraLook.lockCursor = false;
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
        
        playerLook.working = true;
        cameraLook.working = true;
        playerLook.lockCursor = true;
        cameraLook.lockCursor = true;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void GoToOptions()
    {
        optionsMenuUI.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    public void BackButton()
    {
        optionsMenuUI.SetActive(false);
        pauseMenuUI.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
