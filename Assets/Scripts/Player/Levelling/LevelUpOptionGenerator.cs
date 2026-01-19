using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelUpOptionGenerator : MonoBehaviour
{
    [SerializeField] GameObject backgroundImage;
    [SerializeField] GameObject outlineImage;
    [SerializeField] TextMeshProUGUI levelUpTitleText;

    [SerializeField] List<LevelUpOption> possibleOptions = new List<LevelUpOption>();

    [SerializeField] List<LevelUpChoice> possibleModifiers = new List<LevelUpChoice>();

    public static LevelUpOptionGenerator Instance;
    public bool IsOpen => backgroundImage.activeSelf;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ShowLevelUpOptions()
    {
        

        backgroundImage.SetActive(true);
        outlineImage.SetActive(true);
        foreach(LevelUpOption option in possibleOptions)
        {
            option.gameObject.SetActive(true);
        }
        levelUpTitleText.text = $"({PlayerStats.Instance.currentLevel}) Level Up! Choose an Upgrade:";
        GenerateLevelUpOptions();
    }

    public void HideLevelUpOptions()
    {
        foreach(LevelUpOption option in possibleOptions)
        {
            option.gameObject.SetActive(false);
        }

        outlineImage.SetActive(false);
        backgroundImage.SetActive(false);
    }

    public void GenerateLevelUpOptions()
    {
        // Sample without replacement so no duplicate options appear
        List<LevelUpChoice> pool = new List<LevelUpChoice>(possibleModifiers);

        int optionsToFill = Mathf.Min(possibleOptions.Count, pool.Count);

        for (int i = 0; i < possibleOptions.Count; i++)
        {
            if (i < optionsToFill)
            {
                LevelUpChoice picked = PickWeightedChoice(pool);
                possibleOptions[i].SetupOption(picked.attributeModification);
                pool.Remove(picked);
                possibleOptions[i].gameObject.SetActive(true);
            }
            else
            {
                // Hide extra option slots if there are not enough choices
                possibleOptions[i].gameObject.SetActive(false);
            }
        }
    }

    private LevelUpChoice PickWeightedChoice(List<LevelUpChoice> pool)
    {
        if (pool.Count == 0) return null;

        float totalWeight = 0f;
        for (int i = 0; i < pool.Count; i++)
        {
            totalWeight += pool[i].weight;
        }

        if (totalWeight <= 0f)
        {
            // If all weights are zero or negative, just return the first
            return pool[0];
        }

        float roll = UnityEngine.Random.value * totalWeight;
        float cumulative = 0f;
        for (int i = 0; i < pool.Count; i++)
        {
            cumulative += pool[i].weight;
            if (roll <= cumulative)
            {
                return pool[i];
            }
        }

        return pool[pool.Count - 1];
    }
    
}

[Serializable]
public class LevelUpChoice
{
    public AttributeModification attributeModification;
    public float weight;
}
