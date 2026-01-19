using TMPro;
using UnityEngine;

public class LevelUpOption : MonoBehaviour
{
    [SerializeField] string optionName;
    [SerializeField] TextMeshProUGUI optionNameText;
    
    [SerializeField] AttributeModification attributeModifications;

    public string _optionName => optionName;
    
    public AttributeModification _attributeModifications => attributeModifications;

    public void SetupOption(AttributeModification modifier)
    {
        attributeModifications = modifier;
        optionName = modifier.GetModificationName();

        //Update UI elements to match the optionName
        optionNameText.text = optionName;
    }

    public void ApplyOption()
    {
        PlayerStats.Instance.BuffAttribute(attributeModifications);
        LevelUpOptionGenerator.Instance.HideLevelUpOptions();
    }
}