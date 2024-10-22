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
        if (DataReceived != null && message.values.Length > 0)// && message.values[0] is string
        {
            DataReceived.Invoke(message.address, message.values[0]);
        }
    }

    public void SendData(string address, object data)
    {
        client.Send(address, data);
    }
}
