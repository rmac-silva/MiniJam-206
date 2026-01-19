using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;


public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance;

    public GameObject loadingScreenUI;
    public TextMeshProUGUI loadingText;
    public string loadingMessage = "Loading";
    private bool isLoading = false;
    public bool IsLoading => isLoading;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ShowTerrainLoadingScreen()
    {
        isLoading = true;
        loadingScreenUI.SetActive(true);
        StartCoroutine(ChangeLoadingScreenText());
        
    }

    public void HideLoadingScreen()
    {
        isLoading = false;
        loadingScreenUI.SetActive(false);
    }

    private IEnumerator ChangeLoadingScreenText()
    {
        while(isLoading)
        {
            loadingText.text = loadingMessage;
            yield return new WaitForSeconds(0.5f);
            loadingText.text = loadingMessage + ".";
            yield return new WaitForSeconds(0.5f);
            loadingText.text = loadingMessage + "..";
            yield return new WaitForSeconds(0.5f);
            loadingText.text = loadingMessage + "...";
            yield return new WaitForSeconds(0.5f);
        }
    }
}