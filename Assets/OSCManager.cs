using UnityEngine;
using uOSC;
using System;
using System.Collections.Generic;

public class OSCManager : MonoBehaviour
{
    public static OSCManager Instance { get; private set; }
    private uOscServer server;
    private uOscClient client;

    // 新たにイベントを公開
    public event Action<string, object> DataReceived;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            server = GetComponent<uOscServer>();
            client = GetComponent<uOscClient>();
            server.onDataReceived.AddListener(OnDataReceived);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDataReceived(Message message)
    {
        // 公開イベントを通じてデータを配信
        if (DataReceived != null && message.values.Length > 0)
        {
            object value = message.values[0];

            if (value is string strValue)
            {
                DataReceived.Invoke(message.address, strValue);
            }
            else if (value is int intValue)
            {
                DataReceived.Invoke(message.address, intValue);
            }
            else if (value is float floatValue)
            {
                DataReceived.Invoke(message.address, floatValue);
            }
            else if (value is bool boolValue)
            {
                DataReceived.Invoke(message.address, boolValue);
            }
            else
            {
                // データ型が対応していない場合は必要に応じて無視するか、ログを出力する
                Debug.LogWarning("Unsupported data type received: " + value.GetType());
            }
        }
    }

    public void SendData(string address, object data)
    {
        client.Send(address, data);
    }
}
