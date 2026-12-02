using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Main";
    private bool loading = false;

    public void PlayGame()
    {
        if (loading) return;
        loading = true;
        StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        Time.timeScale = 1f;
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeToBlack();
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitter le jeu");
        Application.Quit();
    }
}