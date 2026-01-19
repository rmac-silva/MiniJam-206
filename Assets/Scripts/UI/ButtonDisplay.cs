using Unity.VisualScripting;
using UnityEngine;


public class ButtonDisplay : MonoBehaviour
{
    public GameObject buttonDisplayObject;
    
    private void Start() {
        //Find the button component
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(toggleButton);
        //Set initial state
        buttonDisplayObject.SetActive(false);
    }
    public void toggleButton()
    {
        // Debug.Log("Toggling mute");
        
        buttonDisplayObject.SetActive(!SoundManager.Instance.MusicMuted);
        
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ToggleMusicMute();
        }
        else
        {
            Debug.LogError("SoundManager.Instance is null!");
        }
    }
}
