using Oculus.Interaction.Input;
using System;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Serialization;

namespace Oculus.Interaction
{

    public class OSCSelector : MonoBehaviour, ISelector
    {
        // 選択状態を公開します。
        public bool IsSelected { get; private set; }

        // エディタから設定可能な変数を追加
        [SerializeField] private float selectCommand = 1.0f;  // 把持コマンド
        [SerializeField] private float unselectCommand = 2.0f;  // 解放コマンド
        [SerializeField] private string listenAddress = "/controller/input";  // リッスンするアドレス

        // 選択と非選択のイベントを定義します。
        public event Action WhenSelected = delegate { };
        public event Action WhenUnselected = delegate { };

        // OSCManager のインスタンスからメッセージを受け取るための設定
        private void Start()
        {
            // OSCManager からデータ受信イベントにこのコンポーネントのハンドラを登録
            OSCManager.Instance.DataReceived += HandleOSCData;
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

            if (address == listenAddress && data is float command)
            {
                if (command == selectCommand && !IsSelected)
                {
                    IsSelected = true;
                    WhenSelected();  // 選択イベントを発火
                    Debug.Log("Selected");
                }
                else if (command == unselectCommand && IsSelected)
                {
                    IsSelected = false;
                    WhenUnselected();  // 非選択イベントを発火
                }
            }

        }
    }


}