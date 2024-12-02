using UnityEngine;

public class ChildCollisionDetector : MonoBehaviour
{
    private ChildCollisionChecker parentChecker;

    void Start()
    {
        // 親オブジェクトのスクリプトを取得
        parentChecker = GetComponentInParent<ChildCollisionChecker>();
        parentChecker.ResetCollisionAngle(gameObject.name);

    }

    void OnCollisionEnter(Collision collision)
    {
        CalculateYPlaneAngle(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        CalculateYPlaneAngle(collision);
    }

    void OnCollisionExit(Collision collision)
    {
        // 接触が終了したら、角度情報をリセット
        parentChecker.ResetCollisionAngle(gameObject.name);
    }

    private void CalculateYPlaneAngle(Collision collision)
    {
        if (collision.contacts.Length > 0)
        {
            // ワールド座標系での法線ベクトル
            Vector3 worldNormal = collision.contacts[0].normal;

            // ローカル座標系での法線ベクトルに変換
            Vector3 localNormal = transform.InverseTransformDirection(worldNormal);

            // xy平面に射影（z成分を0にする）
            Vector3 projectedNormal = new Vector3(localNormal.x, localNormal.y, 0).normalized;

            // y軸 (Vector3.up) と法線のxy平面上での角度を計算 (-180°～180°)
            float angle = Mathf.Atan2(projectedNormal.x, projectedNormal.y) * Mathf.Rad2Deg;

            // 親に角度を通知
            parentChecker.UpdateCollisionAngle(gameObject.name, angle);
        }
    }
}
