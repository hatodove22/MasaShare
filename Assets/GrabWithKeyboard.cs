using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using System;

public class GrabWithKeyboard : MonoBehaviour
{
    public HandGrabInteractor handGrabInteractor;  // 手にアタッチされるHandGrabInteractor
    public List<HandGrabInteractable> handGrabInteractable;  // 掴む対象のオブジェクト
    public int selectedShape = -1;

    [SerializeField] private string grabAddress = "/right/ft"; // 掴み動作のためのOSCアドレス
    [SerializeField] private int grabThreshold = 10; // 掴み動作を行うためのしきい値
    [SerializeField] private int releaseThreshold = 5; // 離す動作を行うためのしきい値

    // 掴みと離しのイベント
    [SerializeField] private UnityEngine.Events.UnityEvent OnGrab;
    [SerializeField] private UnityEngine.Events.UnityEvent OnRelease;
    [SerializeField] private UnityEngine.Events.UnityEvent OnGrabbing; // 掴んでいる間のイベント

    public bool isGrabbing = false; // 現在掴んでいるかを判定するフラグ

    void Start()
    {
        // OSCManager からデータ受信イベントにこのコンポーネントのハンドラを登録
        OSCManager.Instance.DataReceived += HandleOSCData;
    }

    void OnDestroy()
    {
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.DataReceived -= HandleOSCData;
        }
    }

    void Update()
    {
        // 'g' キーが押された場合、オブジェクトを掴む
        if (Input.GetKeyDown(KeyCode.G))
        {
            TryGrab();
        }

        // 'r' キーが押された場合、オブジェクトを離す
        if (Input.GetKeyDown(KeyCode.R))
        {
            TryRelease();
        }

        // 掴んでいる間、OnGrabbing イベントを発火
        if (isGrabbing)
        {
            OnGrabbing?.Invoke();
        }
    }

    private void HandleOSCData(string address, object data)
    {
        // 掴み・離しの制御を処理
        if (address == grabAddress)
        {
            int forceValue = 0;

            // データがint型であるかfloat型であるかをチェックしてforceValueに代入
            if (data is int intValue)
            {
                forceValue = intValue;
            }
            else if (data is float floatValue)
            {
                forceValue = Mathf.RoundToInt(floatValue);
            }
            else
            {
                Debug.LogWarning("Unsupported data type for forceValue: " + data.GetType());
                return;
            }

            // 掴みまたは離しの処理を行う
            if (forceValue >= grabThreshold)
            {
                TryGrab(); // 掴む処理を呼び出し
            }
            else if (forceValue <= releaseThreshold)
            {
                TryRelease(); // 離す処理を呼び出し
            }
        }
    }

    public void TryGrab()
    {
        if (handGrabInteractor != null && handGrabInteractable != null && selectedShape >= 0 && selectedShape < handGrabInteractable.Count)
        {
            // 強制的にオブジェクトを掴む
            handGrabInteractor.ForceSelect(handGrabInteractable[selectedShape]);
            //Debug.Log("Object Grabbed");
            OnGrab?.Invoke(); // 掴みイベントを発火
            isGrabbing = true; // 掴み状態を更新
        }
    }

    public void TryRelease()
    {
        if (handGrabInteractor != null)
        {
            // 掴んでいるオブジェクトを離す
            handGrabInteractor.ForceRelease();
            //Debug.Log("Object Released");
            OnRelease?.Invoke(); // 離すイベントを発火
            isGrabbing = false; // 掴み状態を更新
        }
    }
}
