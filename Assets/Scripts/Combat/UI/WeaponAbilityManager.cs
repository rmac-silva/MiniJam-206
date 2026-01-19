using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponAbilityManager : MonoBehaviour
{

    public static WeaponAbilityManager Instance;

    [SerializeField] List<CombatOption> weaponAbilityOptions = new List<CombatOption>();

    List<Ability> weaponAbilities = new List<Ability>();
    public bool IsBeingShown => GetComponent<Image>().enabled;
    private int selectedIndex = 0;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AssignWeaponAbilities(List<Ability> newAbilities)
    {
        //Just assign the variable
        weaponAbilities = newAbilities;

        //On render the options will be updated accordingly
    }

    public void UseSelectedWeaponAbility()
    {
        //Depending on the selected entry, call a different function in AbilityManager
        CombatOption selectedAction = weaponAbilityOptions[selectedIndex];

        if (!selectedAction._canInteract) //Can't use this ability
        {
            //TODO Create a popup "Can't use this ability" on player sprite location
            PopupManager.Instance.CreatePopup("Cannot use this ability now!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position,Color.red, 2f);

            //Play failure sound
            SoundManager.Instance.PlayFailedAction();
            return; //Do nothing, in the future shake or play a sound or something
        }

        //Play enter sound
        SoundManager.Instance.PlayClickSFX();

        if(selectedAction._entryType == CombatOptionType.WeaponAbility)
        {
            int index = weaponAbilityOptions.IndexOf(selectedAction);

            if (index < weaponAbilities.Count)
            {
                Ability abilityToUse = weaponAbilities[index];

                // Properly go through BattleManager to deduct AP and advance turn
                BattleManager.Instance.UseAbility(abilityToUse);

                // Hide the weapon ability menu and return to main options
                HideWeaponAbilities();
            }
        }
        
        

        if (selectedAction._entryType == CombatOptionType.Back)
        {
            HideWeaponAbilities();
            return;
        }
    }

    /// <summary>
    /// Shows the weapon abilities, disabling the ones the player either can't use or doesn't have assigned
    /// </summary>
    public void ShowWeaponAbilities()
    {
        //Enable my background
        GetComponent<Image>().enabled = true;

        //Show the weapon ability options
        foreach (var entry in weaponAbilityOptions)
        {
            entry.ToggleActionVisibility(true);

            //If it's an actual ability and not the back button
            if (entry._entryType == CombatOptionType.WeaponAbility)
            {
                //Check if we have enough ability points to use this ability or if it's assigned
                int index = weaponAbilityOptions.IndexOf(entry);

                if (index == 0) //First entry is always pre-selected
                {
                    //Set the cursor to this entry
                    selectedIndex = 0;
                    entry.SetCursorSelected(true);
                }

                if (index >= weaponAbilities.Count) //Out of bounds - no ability assigned
                {
                    entry.DisableAction(true); //If we don't have enough AP or it's not assigned, grey out the text
                    entry.SetOptionName("N/A");
                    continue; //Advance to next entry
                }
                else if (weaponAbilities[index].APCost <= BattleManager.Instance.CurrentAP)
                {
                    entry.SetOptionName($" ({weaponAbilities[index].APCost}) {weaponAbilities[index].abilityVisualName}"); //Set the name of the ability
                    entry.DisableAction(false); //Enable the action
                }
                else
                {
                    entry.DisableAction(true);
                }
            }

        }

        //Set the cursor to the first option
        selectedIndex = 0;
        weaponAbilityOptions[selectedIndex].SetCursorSelected(true);
    }

    public void HideWeaponAbilities()
    {
        AttackOptionManager.Instance.ShowCombatOptions();

        //Disable my background
        GetComponent<Image>().enabled = false;

        //Deselect all entries, hide every entry
        foreach (var entry in weaponAbilityOptions)
        {
            entry.SetCursorSelected(false);
            entry.ToggleActionVisibility(false);
        }
    }

    public void MoveCursorUp()
    {
        //De-select current entry
        weaponAbilityOptions[selectedIndex].SetCursorSelected(false);

        //Move index up
        selectedIndex--;

        //Wrap around if needed
        if (selectedIndex < 0)
        {
            selectedIndex = weaponAbilityOptions.Count - 1;
        }

        //Select new entry
        weaponAbilityOptions[selectedIndex].SetCursorSelected(true);

        //Play sfx
        SoundManager.Instance.PlaySelectSFX();
    }

    public void MoveCursorDown()
    {
        //De-select current entry
        weaponAbilityOptions[selectedIndex].SetCursorSelected(false);

        //Move index down
        selectedIndex++;

        //Wrap around if needed
        if (selectedIndex >= weaponAbilityOptions.Count)
        {
            selectedIndex = 0;
        }

        //Select new entry
        weaponAbilityOptions[selectedIndex].SetCursorSelected(true);

        //Play sfx
        SoundManager.Instance.PlaySelectSFX();
    }

    public void ResetState()
    {
        //Disable my background
        GetComponent<Image>().enabled = false;

        //Deselect all entries except the first one, also hide them
        foreach (var entry in weaponAbilityOptions)
        {
            entry.SetCursorSelected(false);
            entry.ToggleActionVisibility(false);
        }

    }

}