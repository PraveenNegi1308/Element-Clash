
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [Header("Background Music")]
    [SerializeField] AudioSource bgmSource;

    [Header("Button Sound Effects")]
    [SerializeField] AudioClip buttonClickSound;

    void Start()
    {
        // Play background music
        if (bgmSource != null)
        {
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void StartGame()
    {
        

        // Wait until sound finishes
        Invoke(nameof(LoadGame), buttonClickSound.length);
    }

    void LoadGame()
    {
        // Fade transition to GameScene
        FadeManager.Instance.FadeToScene("GameScene");
    }

    public void QuitGame()
    {
      

        // Quit after sound finishes
        Invoke(nameof(QuitApplication), buttonClickSound.length);
    }

    void QuitApplication()
    {
        Application.Quit();
    }
}
