using System;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    public static AbilityManager Instance;
    private EnemyStats enemyStats;
    private PlayerStats playerStats;

    private void Awake() {
        
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start() {
        enemyStats = EnemyStats.Instance;
        playerStats = PlayerStats.Instance;
    }

    public void UseAbility(Ability ability)
    {
        Debug.Log("Using ability: " + ability.abilityVisualName);
        if(ability == null || ability.abilityType == AbilityType.None)
        {
            Debug.LogWarning("AbilityManager: Tried to use a null ability!");
            return;
        }

        // Execute immediately so BattleManager can evaluate death/turn transitions in the same frame
        switch (ability.abilityType)
        {
            case AbilityType.DeepStrike: DeepStrike(); break;
            case AbilityType.PreciseShot: PreciseShot(); break;
            case AbilityType.Bonk: Bonk(); break;
            case AbilityType.MagicMissile: MagicMissile(); break;
            case AbilityType.DivineSmite: DivineSmite(); break;
            case AbilityType.HolyPrayer: HolyPrayer(); break;
            case AbilityType.RibPierce: RibPierce(); break;
            case AbilityType.MidasTouch: MidasTouch(); break;
            case AbilityType.Cry: Cry(); break;
            case AbilityType.HugSomeone: HugSomeone(); break;
            case AbilityType.Rot: Rot(); break;
            case AbilityType.BreatheIntensly: BreatheIntensly(); break;
            case AbilityType.StunningBlow: StunningBlow(); break;
            case AbilityType.RallyingCry: RallyingCry(); break;
            case AbilityType.Eat: Eat(); break;
            case AbilityType.HealEndOfStage: HealEndOfStage(); break;
            case AbilityType.Diaper: Diaper(); break;
            default:
                Debug.LogWarning($"AbilityManager: No handler for ability type {ability.abilityType}");
                break;
        }
    }

    private void DeepStrike()
    {
        //Deal double damage to enemy
        Debug.Log("Using Deep Strike Ability");

        int damage = playerStats.AttackDamage * 2;

        
        PopupManager.Instance.CreatePopup($"You land a heavy strike for {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow);
        StatTracker.Instance.RecordDamageDealt(damage);
        enemyStats.DamageEnemy(damage);
    

    }

    private void PreciseShot()
    {
        //Deals normal damage with 50% increased crit chance
        Debug.Log("Using Precise Shot Ability");
        int damage = playerStats.AttackDamage;
        bool isCritical = UnityEngine.Random.value <= (playerStats.CritChance + 0.5f);
        if (isCritical)
        {
            damage = damage * 2;
        }
        PopupManager.Instance.CreatePopup($"Your precise shot hits for {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow);
        enemyStats.DamageEnemy(damage);
        StatTracker.Instance.RecordDamageDealt(damage);
        
    }

    private void Bonk()
    {
        //Bonk deals normal damage but stuns for 1 turn
        Debug.Log("Using Bonk Ability");
        int damage = playerStats.AttackDamage;
        PopupManager.Instance.CreatePopup($"You Bonked for {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow);
        StatTracker.Instance.RecordDamageDealt(damage);
        enemyStats.DamageEnemy(damage);
        enemyStats.StunEnemy(1);
    }

    private void MagicMissile()
    {
        //Deals double damage with no chance to crit
        Debug.Log("Using Magic Missile Ability");
        int damage = playerStats.AttackDamage * 2;
        PopupManager.Instance.CreatePopup($"Magic Missile hits for {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow);
        StatTracker.Instance.RecordDamageDealt(damage);
        enemyStats.DamageEnemy(damage);
    }

    private void DivineSmite()
    {
        //Divine smite deals triple damage
        Debug.Log("Using Divine Smite Ability");
        int damage = playerStats.AttackDamage * 3;
        float critRoll = UnityEngine.Random.value;
        if(critRoll <= playerStats.CritChance)
        {
            damage = damage * 2;
        }
        PopupManager.Instance.CreatePopup($"Divine Smite hits for {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow);
        StatTracker.Instance.RecordDamageDealt(damage);
        enemyStats.DamageEnemy(damage);
    }

    private void HolyPrayer()
    {
        //Heals for 20% of max health
        Debug.Log("Using Holy Prayer Ability");
        int healAmount = playerStats.MaxHealth / 5;
        playerStats.Heal(healAmount);
        PopupManager.Instance.CreatePopup($"Holy Prayer heals you for {healAmount}!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow);
        
    }

    private void RibPierce()
    {
        Debug.Log("Using Rib Pierce Ability");
        //Normal damage but increases crit chance by 80% 
        int damage = playerStats.AttackDamage;
        bool isCritical = UnityEngine.Random.value <= (playerStats.CritChance + 0.8f);
        if (isCritical)
        {
            damage = damage * 2;
            
        }

        PopupManager.Instance.CreatePopup($"Your rib pierce hits for {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        StatTracker.Instance.RecordDamageDealt(damage);
        enemyStats.DamageEnemy(damage);
    }

    private void MidasTouch()
    {
        Debug.Log("Using Midas Touch Ability");
        int damage = playerStats.AttackDamage;

        //Deal normal damage and give gold equal to damage dealt
        PopupManager.Instance.CreatePopup($"Midas Touch deals {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        StatTracker.Instance.RecordDamageDealt(damage);
        enemyStats.DamageEnemy(damage);
        playerStats.AddGold(20);
        PopupManager.Instance.CreatePopup($"You gain {20} gold!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position + new Vector3(0,0.5f,0), Color.yellow,4f);
    }

    private void Cry()
    {
        Debug.Log("Using Cry Ability");
        
        bool shouldHeal = UnityEngine.Random.value <= 0.20f;
        if (shouldHeal)
        {
            int healAmount = playerStats.MaxHealth / 10;

            //Also gives +5 armor 
            AttributeModification mod = new AttributeModification();
            mod.attributeType = AttributeType.Armor;
            mod.modificationType = ModificationType.Flat;
            mod.value = 5;
            playerStats.BuffAttribute(mod);

            playerStats.Heal(healAmount);
            PopupManager.Instance.CreatePopup($"You cry and heal for {healAmount}!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        }
        else
        {
            PopupManager.Instance.CreatePopup($"You cry but nothing happens...", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        }
    }

    private void HugSomeone()
    {
        Debug.Log("Using Hug Someone Ability");

        bool shouldHeal = UnityEngine.Random.value <= 0.05f;

        if(shouldHeal)
        {
            int healAmount = playerStats.MaxHealth;
            playerStats.Heal(healAmount);
            PopupManager.Instance.CreatePopup($"Your hug is reciprocated! You heal for {healAmount}!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        }
        else
        {
            PopupManager.Instance.CreatePopup($"You hug someone... It feels, nice..", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        }
    }


    private void Rot()
    {
        Debug.Log("Using Rot Ability");
        
        //Deals double damage with 40% chance to stun for 1 turn
        int damage = playerStats.AttackDamage * 2;
        bool isStun = UnityEngine.Random.value <= 0.4f;
        if (isStun)
        {
            enemyStats.StunEnemy(1);
        }

        StatTracker.Instance.RecordDamageDealt(damage);
        PopupManager.Instance.CreatePopup($"Your breath deals {damage} damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
        enemyStats.DamageEnemy(damage);
    }

    private void BreatheIntensly()
    {
        Debug.Log("Using Breathe Intensly Ability");
        //Deals double damage with 80% chance to stun for 1 turn

        

        //Reduce player's max hp by 50% for the rest of time
        AttributeModification mod = new AttributeModification();
        mod.attributeType = AttributeType.Health;
        mod.modificationType = ModificationType.Percentage;
        mod.value = -50;
        playerStats.BuffAttribute(mod);
        enemyStats.StunEnemy(5);

        PopupManager.Instance.CreatePopup($"Your breath stuns the enemy for 5 turns! However you feel ill...", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
    }

    private void StunningBlow()
    {
        Debug.Log("Using Stunning Blow Ability");
        PopupManager.Instance.CreatePopup($"You stun {enemyStats.name} for three turns!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.white,4f);

        enemyStats.StunEnemy(3);
    }


    private void Eat()
    {
        Debug.Log("Using Eat Ability");
        int damage = playerStats.AttackDamage / 2;

        //Deal half damage and heal for that much
        PopupManager.Instance.CreatePopup($"Mmmm tasty...", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.red,4f);

        enemyStats.DamageEnemy(damage);
        playerStats.Heal(damage);
    }

    private void RallyingCry()
    {
        //Gives you +5 Attack flat damage mod
        Debug.Log("Using Rallying Cry Ability");
        AttributeModification mod = new AttributeModification();
        mod.attributeType = AttributeType.AttackDamage;
        mod.modificationType = ModificationType.Flat;
        mod.value = 5;

        playerStats.BuffAttribute(mod);
        PopupManager.Instance.CreatePopup($"+5 Attack Damage!", PlayerSpriteManager.Instance.GetPopupLocation().transform.position, Color.yellow,4f);
    }

    private void HealEndOfStage()
    {
        //This won't be called during combat
    }
    private void Diaper()
    {
        //This won't be called during combat
    }

    

    

}

[Serializable]
public class Ability
{
    [Tooltip("The name of the ability as shown to players")]
    public string abilityVisualName;

    [Tooltip("The description of the ability as shown to players")]
    public string abilityDescription;

    [Tooltip("The cooldown")]
    public int abilityCooldown = 0;
    public int turnUsed = -1;

    [Tooltip("The action point cost to use this ability")]
    public int APCost;
    [Tooltip("This will be used to identify the ability in code")]
    public AbilityType abilityType;

    public bool IsOnCooldown(int currentTurn)
    {
        if(abilityCooldown <= 0)
        {
            return false;
        }

        if(turnUsed < 0)
        {
            return false;
        }

        return (currentTurn - turnUsed) < abilityCooldown;
    }
}

[Serializable]
public enum AbilityType
{
    None,
    DeepStrike, // (Done)
    PreciseShot, // (Done)
    Bonk, // (Done)
    MagicMissile, // (Done)
    DivineSmite,// (Done)
    HolyPrayer,// (Done)
    RibPierce,// (Done)
    MidasTouch,// (Done)
    Cry,// (Done)
    HugSomeone,
    Rot,
    BreatheIntensly,
    StunningBlow,
    RallyingCry,
    
    
    Eat,
    HealEndOfStage,
    Diaper,
    


}