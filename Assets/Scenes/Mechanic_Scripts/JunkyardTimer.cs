using UnityEngine;
using TMPro;
public class JunkyardTimer : MonoBehaviour
{

    public float timeRemaining = 30f;
    private bool timerRunning = true;
    public TMP_Text timerText;

    void Update()
    {
        if (timerRunning)
        {
            timeRemaining -= Time.deltaTime;

            timerText.text = "Time:" + Mathf.CeilToInt(timeRemaining);

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                timerText.text = "Time: 0";
                timerRunning = false;

                Debug.Log("Crafting");
            }
        }
    }
    }

    
    
