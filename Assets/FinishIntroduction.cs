using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishIntroduction : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            OSCManager.Instance.SendData("/data/start/", 1);
        }
    }
}
