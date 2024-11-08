using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapeSwitcher : MonoBehaviour
{
    // エディタから設定可能な変数を追加
    public GrabWithKeyboard grabWithKeyboard;
    public List<GameObject> gameObjects;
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

    public void UpdateSelectedShape(int newValue)
    {
        grabWithKeyboard.selectedShape = newValue;
    }
}
