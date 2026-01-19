using TMPro;
using UnityEngine;

public class StatPanelManager : MonoBehaviour
{

    [Header("Health")]
    [SerializeField] private TextMeshProUGUI healthText; 
    [Header("Armor")]
    [SerializeField] private TextMeshProUGUI armorText; 
    [Header("Damage")]
    [SerializeField] private TextMeshProUGUI damageText; 
    [Header("Crit Chance")]
    [SerializeField] private TextMeshProUGUI critChanceText; 
    [Header("Experience")]
    [SerializeField] private TextMeshProUGUI experienceText; 
    [Header("Level")]
    [SerializeField] private TextMeshProUGUI levelText; 
    [Header("Gold")]
    [SerializeField] private TextMeshProUGUI goldText; 

    private PlayerStats playerStats;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = PlayerStats.Instance;
        StartCoroutine(UpdateStatsRoutine());
    }

    private System.Collections.IEnumerator UpdateStatsRoutine()
    {
        while (true)
        {
            UpdateStats();
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void UpdateStats()
    {
        healthText.text = $"{playerStats.CurrentHealth} / {playerStats.MaxHealth}";
        armorText.text = $"{playerStats.Armor}";
        damageText.text = $"{playerStats.AttackDamage}";
        critChanceText.text = $"{playerStats.CritChance}%";
        experienceText.text = $"{playerStats.experiencePoints} ";
        levelText.text = $"{playerStats.currentLevel}";
        goldText.text = $"{playerStats.gold}";
    }
}
