using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{

    public static BattleManager Instance;

    [Header("UI References")]
    [SerializeField] Image BattleBackgroundImage;
    [SerializeField] GameObject PlayerSpriteManagerImage;
    [SerializeField] GameObject PlayerControlsObject;
    [SerializeField] Image OutlineImage;
    [SerializeField] EnemySpriteManager EnemySpriteManager;

    private AttackOptionManager attackOptionManager;
    private WeaponAbilityManager weaponAbilityManager;




    [Header("Enemy Variables")]
    EnemyInfo currentEnemy;
    EnemyStats enemyStats;

    [Header("Player Variables")]
    private PlayerStats playerStats;

    [Header("Combat Variables")]
    [SerializeField] private bool inBattle = false;
    private bool playerTurn = true;
    private bool hasAttacked = false;
    private int turnCount = 0;
    public int _turnCount => turnCount;

    [Header("Properties")]
    public bool IsInBattle => inBattle;
    public int CurrentAP => playerStats.CurrentAbilityPoints;

    [Header("Unity Events")]
    public UnityEvent onEnemyKilled, onPlayerDeath, onPlayerFlee;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = PlayerStats.Instance;
        attackOptionManager = AttackOptionManager.Instance;
        weaponAbilityManager = WeaponAbilityManager.Instance;
        enemyStats = EnemyStats.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (inBattle && playerTurn)
        {
            ManageInputs();
        }
    }

    private void ManageInputs()
    {
        //Wasd to move cursor down and up
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (attackOptionManager.IsBeingShown)
                attackOptionManager.MoveCursorUp();
            else if (weaponAbilityManager.IsBeingShown)
            {
                weaponAbilityManager.MoveCursorUp();
            }
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            if (attackOptionManager.IsBeingShown)
            {
                attackOptionManager.MoveCursorDown();
            }
            else if (weaponAbilityManager.IsBeingShown)
            {
                weaponAbilityManager.MoveCursorDown();
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            //Select current option
            if (attackOptionManager.IsBeingShown)
            {
                Debug.Log("Using selected attack");
                attackOptionManager.UseSelectedAttack();
            } else if (weaponAbilityManager.IsBeingShown)
            {
                Debug.Log("Using selected weapon ability");
                weaponAbilityManager.UseSelectedWeaponAbility();
            }

        }
    }



    public void StartEncounter(EnemyInfo enemyInfo)
    {
        Debug.Log("Starting encounter with " + enemyInfo._enemyName);

        //Set up the enemy stats based on the enemyInfo ScriptableObject
        currentEnemy = enemyInfo;
        enemyStats.LoadStats(enemyInfo);

        //Set up player stats
        SetWeaponAbilities();
        
        //Refresh ability points to full at start of combat
        playerStats.ResetAbilityPoints();
        
        //Show the UI for battles
        ShowUI(true);

        //Swap the enemy sprite to the closeup version of this enemy
        EnemySpriteManager.SetEnemyCloseupSprite(enemyInfo._enemySpriteCloseup);



        //Mark that we are in battle
        inBattle = true;
        playerTurn = true;
        hasAttacked = false;
        turnCount = 0;

        //Play battle music


    }

    private void ShowUI(bool show)
    {
        //Enable battle background and outline images
        BattleBackgroundImage.enabled = show;
        PlayerSpriteManagerImage.SetActive(show);
        OutlineImage.enabled = show;
        PlayerControlsObject.SetActive(show);

        //Show enemy sprite
        EnemySpriteManager.TogglePokemonHoverField(show);
        EnemySpriteManager.ClearEnemySprite();

        //Tell the attack option manager to show
        if (show)
        {
            attackOptionManager.ShowCombatOptions();
        }

        //Enable/Disable both enemy and player stats
        PlayerStatVisualizer.Instance.ShowUI(show);
        EnemyStatVisualizer.Instance.ShowUI(show);
    }

    public void UseAbility(Ability ability)
    {
        //Handle using an ability in battle
        Debug.Log("Using ability: " + ability.abilityVisualName);
        playerTurn = false;
        hasAttacked = true;

        //TODO - Deduct ability points, apply ability effects
        playerStats.UseAbilityPoints(ability.APCost);

        //Contact ability manager to perform the action since they will all be hardcoded for now
        AbilityManager.Instance.UseAbility(ability);

        //Process enemy turn after special ability
        //If player died, end combat
        if (playerStats.CurrentHealth <= 0)
        {
            Debug.Log("Player has been defeated!");
            Invoke("LoseEncounter", .10f); //Add a slight delay before losing
            return;
        }

        //If monster died end combat
        if (enemyStats.CurrentHealth <= 0)
        {
            Debug.Log("Enemy defeated!");
            Invoke("WinEncounter", .10f); //Add a slight delay before winning
            return;
        }

        Invoke("EnemyTurn", .10f); //Add a slight delay before enemy turn
    }

    public void UseSpecialAbility(Ability ability)
    {
        //Handle using a special ability in battle
        Debug.Log("Using special ability: " + ability.abilityVisualName);
        playerTurn = false;
        hasAttacked = true;

        //Deduct ability points
        playerStats.UseAbilityPoints(ability.APCost);

        //Contact ability manager to perform the action since they will all be hardcoded for now
        AbilityManager.Instance.UseAbility(ability);

        //Process enemy turn after special ability
        //If player died, end combat
        if (playerStats.CurrentHealth <= 0)
        {
            Debug.Log("Player has been defeated!");
            Invoke("LoseEncounter", .10f); //Add a slight delay before losing
            return;
        }

        //If monster died end combat
        if (enemyStats.CurrentHealth <= 0)
        {
            Debug.Log("Enemy defeated!");
            Invoke("WinEncounter", .10f); //Add a slight delay before winning
            return;
        }

        Invoke("EnemyTurn", .10f); //Add a slight delay before enemy turn
    }

    public void Attack()
    {
        Debug.Log("Player attacks for " + playerStats.AttackDamage + " damage");

        //Play enter sound
        SoundManager.Instance.PlayPlayerAttackSFX();

        playerTurn = false;
        hasAttacked = true;

        float critRoll = Random.Range(0f, 100f);
        int damage = playerStats.AttackDamage;

        if (critRoll < playerStats.CritChance)
        {
            damage = damage * 2;
            Debug.Log("Critical Hit!");
        }
        
        PopupManager.Instance.CreatePopup($"You dealt {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.white,isWorldPosition:true);
        StatTracker.Instance.RecordDamageDealt(damage);
        bool defeated = enemyStats.DamageEnemy(damage);

        if (defeated)
        {
            Debug.Log("Enemy defeated!");
            Invoke("WinEncounter", .10f); //Add a slight delay before winning
            return;
        }

        Invoke("EnemyTurn", .10f); //Add a slight delay before enemy turn
    }

    private void WinEncounter() {
        Debug.Log("Enemy defeated!");
        EndEncounter(true);
    }

    public void Flee()
    {
        playerTurn = false;
        if (!hasAttacked)
        {
            //50% chance to flee 
            if (Random.value < 0.5f)
            {
                Debug.Log("Flee successful");
                PopupManager.Instance.CreatePopup($"You fled successfully!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.red, 2f);
                SoundManager.Instance.PlayFleeSFX();
                EndEncounter(false);
            }
            else
            {
                Debug.Log("Flee failed");
                PopupManager.Instance.CreatePopup($"You couldn't escape!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.red, 2f);
                SoundManager.Instance.PlayFailedAction();

                EnemyTurn();
                hasAttacked = true;
            }
        }
        else
        {
            //25% chance to flee if already attacked
            if (Random.value < 0.25f)
            {
                Debug.Log("Flee successful");
                PopupManager.Instance.CreatePopup($"You fled successfully!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.red, 2f);
                SoundManager.Instance.PlayFleeSFX();
                EndEncounter(false);
            }
            else
            {
                Debug.Log("Flee failed");
                PopupManager.Instance.CreatePopup($"You couldn't escape!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.red, 2f);
                SoundManager.Instance.PlayFailedAction();
                EnemyTurn();
            }
        }
    }

    public void EnemyTurn()
    {
        // Safety: if enemy is already dead (e.g., ability resolved between turns), end encounter
        if (enemyStats.CurrentHealth <= 0)
        {
            WinEncounter();
            return;
        }

        turnCount++;
        if (enemyStats.IsStunned())
        {
            Debug.Log("Enemy is stunned and skips its turn!");
            PopupManager.Instance.CreatePopup($"Stunned...", EnemySpriteManager.transform.position, Color.yellow, 2f);
            //Return to player turn
            playerTurn = true;

            //Update UI
            PlayerStatVisualizer.Instance.UpdatePlayerUI();
            EnemyStatVisualizer.Instance.UpdateEnemyUI();
            return;
        }
        else
        {
            //Add a bit of delay here, or play an animation
            Debug.Log("Enemy attacks for " + enemyStats.AttackPower + " damage");
            bool defeated = playerStats.TakeDamage(enemyStats.AttackPower);
            int damageDealt = enemyStats.AttackPower - playerStats.Armor;
            if(damageDealt < 0) {
                damageDealt = 0;
            }
            //Play enemy attack sound
            SoundManager.Instance.PlayEnemyAttackSFX(currentEnemy._enemyName);
            SoundManager.Instance.PlayPlayerDefendSFX();
            PopupManager.Instance.CreatePopup($"Enemy dealt {damageDealt} damage!", EnemySpriteManager.transform.position, Color.red, 2f);

            if (defeated)
            {
                if(PlayerInventory.Instance.HasDiaperEquipped()) {

                    Debug.Log("Player survived due to Diaper!");
                    PopupManager.Instance.CreatePopup($"Uh oh... Poopie", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.green, 2f);
                    playerStats.Heal(playerStats.MaxHealth); //Heal 1 HP instead of dying
                    SoundManager.Instance.PlayPoopieSFX();
                    PlayerInventory.Instance.ConsumeDiaperCharge();
                } else {
                    Debug.Log("Player has been defeated!");
                Invoke("LoseEncounter", .10f); //Add a slight delay before losing
                return;
                }
            
            }
            

            //Return to player turn
            playerTurn = true;

            //Update UI
            PlayerStatVisualizer.Instance.UpdatePlayerUI();
            EnemyStatVisualizer.Instance.UpdateEnemyUI();
        }
    }

    private void LoseEncounter()
    {
        Debug.Log("Player has been defeated!");
        EndEncounter(false);
    }

    public void EndEncounter(bool victory = true)
    {
        Debug.Log("Ending encounter");

        attackOptionManager.ResetState();
        weaponAbilityManager.ResetState();

        //Hide the UI
        ShowUI(false);

        //Disable player controls
        inBattle = false;
        playerTurn = false;

        if (victory)
        {
            //Add experience
            SoundManager.Instance.PlayFanfare();
            StartCoroutine(playerStats.AddExperience(currentEnemy._experiencePoints));
            playerStats.AddGold(currentEnemy._goldReward);
            StatTracker.Instance.RecordEnemyDefeated();
            onEnemyKilled.Invoke();
        }
        else
        {
            //Disable battle UI
            ShowUI(false);

            if (playerStats.CurrentHealth <= 0)
            {
                Debug.Log("Player has died.");
                SoundManager.Instance.PlayPlayerDeathSFX();
                StatTracker.Instance.ShowStats(); //For now just advance to next floor on death
            }
            else
            {
                onPlayerFlee.Invoke();
            }
        }
    }

    public void SetWeaponAbilities()
    {
        
        weaponAbilityManager.AssignWeaponAbilities(playerStats.weaponAbilities);

        //Assign the special combat ability
        attackOptionManager.AssignSpecialAbility(playerStats.specialCombatAbility);
    }

    public string GetEnemyName() {
        return currentEnemy._enemyName;
    }

    
}

