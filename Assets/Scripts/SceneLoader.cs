using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
    }

    public void StartTutorial()
    {
        TutorialController.ResetLessons();
        LoadScene("TutorialScene");
    }

    public void RetryLesson()
    {
        LoadScene("TutorialScene");
    }

    public void NextLesson()
    {
        TutorialController.AdvanceLesson();
        RetryLesson();
    }

    public void TogglePause() => GameManager.Instance.TogglePause();

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
