using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    
    
    protected virtual void onStartClick()                           //Starts game when start button is clicked
    {
        SceneManager.LoadScene("GameScene");
    }
    
    public void onExitClick()                                       //Closes out the program
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}
