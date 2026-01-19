using System.Collections.Generic;
using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    
    [SerializeField] List<EncounterProbability> possibleEnemies = new List<EncounterProbability>();
    EnemyInfo enemyInfo;
    BoxCollider2D boxCollider;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] GameObject gravePrefab;

   

    private void Start() {
        boxCollider = GetComponent<BoxCollider2D>();

        
        if (spriteRenderer == null) {
            Debug.LogError($"EnemyEncounter on {gameObject.name} is missing its SpriteRenderer assignment!", this);
            return;
        }
        Debug.Log($"Initializing EnemyEncounter with possible enemies count: {possibleEnemies.Count}");
        //Fetch a random enemy from the list
        enemyInfo = RollForRandomEnemy();

        if (enemyInfo != null) {
            //Spawn the enemy sprite on this tile and enable the collider to start triggering encounters
            spriteRenderer.sprite = enemyInfo._enemySpriteMap;
            SetColliderActive(true);
        } else {
            Debug.LogError($"EnemyEncounter on {gameObject.name} failed to roll an enemy! Check your possibleEnemies list.", this);
        }
    }

    public EnemyInfo GetEnemyInfo() {
        return enemyInfo;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (!other.CompareTag("Player")) return;

        // Safety: Check for Instance and enemyInfo before proceeding
        if (BattleManager.Instance == null) {
            Debug.LogError("BattleManager Instance is null! Encounter cannot start.");
            return;
        }

        if (enemyInfo == null) {
            Debug.LogError("EnemyInfo is null! Encounter cannot start.");
            return;
        }

        BattleManager.Instance.StartEncounter(enemyInfo);
        
        // Use null-conditional operator for events as a precaution
        BattleManager.Instance.onEnemyKilled?.AddListener(KillEnemy);
        BattleManager.Instance.onPlayerFlee?.AddListener(PlayerFledEncounter);
        
        SetColliderActive(false);
    }

    public void SetColliderActive(bool isActive) {
        boxCollider.enabled = isActive;

        //Iterate child box colliders as well
        BoxCollider2D[] childColliders = GetComponentsInChildren<BoxCollider2D>();
        foreach (BoxCollider2D collider in childColliders) {
            collider.enabled = isActive;
        }
    }

    
    public void KillEnemy() {
        BattleManager.Instance.onEnemyKilled.RemoveListener(KillEnemy);
        PopupManager.Instance.CreatePopup($"Defeated {enemyInfo._enemyName}!", this.transform.position, Color.white,4f);
        Instantiate(gravePrefab, this.transform.position, Quaternion.identity,this.transform.parent);
        Destroy(gameObject);
    }

    private EnemyInfo RollForRandomEnemy()
    {
        Debug.Log("Rolling for random enemy encounter...");
        List<BaseInfo> enemies = new List<BaseInfo>();
        List<float> weights = new List<float>();

        foreach (EncounterProbability encounter in possibleEnemies)
        {
            Debug.Log("Possible enemy: " + encounter.EncounterInfo.name + " with weight " + encounter.Probability);
            enemies.Add(encounter.EncounterInfo);
            weights.Add(encounter.Probability);
        }

        BaseInfo selectedEnemyInfo = ProbabilityUtils.GetWeightedRandom(enemies.ToArray(), weights.ToArray());
        enemyInfo = (EnemyInfo)selectedEnemyInfo;
        return enemyInfo;
    }


    public void resetColliders()
    {
        SetColliderActive(true);
    }
    public void PlayerFledEncounter() {
        BattleManager.Instance.onPlayerFlee.RemoveListener(PlayerFledEncounter);
        Invoke("resetColliders", 2f);
    }



}
