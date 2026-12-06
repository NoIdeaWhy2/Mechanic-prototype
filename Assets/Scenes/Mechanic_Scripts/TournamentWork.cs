using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;


public class TournamentWork : MonoBehaviour

{
    public static int currentlevel = 1;
    public GameObject[] enemyPrefabs;
    public GameObject[] playerPrefabs;
    public Transform[] enemySpawnPoints;
    public Transform[] playerSpawnPoints;
    public Transform player;
    private GameObject currentEnemy;
    public CinemachineCamera tournamentCamera;
    public GameObject victoryScreen;
    public GameObject gameOverScreen; 
    void Start()
{
        GameObject selectedPlayer = Instantiate(
    playerPrefabs[RobotSelection.selectedRobot],

       playerSpawnPoints[currentlevel - 1].position,
       playerSpawnPoints[currentlevel - 1].rotation);

        Destroy(player.gameObject);
        player = selectedPlayer.transform;
        tournamentCamera.Follow = player; 
        SpawnEnemy();
}
    void SpawnEnemy()
    {
        currentEnemy = Instantiate (enemyPrefabs[currentlevel - 1],
             enemySpawnPoints[currentlevel - 1].position,
             enemySpawnPoints[currentlevel - 1].rotation);

    

    currentEnemy.GetComponent<EnemyMovement>().player = player;



    }

    

    void Update()
    {
        if (player == null)
        {
            gameOverScreen.SetActive(true);
            enabled = false;
            return;
        }

        if (currentEnemy == null && player !=null)
        {

            Debug.Log("Tournament won");
            enabled = false;

            if (currentlevel < enemyPrefabs.Length) 
            {
                currentlevel++;
                SceneManager.LoadScene("Junkyard");

            }
            else
            {
                victoryScreen.SetActive(true); 
            }
        }
    }
}
