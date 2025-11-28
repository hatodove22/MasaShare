using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeformTilt : MonoBehaviour
{
    [SerializeField] private SendGrabPropertiesWithOSC grabPropertiesOSC;
    [SerializeField] private GrabWithKeyboard grabWithKeyboard;
    [SerializeField] private float newThumbValue = 60f; // 新しいthumbの値
    [SerializeField] private float newIndexValue = 120f; // 新しいindexの値
    [SerializeField] private float newMiddleValue = 150f; // 新しいmiddleの値
    [SerializeField] private float inputMin = 2000f;
    [SerializeField] private float inputMax = 4095f;
    [SerializeField] private float outputMin = 90f;
    [SerializeField] private float outputMax = 120f;

    private float currentForceValue = 0; // 現在のforceの値
    private float mappedValue;
    //void Start()
    //{
    //    // OSCManagerからデータ受信イベントにこのスクリプトのハンドラーを登録
    //    OSCManager.Instance.DataReceived += HandleOSCData;
    //}

    void OnEnable()
    {
        // OSCManagerからデータ受信イベントにこのスクリプトのハンドラーを登録
        OSCManager.Instance.DataReceived += HandleOSCData;
    }
    //void OnDestroy()
    //{
    //    if (OSCManager.Instance != null)
    //    {
    //        OSCManager.Instance.DataReceived -= HandleOSCData;
    //    }
    //}

    void OnDisable()
    {
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.DataReceived -= HandleOSCData;
        }
    }
    public void HandleOSCData(string address, object data)
    {
        if (address == "/right/ft")
        {
            if (data is float value)
            {
                currentForceValue = value; // 現在の力の値を更新
                mappedValue = MapFloatToFloat(currentForceValue, inputMin, inputMax, outputMin, outputMax);
            }
        }
        if (grabPropertiesOSC != null && grabPropertiesOSC != null && grabWithKeyboard.isGrabbing)
        {
            newIndexValue = 180 - mappedValue;
            newMiddleValue = mappedValue;
            grabPropertiesOSC.thumbValue = newThumbValue;
            grabPropertiesOSC.indexValue = newIndexValue;
            grabPropertiesOSC.middleValue = newMiddleValue;
            //Debug.Log("Updated OSC properties for Grabbed object");
        }
    }
    /// <summary>
    /// float値をfloat値にマッピングする関数
    /// </summary>
    /// <param name="value">入力値</param>
    /// <param name="inMin">入力範囲の最小値</param>
    /// <param name="inMax">入力範囲の最大値</param>
    /// <param name="outMin">出力範囲の最小値</param>
    /// <param name="outMax">出力範囲の最大値</param>
    /// <returns>マッピングされたfloat値</returns>
    public float MapFloatToFloat(float value, float inMin, float inMax, float outMin, float outMax)
    {
        // 入力値をクランプ（範囲外の値を最小値または最大値に制限）
        value = Mathf.Clamp(value, inMin, inMax);

        // 線形補間で値を変換
        float t = (value - inMin) / (inMax - inMin);
        return Mathf.Lerp(outMin, outMax, t);
    }
}
