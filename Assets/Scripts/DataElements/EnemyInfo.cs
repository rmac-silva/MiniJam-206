using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
[CreateAssetMenu(fileName = "New Enemy", menuName = "Combat/Enemy Info")]
public class EnemyInfo : BaseInfo
{   
    [Header("Visuals")]
    [SerializeField] Sprite enemySpriteMap;
    [SerializeField] GameObject enemySpriteCloseup;

    [Header("Stats")]
    [SerializeField] string enemyName;
    
    
    [SerializeField] int experiencePoints;
    [SerializeField] int goldReward;

    public string _enemyName => enemyName;
    
    public int _experiencePoints => experiencePoints;
    public int _goldReward => goldReward;
    public Sprite _enemySpriteMap => enemySpriteMap;
    public GameObject _enemySpriteCloseup => enemySpriteCloseup;

}


