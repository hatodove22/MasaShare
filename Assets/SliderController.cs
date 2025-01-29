using UnityEngine;
using UnityEngine.UI;
using uOSC;

public class SliderController : MonoBehaviour
{
    [SerializeField]
    private uOscClient client;

    [SerializeField]
    private float defaultValue = 50f;

    public float step = 1f;

    private Slider activeSlider;

    void Update()
    {
        // スペースキーで固定値を送信
        if (Input.GetKey(KeyCode.Space))
        {
            client.Send("/data/start/", 1);
            Debug.Log("Space Key Pressed: Fixed Value Sent");
        }
        // アクティブなスライダーを取得
        FindActiveSlider();

        if (activeSlider == null) return; // アクティブなスライダーがない場合は何もしない

        // 左矢印キーでスライダー値を減少
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            activeSlider.value = Mathf.Clamp(activeSlider.value - step, activeSlider.minValue, activeSlider.maxValue);
            Debug.Log("Left Arrow Pressed: Slider Value = " + activeSlider.value);
        }

        // 右矢印キーでスライダー値を増加
        if (Input.GetKey(KeyCode.RightArrow))
        {
            activeSlider.value = Mathf.Clamp(activeSlider.value + step, activeSlider.minValue, activeSlider.maxValue);
            Debug.Log("Right Arrow Pressed: Slider Value = " + activeSlider.value);
        }

        // 下矢印キーでデータ送信後スライダーをリセット
        if (Input.GetKey(KeyCode.DownArrow))
        {
            client.Send("/data/start/", activeSlider.value);
            activeSlider.value = defaultValue;
            Debug.Log("Down Arrow Pressed: Value Sent and Slider Reset");
        }

    }

    /// <summary>
    /// 現在アクティブなスライダーを検索
    /// </summary>
    private void FindActiveSlider()
    {
        // アクティブなキャンバスを探す
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (var canvas in canvases)
        {
            if (canvas.gameObject.activeInHierarchy) // アクティブなキャンバスをチェック
            {
                Slider slider = canvas.GetComponentInChildren<Slider>();
                if (slider != null)
                {
                    // アクティブなスライダーが見つかったら設定して終了
                    if (activeSlider != slider)
                    {
                        activeSlider = slider;
                        activeSlider.value = defaultValue; // 初期値を設定
                        Debug.Log("Active Slider Found: " + activeSlider.name);
                    }
                    return;
                }
            }
        }

        // アクティブなスライダーがない場合はnullを設定
        activeSlider = null;
    }
}
