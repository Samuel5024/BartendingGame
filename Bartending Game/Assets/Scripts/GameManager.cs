using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool levelCompleted = false;
    public bool LevelCompleted => levelCompleted;
    public GameObject completeLevelUI;
    private MouseLook playerLook;
    private MouseLook cameraLook;
    
    private void Start()
    {
        playerLook = GameObject.FindGameObjectWithTag("Player").GetComponent<MouseLook>();
        cameraLook = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<MouseLook>();
    }
    public void FinishLevel()
    {
        levelCompleted = true;
        Time.timeScale = 0f;
        completeLevelUI.SetActive(true);

        playerLook.working = false;
        cameraLook.working = false;
        playerLook.lockCursor = false;
        cameraLook.lockCursor = false;
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}
