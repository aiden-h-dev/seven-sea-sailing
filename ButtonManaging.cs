using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManaging : MonoBehaviour
{
    public void startGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
