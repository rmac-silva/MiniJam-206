using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatVisualizer : MonoBehaviour
{
    public static PlayerStatVisualizer Instance { get; private set; }
    [SerializeField] private GameObject healthTextHolder;
    private TextMeshProUGUI healthText;
    [SerializeField] private GameObject abilityPointTextHolder;
    private TextMeshProUGUI abilityPointText;

    void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start() {
        healthText = healthTextHolder.GetComponent<TextMeshProUGUI>();
        abilityPointText = abilityPointTextHolder.GetComponent<TextMeshProUGUI>();
        ShowUI(false);
    }

    public void UpdatePlayerUI()
    {
        healthText.text = $"HP\n{PlayerStats.Instance.CurrentHealth} / {PlayerStats.Instance.MaxHealth}";
        abilityPointText.text = $"AP\n{PlayerStats.Instance.CurrentAbilityPoints} / {PlayerStats.Instance.MaxAbilityPoints}";
    }

    

    public void ShowUI(bool show)
    {
        if (healthTextHolder == null || abilityPointTextHolder == null) return;

        if(show)
        {
            //Show background image
            GetComponent<Image>().enabled = true;

            //Show health and ability point texts
            healthTextHolder.SetActive(true);
            abilityPointTextHolder.SetActive(true);

            UpdatePlayerUI();
        }
        else
        {
            //Hide background image
            GetComponent<Image>().enabled = false;

            //Hide health and ability point texts
            healthTextHolder.SetActive(false);
            abilityPointTextHolder.SetActive(false);
        }
    }
}
