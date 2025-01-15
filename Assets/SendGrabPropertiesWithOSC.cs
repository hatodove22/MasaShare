
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using uOSC;

public class SendGrabPropertiesWithOSC : MonoBehaviour
{
    [SerializeField] private OSCManager oscManager; // Ensure this is assigned in the Inspector or via code
    public int thumbValue = 90;
    public int indexValue = 90;
    public int middleValue = 90;

    public void SendGrabProperties()
    {
        // Grabしているオブジェクトのプロパティから3つの値を送信する
        OSCManager.Instance.SendData("/right/thumb", thumbValue);
        OSCManager.Instance.SendData("/right/index", indexValue);
        OSCManager.Instance.SendData("/right/middle", middleValue);
        //Debug.Log("Sent OSC messages for Grabbed object properties");
    }

    public void SendReleaseProperties()
    {

        // オブジェクトを離したときに3つの値を送信する（全て90）
        OSCManager.Instance.SendData("/right/thumb", 90);
        OSCManager.Instance.SendData("/right/index", 90);
        OSCManager.Instance.SendData("/right/middle", 90);
        //Debug.Log("Sent OSC messages for Released object properties");
    }
}
