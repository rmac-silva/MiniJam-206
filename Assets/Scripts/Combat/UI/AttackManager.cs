///-----------------------------------------------------
/// AttackManager.cs
/// Manages which attack option is selected and handles input for selecting attacks
///-----------------------------------------------------

using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;


public class AttackOptionManager : MonoBehaviour {

    public static AttackOptionManager Instance;

    [SerializeField] List<CombatOption> optionEntries = new List<CombatOption>();
    
    [SerializeField] Ability specialAbility;

    public bool IsBeingShown => GetComponent<Image>().enabled;

    private int selectedIndex = 0;

    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ResetState()
    {
        selectedIndex = 0;

        //Hide my background
        GetComponent<Image>().enabled = false;

        //Sanity check, hide the ability entries
        HideCombatOptions();

        //Select the first entry (Attack) by default
        foreach (var entry in optionEntries)
        {
            entry.SetCursorSelected(false);
        }
    }

    public void UseSelectedAttack()
    {
        //Depending on the selected entry, call a different function in BattleManager
        CombatOption selectedAction = optionEntries[selectedIndex];

        if(!selectedAction._canInteract)
        {
            //TODO Create a popup "Can't use this ability" on player sprite location
            PopupManager.Instance.CreatePopup("Cannot use this ability now!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position,Color.red, 2f);

            //Play failure sound
            SoundManager.Instance.PlayFailedAction();
            return;
        }
        //Play enter sound
        SoundManager.Instance.PlayClickSFX();
        switch(selectedAction._entryType)
        {
            case CombatOptionType.Attack:
                BattleManager.Instance.Attack();
                break;
            case CombatOptionType.WeaponAbility:
                //Just show the abilities, since the player only clicked "Weapon Ability" to show the list
                HideCombatOptions();
                break;
            case CombatOptionType.Flee:
                BattleManager.Instance.Flee();
                break;
            case CombatOptionType.SpecialAbility:
                BattleManager.Instance.UseSpecialAbility(specialAbility);
                break;
        }
    }

    public void UseWeaponAbility(Ability ability)
    {
        BattleManager.Instance.UseAbility(ability);

        //After using the ability, hide the weapon abilities panel and return to main attack options
        ShowCombatOptions();
    }

    public void MoveCursorUp()
    {
        //De-select current entry
        optionEntries[selectedIndex].SetCursorSelected(false);

        //Move index up
        selectedIndex--;

        //Wrap around if needed
        if(selectedIndex < 0)
        {
            selectedIndex = optionEntries.Count - (HasSpecialAbility() ? 1 : 2);
        }   

        //Select new entry
        optionEntries[selectedIndex].SetCursorSelected(true);

        //Play sfx
        SoundManager.Instance.PlaySelectSFX();
    }

    public void MoveCursorDown()
    {
        //De-select current entry
        optionEntries[selectedIndex].SetCursorSelected(false);

        //Move index down
        selectedIndex++;

        //Wrap around if needed
        if(selectedIndex >= (HasSpecialAbility() ? optionEntries.Count : optionEntries.Count -1))
        {
            selectedIndex = 0;
        }   

        //Select new entry
        optionEntries[selectedIndex].SetCursorSelected(true);

        //Play sfx
        SoundManager.Instance.PlaySelectSFX();
    }

    public bool HasSpecialAbility()
    {
        return specialAbility != null && specialAbility.abilityType != AbilityType.None && specialAbility.abilityType == AbilityType.Eat;
    }


    /// <summary>
    /// Assign special ability according to artefact carried
    /// </summary>
    /// <param name="newSpecial"></param>
    public void AssignSpecialAbility(Ability newSpecial)
    {
        Debug.Log("Assigned special ability: " + (newSpecial != null ? newSpecial.abilityVisualName : "None"));
        specialAbility = newSpecial;
    }

    private void HideCombatOptions()
    {
        //Activate the weapon abilities panel
        WeaponAbilityManager.Instance.ShowWeaponAbilities();

        //Hide the main attack options
        for(int i = 0; i < optionEntries.Count; i++)
        {
            optionEntries[i].ToggleActionVisibility(false);
        }

        //Hide my background
        GetComponent<Image>().enabled = false;
    }

    public void ShowCombatOptions()
    {
        
        //Enable my background
        GetComponent<Image>().enabled = true;

        //Show the main attack options, enabling or disabling the special ability option if it exists
        foreach (var entry in optionEntries)
        {
            if(entry._entryType == CombatOptionType.SpecialAbility && HasSpecialAbility())
            {
                entry.ToggleActionVisibility(true);
                entry.SetOptionName(specialAbility.abilityVisualName);

                if(specialAbility.IsOnCooldown(BattleManager.Instance._turnCount))
                {
                    entry.DisableAction(true);
                } else
                {
                    entry.DisableAction(false);
                }

            }

            if(entry._entryType == CombatOptionType.SpecialAbility && !HasSpecialAbility())
            {
                entry.ToggleActionVisibility(false);
                entry.SetOptionName("No Special Ability");
            }

            if(entry._entryType != CombatOptionType.SpecialAbility)
            {
                entry.ToggleActionVisibility(true);
                entry.SetCursorSelected(false);
            }
        }

        //Set the cursor to the first option
        selectedIndex = 0;

        optionEntries[selectedIndex].SetCursorSelected(true);
    }

}