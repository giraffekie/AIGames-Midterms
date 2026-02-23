using UnityEngine;
using UnityEngine.AI;

public class BattleSystem : MonoBehaviour
{
    private bool battleActive = false;
    private Transform battleLeader;
    private string winnerMessage = "";
    private bool gamePaused = false;
    
    [Header("Battle Settings")]
    public float battleRange = 3f;
    
    void Update()
    {
        if (gamePaused) return;
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject[] leaders = GameObject.FindGameObjectsWithTag("Leader");
        
        foreach (GameObject leader in leaders)
        {
            if (player != null && leader != null)
            {
                float distance = Vector3.Distance(player.transform.position, leader.transform.position);
                
                if (distance < battleRange && !battleActive)
                {
                    FollowerCounter playerCounter = player.GetComponent<FollowerCounter>();
                    FollowerCounter leaderCounter = leader.GetComponent<FollowerCounter>();
                    
                    if (playerCounter != null && leaderCounter != null)
                    {
                        int playerCount = playerCounter.GetFollowerCount();
                        int leaderCount = leaderCounter.GetFollowerCount();
                        
                        battleActive = true;
                        battleLeader = leader.transform;
                        
                        if (playerCount > leaderCount)
                        {
                            winnerMessage = "PLAYER WINS!";
                            Time.timeScale = 0f;
                            gamePaused = true;
                        }
                        else
                        {
                            winnerMessage = "PLAYER LOSES!";
                            Time.timeScale = 0f;
                            gamePaused = true;
                        }
                    }
                }
            }
        }
    }
    
    void OnGUI()
    {
        if (gamePaused && !string.IsNullOrEmpty(winnerMessage))
        {
            float boxWidth = 400f;
            float boxHeight = 200f;
            float centerX = Screen.width / 2f - boxWidth / 2f;
            float centerY = Screen.height / 2f - boxHeight / 2f;
    
            GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
            boxStyle.fontSize = 45;
            boxStyle.alignment = TextAnchor.MiddleCenter;
            
            if (winnerMessage == "PLAYER WINS!")
            {
                boxStyle.normal.textColor = Color.green;
            }
            else
            {
                boxStyle.normal.textColor = Color.red;
            }
    
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 30;
            buttonStyle.alignment = TextAnchor.MiddleCenter;
    
            GUI.Box(new Rect(centerX, centerY, boxWidth, boxHeight), winnerMessage, boxStyle);
    
            Rect buttonRect = new Rect(centerX + 100f, centerY + 220f, 200f, 60f);
            if (GUI.Button(buttonRect, "Restart", buttonStyle))
            {
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
        }
    }
}