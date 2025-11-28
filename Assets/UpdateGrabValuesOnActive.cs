using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateGrabValuesOnActive : MonoBehaviour
{
    [SerializeField] private SendGrabPropertiesWithOSC grabPropertiesOSC;
    [SerializeField] private float newThumbValue = 60f; // 新しいthumbの値
    [SerializeField] private float newIndexValue = 120f; // 新しいindexの値
    [SerializeField] private float newMiddleValue = 150f; // 新しいmiddleの値
    [SerializeField] private float newSoftnessValue = 0.0f; // 新しいsoftnessの値

    void OnEnable()
    {
        if (grabPropertiesOSC != null)
        {
            // オブジェクトがアクティブになったとき、新しい値を設定する
            grabPropertiesOSC.thumbValue = newThumbValue;
            grabPropertiesOSC.indexValue = newIndexValue;
            grabPropertiesOSC.middleValue = newMiddleValue;
            grabPropertiesOSC.softnessValue = newSoftnessValue;
            Debug.Log("Updated OSC properties for Grabbed object");
        }
    }
}