using System.Collections.Generic;
using UnityEngine;

public class ChildCollisionChecker : MonoBehaviour
{
    // 子オブジェクトの接触情報を保持する辞書
    private Dictionary<string, float> childCollisionAngles = new Dictionary<string, float>();

    // 外部スクリプトの参照
    private SendGrabPropertiesWithOSC grabProperties;

    void Start()
    {
        // 子オブジェクトの初期化
        foreach (Transform child in transform)
        {
            childCollisionAngles[child.name] = 90f; // 接触がないときは90度
        }

        // 同じオブジェクトにアタッチされているSendGrabPropertiesWithOSCスクリプトを取得
        grabProperties = GetComponent<SendGrabPropertiesWithOSC>();
        if (grabProperties == null)
        {
            Debug.LogError("SendGrabPropertiesWithOSC script not found on this GameObject.");
        }
    }

    void Update()
    {
        // 子オブジェクトの接触状態をログに出力（デバッグ用）
        foreach (var entry in childCollisionAngles)
        {
            if (entry.Value >= -180)
            {
                float adjustedValue = AdjustAngle(entry.Value); // 値を反転変換
                int intValue = Mathf.RoundToInt(adjustedValue); // int型に変換
                Debug.Log($"{entry.Key} is colliding with an angle of {adjustedValue} degrees.");

                // ゲームオブジェクトの名前に応じて値を送信
                AssignToPublicVariable(entry.Key, intValue);
            }
        }
        grabProperties.SendGrabProperties();
    }

    public void UpdateCollisionAngle(string childName, float angle)
    {
        if (childCollisionAngles.ContainsKey(childName))
        {
            childCollisionAngles[childName] = angle;
        }
    }

    public void ResetCollisionAngle(string childName)
    {
        if (childCollisionAngles.ContainsKey(childName))
        {
            childCollisionAngles[childName] = 90f; // 接触なし
        }
    }

    // 角度を反転変換する (-180 ~ 0 を 180 ~ 0 に変換)
    private float AdjustAngle(float angle)
    {
        if (angle < 0)
        {
            return -angle; // -90 -> 90, -100 -> 80 のように変換
        }
        return -(angle -180); // 0以上の場合そのまま返す
    }

    // 値を外部スクリプトのパブリック変数に代入
    private void AssignToPublicVariable(string childName, int value)
    {
        if (grabProperties == null) return;

        switch (childName)
        {
            case "Thumb":
                grabProperties.thumbValue = value;
                break;
            case "Index":
                grabProperties.indexValue = value;
                break;
            case "Middle":
                grabProperties.middleValue = value;
                break;
            default:
                // その他のオブジェクトの場合（必要に応じて処理を追加）
                break;
        }
    }
}
