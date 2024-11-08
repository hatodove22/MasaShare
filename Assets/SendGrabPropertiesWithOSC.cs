
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using uOSC;

public class SendGrabPropertiesWithOSC : MonoBehaviour
{
    public uOscClient oscClient; // uOSCライブラリのクライアント
    public int thumbValue = 90;
    public int indexValue = 90;
    public int middleValue = 90;

    public void SendGrabProperties()
    {
        if (oscClient != null)
        {
            // Grabしているオブジェクトのプロパティから3つの値を送信する
            oscClient.Send("/right/thumb", thumbValue);
            oscClient.Send("/right/index", indexValue);
            oscClient.Send("/right/middle", middleValue);
            Debug.Log("Sent OSC messages for Grabbed object properties");
        }
    }

    public void SendReleaseProperties()
    {
        if (oscClient != null)
        {
            // オブジェクトを離したときに3つの値を送信する（全て90）
            oscClient.Send("/right/thumb", 90);
            oscClient.Send("/right/index", 90);
            oscClient.Send("/right/middle", 90);
            Debug.Log("Sent OSC messages for Released object properties");
        }
    }
}
