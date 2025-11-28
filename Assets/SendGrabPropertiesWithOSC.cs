using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using uOSC;

public class SendGrabPropertiesWithOSC : MonoBehaviour
{
    [SerializeField] private OSCManager oscManager; // Ensure this is assigned in the Inspector or via code
    public float thumbValue = 90.0f;
    public float indexValue = 90.0f;
    public float middleValue = 90.0f;
    public float softnessValue = 0.0f;

    public void SendGrabProperties()
    {
        // 掴んでいるオブジェクトのプロパティを3つの値で送信する
        OSCManager.Instance.SendData("/right/thumb", thumbValue);
        OSCManager.Instance.SendData("/right/index", indexValue);
        OSCManager.Instance.SendData("/right/middle", middleValue);
        OSCManager.Instance.SendData("/right/k_softness", softnessValue);
        //Debug.Log("Sent OSC messages for Grabbed object properties");
    }

    public void SendReleaseProperties()
    {
        // オブジェクトを離した時に3つの値を送信する（全て90.0f）
        OSCManager.Instance.SendData("/right/thumb", 90.0f);
        OSCManager.Instance.SendData("/right/index", 90.0f);
        OSCManager.Instance.SendData("/right/middle", 90.0f);
        OSCManager.Instance.SendData("/right/k_softness", 0.0f);
        //Debug.Log("Sent OSC messages for Released object properties");
    }
}