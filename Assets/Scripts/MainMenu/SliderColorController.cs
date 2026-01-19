using UnityEngine;
using UnityEngine.UI;

public class SliderColorController : MonoBehaviour
{
    public Slider slider;
    public Image fillImage;
    public Color emptyColor = Color.red;
    public Color fullColor = Color.green;

    private void Start() {
        UpdateColor(slider.value);
    }
    public void UpdateColor(float value)
    {
        fillImage.color = Color.Lerp(emptyColor, fullColor, value / slider.maxValue);
    }
}