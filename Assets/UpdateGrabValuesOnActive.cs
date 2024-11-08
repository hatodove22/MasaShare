using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateGrabValuesOnActive : MonoBehaviour
{
    [SerializeField] private SendGrabPropertiesWithOSC grabPropertiesOSC;
    [SerializeField] private int newThumbValue = 60; // 新しいthumbの値
    [SerializeField] private int newIndexValue = 120; // 新しいindexの値
    [SerializeField] private int newMiddleValue = 150; // 新しいmiddleの値

    void OnEnable()
    {
        if (grabPropertiesOSC != null)
        {
            // オブジェクトがアクティブになったとき、新しい値を割り当てる
            grabPropertiesOSC.thumbValue = newThumbValue;
            grabPropertiesOSC.indexValue = newIndexValue;
            grabPropertiesOSC.middleValue = newMiddleValue;
            Debug.Log("Updated OSC properties for Grabbed object");
        }
    }
}