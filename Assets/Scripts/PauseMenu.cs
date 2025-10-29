using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : StartMenuController
{
    private bool isPaused = false;              //tracks game pause state
   public GameObject pauseScreen;               //Refrence to UI panel
    void Update()
    {
         if(Input.GetButtonDown("Pause"))      //Checks to see if pause button is pressed mapped to pause in settings escape
        {
            if(isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
                
            }
        }
    }

    public void PauseGame()                 //Pauses game and time
    {
        Time.timeScale = 0;
        isPaused = true;
        pauseScreen.SetActive(true);
    }

    public void ResumeGame()                //Resumes game and time
    {
        Time.timeScale = 1;
        isPaused = false;
        pauseScreen.SetActive(false);
    }

    protected override void onStartClick()  //Restart button
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
