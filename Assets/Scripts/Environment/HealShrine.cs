using UnityEngine;

public class HealShrine : MonoBehaviour
{
    public bool isInteractable = false;
    private SpriteRenderer sr;
    private WaveManager waveManager;
    public GameObject activeVisuals; 

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        waveManager = FindFirstObjectByType<WaveManager>();
        
        // Start disabled
        SetState(false);
    }

    void Update()
    {  
        if (isInteractable && Input.GetKeyDown(KeyCode.E))
        {
            // Check distance to player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && Vector2.Distance(transform.position, player.transform.position) < 2.0f)
            {
                ActivateShrine();
            }
        }
    }

    public void SetState(bool active)
    {
        isInteractable = active;
        if (active)
        {
           
        }

        if (activeVisuals != null)
        {
            activeVisuals.SetActive(active);
        }
    }

    void ActivateShrine()
    {
        // Heal Player
        if (PlayerHealth.Instance != null) 
        {
             // Accessing player health directly
             PlayerHealth ph = FindFirstObjectByType<PlayerHealth>();
             if(ph != null) ph.HealFull();
        }

        // Start Next Wave
        if (waveManager != null)
        {
            waveManager.StartNextWaveManual();
        }

        // Disable self
        SetState(false);
    }
}