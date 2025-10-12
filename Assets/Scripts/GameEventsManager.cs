using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEventsManager : MonoBehaviour
{
    public AudioClip mainMenuAudio;
    public AudioClip mainGameAudio;
    public static GameEventsManager global;

    private void Awake()
    {
        if (global != null && global != this)
        {
            Destroy(gameObject);
            return;
        }
        global = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Main Menu")
            AudioManager.global.PlaySoundtrack(mainMenuAudio);
        else if (SceneManager.GetActiveScene().name == "Game")
            AudioManager.global.PlaySoundtrack(mainGameAudio);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    public void LoadScene(string name)
    {
        StartCoroutine(LoadSceneAsync(name));
    }
    IEnumerator LoadSceneAsync(string name)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(name);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Main Menu")
            AudioManager.global.PlaySoundtrack(mainMenuAudio);
        else if (scene.name == "Game")
            AudioManager.global.PlaySoundtrack(mainGameAudio);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
