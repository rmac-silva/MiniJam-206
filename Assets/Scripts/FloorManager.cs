using System.Collections;
using TMPro;
using UnityEngine;

public class FloorManager : MonoBehaviour
{
    
    public static FloorManager Instance;
    public TextMeshProUGUI floorLevelText;
    private bool advancing = false;
    public int CurrentFloorLevel { get; private set; } = 0;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start() {
        //Launch the game on floor 1
        SoundManager.Instance.PlayExplorationMusic();
        AdvanceToNextFloor();
    }
    
    public void AdvanceToNextFloor()
    {   
        PlayerInventory.Instance.UseCrimsonAmuletCharge();
        CurrentFloorLevel++;
        if (CurrentFloorLevel > ScalingManager.Instance.maxFloorLevel)
        {
            //Show some kind of victory screen or something
            floorLevelText.text = "Floor: ???";
            floorLevelText.color = new Color(0.7075472f,0.1101371f,0.1101371f);
            
            CurrentFloorLevel = ScalingManager.Instance.maxFloorLevel;
        } else
        {
            floorLevelText.text = "Floor " + CurrentFloorLevel;
            
        }

        //Show loading screen
        StartCoroutine(AdvanceToNextFloorCoroutine());
        
    }

    public IEnumerator AdvanceToNextFloorCoroutine()
    {
        if (advancing) yield break; //Already advancing
        advancing = true;

        float timeElapsed = 0f;
        LoadingScreenManager.Instance.loadingMessage = "Generating Floor " + CurrentFloorLevel;
        LoadingScreenManager.Instance.ShowTerrainLoadingScreen();
        yield return null;
        TerrainManager.Instance.GenerateNewFloor();

        //Wait until terrain is ready or 2 seconds have passed
        //It's not waiting for 2 seconds
        while (!TerrainManager.Instance.IsReady || timeElapsed < 1.5f)
        {
            yield return null;
            timeElapsed += Time.deltaTime;
        }

        yield return null;
        LoadingScreenManager.Instance.HideLoadingScreen();
        advancing = false;
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Restart()
    {
        //Reload the scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
