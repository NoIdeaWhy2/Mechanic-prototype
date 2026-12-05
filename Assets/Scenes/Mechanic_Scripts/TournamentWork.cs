using UnityEngine;
using UnityEngine.SceneManagement;



public class TournamentWork : MonoBehaviour

{
    public static int currentlevel = 1;
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;
    public Transform player;
    private GameObject currentEnemy;


    void Start()
{
    SpawnEnemy();
}
    void SpawnEnemy()
    {
        currentEnemy = Instantiate(
            enemyPrefabs[currentlevel - 1],
            spawnPoint.position,
            spawnPoint.rotation

    );

    currentEnemy.GetComponent<EnemyMovement>().player = player;



    }

    

    void Update()
    {
        if (currentEnemy == null && player !=null)
        {

            Debug.Log("Tournament won");
            enabled = false; 

            if (currentlevel <3)
            {
                currentlevel++;
                SceneManager.LoadScene("Junkyard");

            }
        }
    }
}
