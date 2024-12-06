using UnityEngine;
using UnityEngine.UI;
using uOSC;

public class SliderController : MonoBehaviour
{
    [SerializeField]
    uOscClient client;

    public Slider slider;
    public float step = 1f;
    void Start()
    {
        slider.value = 50f;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            slider.value = Mathf.Clamp(slider.value - step, slider.minValue, slider.maxValue);
            Debug.Log("Left Arrow Pressed: Slider Value = " + slider.value);
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            slider.value = Mathf.Clamp(slider.value + step, slider.minValue, slider.maxValue);
            Debug.Log("Right Arrow Pressed: Slider Value = " + slider.value);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            OSCManager.Instance.SendData("/data/start/", slider.value);
            slider.value = 50f;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            client.Send("/data/start/", 1);
        }

    }

}
