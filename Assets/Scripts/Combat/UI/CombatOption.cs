using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum CombatOptionType
{
    Attack,
    WeaponAbility,
    Flee,
    SpecialAbility,
    Back
}

public class CombatOption : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject cursor;
    [SerializeField] private TextMeshProUGUI optionNameText;

    [Header("Settings")]
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color disabledColor = Color.white;
    [SerializeField] private CombatOptionType entryType;

    [Header("States")]
    private bool cursorVisible = false;
    [SerializeField] private bool canInteract = false; //Disabled because of out of ability points or not assigned etc...
    public bool _canInteract => canInteract;

    public CombatOptionType _entryType => entryType;


    /// <summary>
    /// Used when the player is moving the cursor up and down
    /// </summary>
    /// <param name="selected"></param>
    public void SetCursorSelected(bool selected)
    {
        if(selected)
        {
            cursor.SetActive(true);
        
            

            //Play sound effect of switching selection
        }  else
        {
            cursor.SetActive(false);
        }

        cursorVisible = selected;
    }

    
    /// <summary>
    /// Disables or enables the action completely, hiding it
    /// </summary>
    /// <param name="enabled"></param>
    public void ToggleActionVisibility(bool enabled)
    {
        if(enabled)
        {
            optionNameText.gameObject.SetActive(true);
            canInteract = true;
            
        } else
        {
            optionNameText.gameObject.SetActive(false);
            
        }
    }

    /// <summary>
    /// Used when out of ability points for example
    /// </summary>
    /// <param name="disabled"></param>
    public void DisableAction(bool disabled)
    {
        if(disabled)
        {
            
            optionNameText.color = disabledColor;
            canInteract = false;
        } else
        {
            
            optionNameText.color = activeColor;
            canInteract = true;
        }

        

    }

    /// <summary>
    /// Used only for weapon abilities, since their names are dynamic
    /// </summary>
    /// <param name="newName"></param>
    public void SetOptionName(string newName)
    {
        optionNameText.text = newName;
    }


}
