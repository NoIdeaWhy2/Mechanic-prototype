using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void PlayGame()
    {
        TournamentWork.currentlevel = 1;
        RobotSelection.selectedRobot = 0;
        SceneManager.LoadScene("Junkyard");
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
} 