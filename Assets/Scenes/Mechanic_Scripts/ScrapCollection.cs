using UnityEngine;
using TMPro; 
public class ScrapCollection : MonoBehaviour
{
    public int scrap = 0;
    public TMP_Text scraptext;
    public JunkyardTimer junkyardTimer; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    
        void OnCollisionEnter2D(Collision2D collision)
        {
        if (junkyardTimer.timeRemaining > 0 && collision.gameObject.CompareTag("Scrap"))
        {
                scrap += 1;
            scraptext.text = "scrap: " + scrap;
                Destroy(collision.gameObject);
                Debug.Log("scrap; " + scrap);
            }

        }
     
}
