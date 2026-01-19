using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyStatVisualizer : MonoBehaviour
{
    public static EnemyStatVisualizer Instance { get; private set; }
    [SerializeField] private GameObject healthTextHolder;
    private TextMeshProUGUI healthText;
    [SerializeField] private GameObject healthbarFillImageHolder;
    [SerializeField] private GameObject healthbarFillImage;
    [SerializeField] private GameObject enemyNameHolder;
    
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color midHealthColor = Color.yellow;
    [SerializeField] private Color lowHealthColor = Color.red;

    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start() {
        healthText = healthTextHolder.GetComponent<TextMeshProUGUI>();
        
        ShowUI(false);
    }

    public void UpdateEnemyUI()
    {
        healthText.text = $"HP: {EnemyStats.Instance.CurrentHealth} / {EnemyStats.Instance.MaxHealth}";
        healthbarFillImage.GetComponent<Image>().fillAmount = EnemyStats.Instance.CurrentHealth / (float)EnemyStats.Instance.MaxHealth;

        //Update healthbar color based on percentage
        float healthPercentage = EnemyStats.Instance.CurrentHealth / (float)EnemyStats.Instance.MaxHealth;
        if (healthPercentage > 0.5f)
        {
            healthbarFillImage.GetComponent<Image>().color = Color.Lerp(midHealthColor, healthyColor, (healthPercentage - 0.5f) * 2);
        }
        else
        {
            healthbarFillImage.GetComponent<Image>().color = Color.Lerp(lowHealthColor, midHealthColor, healthPercentage * 2);
        }
        enemyNameHolder.GetComponent<TextMeshProUGUI>().text = BattleManager.Instance.GetEnemyName();
    }


    public void ShowUI(bool show)
    {
        if (healthTextHolder == null || healthbarFillImageHolder == null || enemyNameHolder == null) return;

        if(show)
        {
            
        
            UpdateEnemyUI();
        } 
        
        //Show health and ability point texts
            healthTextHolder.SetActive(show);
            healthbarFillImageHolder.SetActive(show);
            healthbarFillImage.SetActive(show);
            enemyNameHolder.SetActive(show);
    }
}
