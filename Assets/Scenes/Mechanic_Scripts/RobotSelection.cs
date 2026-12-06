using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
public class RobotSelection : MonoBehaviour
{
    public ScrapCollection scrapCollection;
    public static int selectedRobot = 0;

    public void CheapRobot()
    {
        Debug.Log("Cheap Robot clicked"); 
        if (scrapCollection.scrap >= 3)
        {
            
            selectedRobot = 0;
            SceneManager.LoadScene("touranment");
        }
    }

    public void NormalRobot()
    {
        if (scrapCollection.scrap >= 6)
        {
            selectedRobot = 1;
            SceneManager.LoadScene("touranment");
        }
    }

    public void ExpensiveRobot()
    {
        if (scrapCollection.scrap >= 11)
        {
            selectedRobot = 2;
            SceneManager.LoadScene("touranment");
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    
    
    }
}
