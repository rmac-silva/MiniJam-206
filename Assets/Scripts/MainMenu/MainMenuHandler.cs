using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuHandler : MonoBehaviour
{   
    [SerializeField] Sprite[] backgroundImages;
    [SerializeField] Image currentBackgroundImage;

    [SerializeField] float backgroundTransitionTime = 1f;

    

    private void Start() {
        StartCoroutine(AnimateBackground());
        SoundManager.Instance.PlayMainMenuMusic();
    }

    

    private IEnumerator AnimateBackground()
    {
        int index = 0;
        while (true)
        {
            currentBackgroundImage.sprite = backgroundImages[index];
            index = (index + 1) % backgroundImages.Length;
            yield return new WaitForSeconds(backgroundTransitionTime); // Change background every 5 seconds
        }
    }

    public void OnStartGameButton()
    {
        SoundManager.Instance.PlayClickSFX();
        SoundManager.Instance.StopMainMenuMusic();
        
        // Load the game scene or start the game
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    public void QuitApplication()
    {
        SoundManager.Instance.PlayClickSFX();
        Application.Quit();
    }
}
