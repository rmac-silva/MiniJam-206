using TMPro;
using UnityEngine;

public class StatTracker : MonoBehaviour
{
    public static StatTracker Instance;
    
    private float enemiesDefeated = 0;
    private float damageDealt = 0;
    private float damageTaken = 0;
    private float highestDamageDealt = 0;
    private float itemsCollected = 0;
    private float healingReceived = 0;

    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private TextMeshProUGUI enemiesDefeatedText;
    [SerializeField] private TextMeshProUGUI damageDealtText;
    [SerializeField] private TextMeshProUGUI damageTakenText;
    [SerializeField] private TextMeshProUGUI highestDamageDealtText;
    [SerializeField] private TextMeshProUGUI itemsCollectedText;
    [SerializeField] private TextMeshProUGUI healingReceivedText;
    [SerializeField] private TextMeshProUGUI floorsDescendedText;
    public bool IsShown => backgroundPanel.activeSelf;
    public void ShowStats()
    {
        backgroundPanel.SetActive(true);
        enemiesDefeatedText.text = $"Enemies Defeated:\n{enemiesDefeated}";
        damageDealtText.text = $"Damage Dealt:\n{damageDealt}";
        damageTakenText.text = $"Damage Taken:\n{damageTaken}";
        highestDamageDealtText.text = $"Dmg. Dealt (Peak):\n{highestDamageDealt}";
        itemsCollectedText.text = $"Items Collected:\n{itemsCollected}";
        healingReceivedText.text = $"Healing Received:\n{healingReceived}";
        floorsDescendedText.text = $"You Descended:\n{FloorManager.Instance.CurrentFloorLevel}";
    }

    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    public void RecordEnemyDefeated()
    {
        enemiesDefeated++;
        
    }

    public void RecordDamageDealt(float amount) //TODO - Record ability damage
    {
        damageDealt += amount;
        

        if (amount > highestDamageDealt)
        {
            highestDamageDealt = amount;
            
        }
    }

    public void RecordDamageTaken(float amount)
    {
        damageTaken += amount;
        
    }

    public void RecordItemCollected()
    {
        itemsCollected++;
        
    }

    public void RecordHealingReceived(float amount)
    {
        healingReceived += amount;
    }
    
}
