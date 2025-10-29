using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{

    public static UI instance;

    [SerializeField] private GameObject gameOverUI; 
    [Space]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI KillCountText;
    [SerializeField] private GameObject victoryUI;


    private int killCount;                                      //Tracks Kills in run

    private void Awake()                                        //Runs game time when gamescene starts
    {
        instance = this;
        Time.timeScale = 1;
    }

    private void Update()                                       //Updates on screen timer
    {
        timerText.text = Time.timeSinceLevelLoad.ToString("F1");

    }

    public void ShowGameOverUI()                               //Slows down time while showing game over UI
    {
        Time.timeScale = .5f;
        gameOverUI.SetActive(true);
    }
    

    public void ShowVictoryUI()                                //Shows game over UI
{
    Time.timeScale = 0f;
    victoryUI.SetActive(true);
}


    public void RestardLevel()                                //restart level logic
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }

    public void AddKillCount()                               //updates the displayed text and updates kill count after each kill
    {
        killCount++;
        KillCountText.text = killCount.ToString();
    }
}
