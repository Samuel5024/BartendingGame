using UnityEngine;
using UnityEngine.Audio;

public class OptionsMenu : MonoBehaviour
{
    private MouseLook playerMouseLook;
    private MouseLook cameraMouseLook;
    public AudioMixer audioMixer;

    private void Start()
    {
        playerMouseLook = GameObject.FindGameObjectWithTag("Player").GetComponent<MouseLook>();
        cameraMouseLook = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<MouseLook>();
    }

    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("Volume", volume);
    }

    public void SetSensitivity(float sensitivity)
    {
        playerMouseLook.sensitivityX = sensitivity;
        cameraMouseLook.sensitivityY = sensitivity;
    }
}
