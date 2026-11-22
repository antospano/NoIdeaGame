using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ThrowSliderManager : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public IEnumerator FillSlider(float time)
    {
        slider.maxValue = time;
        while (time > 0f)
        {
            slider.value = time;
            time -= Time.deltaTime;
            yield return null;
        }
        slider.value = 0f;
    }

    public void SetSliderValue(float value)
    {
        slider.value = value;
    }
}
