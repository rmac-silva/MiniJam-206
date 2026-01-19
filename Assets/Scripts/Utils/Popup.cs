using UnityEngine;
using TMPro;



public class Popup : MonoBehaviour {
    ///Creates a popup message at the given position with the given color and duration. Floating
    /// up slowly before disappearing.
    /// Also fades out as it approaches the end of its duration.
    [SerializeField] private TextMeshProUGUI popupText;
    private bool fixedPopup = true;
    private float floatSpeed = .5f;
    private Vector3 floatDirection = Vector3.up;
    private float duration = 1.0f;
    private float elapsedTime = 0.0f;
    private Color textColor = Color.white;

    public void Setup(string message, Color color, float duration) {
        popupText.text = message;
        textColor = color;
        popupText.color = textColor;
        this.duration = duration;

        fixedPopup = false;
    }
    public void SetupStaticPopup(string message, Color color) {
        popupText.text = message;
        textColor = color;
        popupText.color = textColor;

        fixedPopup = true;
    }

    private void Update()
    {
        if(!fixedPopup)
        {
            
            UpdateMobilePopup();
        } else
        {
            UpdateStaticPopup();
        }
    }

    private void UpdateStaticPopup()
    {
        //Update elapsed time
        elapsedTime += Time.deltaTime;

        //Float slightly up and down over time
        float floatAmount = Mathf.Sin(elapsedTime * 2.0f) * 0.1f;
        transform.position += new Vector3(0, floatAmount, 0) * Time.deltaTime;
    }

    private void UpdateMobilePopup()
    {
        //Float up
        transform.position += floatDirection * floatSpeed * Time.deltaTime;

        //Update elapsed time
        elapsedTime += Time.deltaTime;

        //Fade out over time
        float alpha = Mathf.Lerp(1.0f, 0.0f, elapsedTime / duration);
        popupText.color = new Color(textColor.r, textColor.g, textColor.b, alpha);

        //Destroy after duration
        if (elapsedTime >= duration)
        {
            Destroy(gameObject);
        }
    }

    public void ManualDelete()
    {
        Destroy(gameObject);
    }
}