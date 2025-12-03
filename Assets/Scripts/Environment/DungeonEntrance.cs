using UnityEngine;
using UnityEngine.SceneManagement;

public class DungeonEntrance : MonoBehaviour
{
    public string dungeonSceneName = "Dungeon";
    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        // We check distance directly here
        float dist = Vector2.Distance(transform.position, player.position);
        
        if (dist < 8.0f) 
        {
            // When we are in range
            if (Input.GetKeyDown(KeyCode.E))
            {
                EnterDungeon();
            }
        }
    }

    void EnterDungeon()
    {
        SceneManager.LoadScene(dungeonSceneName);
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 8.0f);
    }
}