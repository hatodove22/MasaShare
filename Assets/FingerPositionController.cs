/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FingerPositionController : MonoBehaviour
{
    [SerializeField]
    private float forceStrength = 0.01f; // Inspectorで調整可能な力の強さ

    private Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    public void AddForceToFinger(uOSC.Message message)
    {
        if (message.address == "/right/ft")
        {
            if (message.values[0] is float value)
            {
                rb.AddRelativeForce(Vector3.right * value * forceStrength, ForceMode.Force);
            }
        }
    }
}
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FingerPositionController : MonoBehaviour
{
    [SerializeField]
    private float forceStrength = 0.01f; // Inspectorで調整可能な力の強さ

    [SerializeField]
    private float thresholdCreateJoint = 2000f; // FixJointを作成する力の閾値

    [SerializeField]
    private float thresholdRemoveJoint = 1000f; // FixJointを解除する力の閾値

    private Rigidbody rb;
    private FixedJoint fixedJoint; // FixJointを管理するための参照
    private GameObject connectedObject; // 接触中のオブジェクトを追跡
    private float currentForceValue = 0; // 現在のforceの値

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // AddForceの処理
    public void AddForceToFinger(uOSC.Message message)
    {
        if (message.address == "/right/ft")
        {
            if (message.values[0] is float value)
            {
                currentForceValue = value; // 現在の力の値を更新
                rb.AddRelativeForce(Vector3.right * value * forceStrength, ForceMode.Force);

                // 接触中かつ条件に応じてFixJointの処理を行う
                if (fixedJoint == null && currentForceValue > thresholdCreateJoint && connectedObject != null)
                {
                    CreateFixedJoint();
                }
                else if (fixedJoint != null && currentForceValue < thresholdRemoveJoint)
                {
                    RemoveFixedJoint();
                }
            }
        }
    }

    // 接触が継続中の場合に呼び出される
    void OnCollisionStay(Collision collision)
    {
        if (connectedObject == null)
        {
            connectedObject = collision.gameObject; // 接触中のオブジェクトを記録
        }
    }

    // 接触が終了した場合に呼び出される
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject == connectedObject)
        {
            connectedObject = null; // 接触が終了したら追跡を解除
            RemoveFixedJoint(); // FixJointを解除
        }
    }

    // FixJointを作成
    private void CreateFixedJoint()
    {
        if (connectedObject != null)
        {
            fixedJoint = gameObject.AddComponent<FixedJoint>();
            fixedJoint.connectedBody = connectedObject.GetComponent<Rigidbody>();
            Debug.Log($"FixedJoint created with {connectedObject.name}");
        }
    }

    // FixJointを解除
    private void RemoveFixedJoint()
    {
        if (fixedJoint != null)
        {
            Destroy(fixedJoint);
            fixedJoint = null;
            Debug.Log("FixedJoint removed");
        }
    }
}
