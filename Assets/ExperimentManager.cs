using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperimentManager : MonoBehaviour
{
    // エディタから設定可能な変数を追加
    [SerializeField] private string listenAddress = "/controller/input";  // リッスンするアドレス
    public GrabWithKeyboard grabWithKeyboard;
    public List<GameObject> gameObjects;

    // Start is called before the first frame update
    void Start()
    {
        // OSCManager からデータ受信イベントにこのコンポーネントのハンドラを登録
        OSCManager.Instance.DataReceived += HandleOSCData;
    }
    private int previousSelectedShape = -1;

    void Update()
    {
        // 前回選択されたオブジェクトと異なる場合のみ処理を行う
        if (grabWithKeyboard.selectedShape != previousSelectedShape)
        {
            // 以前にアクティブだったオブジェクトを非アクティブにする
            if (previousSelectedShape >= 0 && previousSelectedShape < gameObjects.Count)
            {
                gameObjects[previousSelectedShape].SetActive(false);
            }

            // 新しく選択されたオブジェクトをアクティブにする
            if (grabWithKeyboard.selectedShape >= 0 && grabWithKeyboard.selectedShape < gameObjects.Count)
            {
                gameObjects[grabWithKeyboard.selectedShape].SetActive(true);
            }

            // 現在の選択を記録
            previousSelectedShape = grabWithKeyboard.selectedShape;
        }
    }

    // オブジェクトが破棄されるときにイベントリスナーを解除
    private void OnDestroy()
    {
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.DataReceived -= HandleOSCData;
        }
    }

    // OSCデータを処理するハンドラ
    private void HandleOSCData(string address, object data)
    {

        if (address == listenAddress && data is int command)
        {
            grabWithKeyboard.selectedShape = command;
        }

    }
}
