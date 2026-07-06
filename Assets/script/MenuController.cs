using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void selectScene()
    {
        // 切换到游戏场景
        SceneManager.LoadScene("select");
    }
    public void OnStartQuizButtonClicked()
    {
        // 切换到游戏场景
        SceneManager.LoadScene("quiz");
    }
    public void OnStartButtonClicked()
    {
        // 切换到游戏场景
        SceneManager.LoadScene("game");
    }

    public void OnTutorialButtonClicked()
    {
        // 这里可以实现教程功能，例如加载教程场景或显示教程UI
        Debug.Log("Tutorial Button Clicked");
    }

    public void OnQuitButtonClicked()
    {
        // 退出游戏
        Debug.Log("Quit Button Clicked");
        Application.Quit(); // 在编辑器中使用 UnityEditor.EditorApplication.isPlaying = false;
    }
}