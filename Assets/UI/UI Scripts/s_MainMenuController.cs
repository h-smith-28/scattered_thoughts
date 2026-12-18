using UnityEngine;
using UnityEngine.SceneManagement;

public class s_MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("sc_SampleScene");
    }


    public void ExitGame()
    {
        Application.Quit();
    }
}
