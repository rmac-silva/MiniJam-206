///-----------------------------------------------------
/// SoundManager.cs
/// This class was generated through Gemini3, since I was running out of time.
/// It manages sound effects in the game, allowing for easy playback of various sound categories.
///-----------------------------------------------------

using UnityEngine;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [System.Serializable]
    public class SoundGroup
    {
        public string name;
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.1f, 3f)] public float pitchMin = 0.95f;
        [Range(0.1f, 3f)] public float pitchMax = 1.05f;
        public bool loop = false;
        
        [HideInInspector] public AudioSource source;
    }

    private bool musicMuted = false;
    public bool MusicMuted => musicMuted;
    [Header("Sound Settings")]
    [SerializeField] private List<SoundGroup> sounds;

    private void Awake()
    {
        // Singleton pattern to access from anywhere via SoundManager.Instance
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Automatically create an AudioSource for each sound group.
        // This ensures the same sound type (e.g. "Walk") doesn't overlap itself,
        // but different sounds (e.g. "Walk" and "UI") can play simultaneously.
        foreach (var sound in sounds)
        {
            sound.source = gameObject.AddComponent<AudioSource>();
            sound.source.playOnAwake = false;
            sound.source.loop = false; // Always start non-looping, let PlaySound/PlayMusic control it
        }
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume; 
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    /// <summary>
    /// Plays a sound category by name. 
    /// If the sound category is already playing a clip, it won't trigger another until finished.
    /// </summary>
    public void PlaySound(string soundName)
    {
        SoundGroup s = sounds.Find(x => x.name.Equals(soundName, System.StringComparison.OrdinalIgnoreCase));
        
        if (s == null)
        {
            Debug.LogWarning($"SoundManager: Sound group '{soundName}' not found in the inspector list!");
            return;
        }

        // "Don't let them overlap" - prevent starting if already playing
        if (s.source.isPlaying) return;

        if (s.clips != null && s.clips.Length > 0)
        {
            // Randomize selection
            AudioClip clip = s.clips[Random.Range(0, s.clips.Length)];
            
            s.source.clip = clip;
            s.source.volume = s.volume;
            s.source.loop = false;
            s.source.pitch = Random.Range(s.pitchMin, s.pitchMax);
            
            s.source.Play();
        }
    }
    public void PlayMusic(string soundName)
    {
        SoundGroup s = sounds.Find(x => x.name.Equals(soundName, System.StringComparison.OrdinalIgnoreCase));
        
        if (s == null)
        {
            Debug.LogWarning($"SoundManager: Sound group '{soundName}' not found in the inspector list!");
            return;
        }

        // "Don't let them overlap" - prevent starting if already playing
        if (s.source.isPlaying) return;

        if (s.clips != null && s.clips.Length > 0)
        {
            // Randomize selection
            AudioClip clip = s.clips[Random.Range(0, s.clips.Length)];
            
            s.source.clip = clip;
            s.source.volume = s.volume;
            s.source.loop = true;
            s.source.pitch = Random.Range(s.pitchMin, s.pitchMax);
            
            s.source.Play();
        }
    }

    public void ToggleMusicMute() {
        // Redirect to the persistent Instance in case 'this' is the one being destroyed
        
        Debug.Log($"Toggling music mute. Current state is {musicMuted} -> {!musicMuted}.");
        musicMuted = !musicMuted;
        if (musicMuted) {
            MuteMusic();
            
        } else {
            UnmuteMusic();

        }
    }

    public void MuteMusic() {
        Debug.Log("Muting music");
        SoundGroup musicGroup = sounds.Find(x => x.name.Equals("MainMenuMusic", System.StringComparison.OrdinalIgnoreCase));
        if (musicGroup != null) {
            musicGroup.source.mute = true;
        }
        musicGroup = sounds.Find(x => x.name.Equals("ExplorationMusic", System.StringComparison.OrdinalIgnoreCase));
        if (musicGroup != null) {
            musicGroup.source.mute = true;
        }
        musicGroup = sounds.Find(x => x.name.Equals("BattleMusic", System.StringComparison.OrdinalIgnoreCase));
        if (musicGroup != null) {
            musicGroup.source.mute = true;
        }
    }

    public void UnmuteMusic() {
        SoundGroup musicGroup = sounds.Find(x => x.name.Equals("MainMenuMusic", System.StringComparison.OrdinalIgnoreCase));
        if (musicGroup != null) {
            musicGroup.source.mute = false;
        }
        musicGroup = sounds.Find(x => x.name.Equals("ExplorationMusic", System.StringComparison.OrdinalIgnoreCase));
        if (musicGroup != null) {
            musicGroup.source.mute = false;
        }
        musicGroup = sounds.Find(x => x.name.Equals("BattleMusic", System.StringComparison.OrdinalIgnoreCase));
        if (musicGroup != null) {
            musicGroup.source.mute = false;
        }
    }

    public void StopMusic(string musicName)
    {
        SoundGroup s = sounds.Find(x => x.name.Equals(musicName, System.StringComparison.OrdinalIgnoreCase));
        if (s != null && s.source.isPlaying)
        {
            s.source.Stop();
        }
    }

    // --- QUICK ACCESS FUNCTIONS ---
    // You can call these from any script using: SoundManager.Instance.PlayWalk();

    // [Header("Player Actions")]
    public void PlayWalk() => PlaySound("Walk");
    
    // POIs
    public void PlayPurchasedSound() => PlaySound("PurchaseSound");
    public void PlayEquipSound() => PlaySound("EquipSound");
    public void PlayAnvilHit() => PlaySound("AnvilHit");
    public void PlayOpenChest() => PlaySound("Chest");
    public void PlayShopkeeperSound() => PlaySound("Shopkeeper");
    

    // [Header("UI")]
    public void PlayFailedAction() => PlaySound("FailureSFX");
    public void PlaySuccessAction() => PlaySound("SuccessSFX");
    public void PlayFleeSFX() => PlaySound("FleeSFX");
    public void PlaySelectSFX() => PlaySound("SelectSFX"); 
    public void PlayClickSFX() => PlaySound("ClickSFX"); 
    public void PlayFanfare() => PlaySound("Fanfare"); 

    // [Header("Combat")]

    public void PlayEnemyAttackSFX(string enemyName) => PlaySound(enemyName + "Attack");
    public void PlayEnemyDefendSFX(string enemyName) => PlaySound(enemyName + "TakeDamage");

    public void PlayPlayerAttackSFX() => PlaySound("PlayerAttack");
    public void PlayPlayerDefendSFX() => PlaySound("PlayerTakeDamage");
    public void PlayPlayerDeathSFX() => PlaySound("PlayerDeath");

    //Music - They need to loop, so handled differently
    public void PlayMainMenuMusic() => PlayMusic("MainMenuMusic");
    public void StopMainMenuMusic() => StopMusic("MainMenuMusic");
    public void PlayExplorationMusic() => PlayMusic("ExplorationMusic");
    public void StopExplorationMusic() => StopMusic("ExplorationMusic");
    public void PlayBattleMusic() => PlayMusic("BattleMusic");
    public void StopBattleMusic() => StopMusic("BattleMusic");
    public void PlayPoopieSFX() => PlaySound("UHOH");
}
