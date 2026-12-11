using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;

    public Image fadePanel;
    public float fadeDuration = 1f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded; // ?? hook scene load
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // ?? Find new FadePanel in the loaded scene
        GameObject panelObj = GameObject.Find("FadePanel");

        if (panelObj != null)
        {
            fadePanel = panelObj.GetComponent<Image>();
            fadePanel.color = new Color(0, 0, 0, 0); // reset alpha
        }
        else
        {
            Debug.LogWarning("FadePanel not found in scene: " + scene.name);
        }
    }

    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(0, 1);

        SceneManager.LoadScene(sceneName);

        // wait one frame so new scene loads
        yield return null;

        yield return Fade(1, 0);
    }

    IEnumerator Fade(float from, float to)
    {
        if (fadePanel == null) yield break;

        float t = 0f;
        Color c = fadePanel.color;

        while (t < fadeDuration)
        {
            if (fadePanel == null) yield break; // ?? safety check

            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / fadeDuration);
            fadePanel.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }

        fadePanel.color = new Color(c.r, c.g, c.b, to);
    }
}

