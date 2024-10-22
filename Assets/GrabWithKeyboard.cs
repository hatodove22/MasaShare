using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;

public class GrabWithKeyboard : MonoBehaviour
{
    public HandGrabInteractor handGrabInteractor;  // 手にアタッチされるHandGrabInteractor
    public List<HandGrabInteractable> handGrabInteractable;  // 掴む対象のオブジェクト
    public int selectedShape;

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
    }

    void TryGrab()
    {
        if (handGrabInteractor != null && handGrabInteractable != null)
        {
            // 強制的にオブジェクトを掴む
            handGrabInteractor.ForceSelect(handGrabInteractable[selectedShape]);
        }
    }

    void TryRelease()
    {
        if (handGrabInteractor != null)
        {
            // 掴んでいるオブジェクトを離す
            handGrabInteractor.ForceRelease();
        }
    }
}

/*using UnityEngine;
using Oculus.Interaction.HandGrab;//動く

public class GrabWithKeyboard : HandGrabInteractor
{
    protected override void Update()
    {
        base.Update();

        // "g"キーが押されたときにオブジェクトをつかむ
        if (Input.GetKeyDown(KeyCode.G))
        {
            HandGrabInteractable target = ComputeCandidate();
            if (target != null)
            {
                ForceSelect(target);
            }
        }

        // "r"キーが押されたときにオブジェクトを離す
        if (Input.GetKeyDown(KeyCode.R))
        {
            ForceRelease();
        }
    }
}
*/
/*using UnityEngine;
using Oculus.Interaction.HandGrab;//動く

public class GrabWithKeyboard : HandGrabInteractor
{
    protected override void Update()
    {
        base.Update();

        // "g"キーが押されたときにオブジェクトをつかむ
        if (Input.GetKeyDown(KeyCode.G))
        {
            HandGrabInteractable target = ComputeCandidate();
            if (target != null)
            {
                // 手の位置がターゲットオブジェクトに適切にスナップされるように調整
                Pose handGrabPose = this.GetHandGrabPose();
                Movement = this.GenerateMovement(target);
                Movement.UpdateTarget(handGrabPose); // 手がオブジェクトに適切に移動
                ForceSelect(target);
            }
        }

        // "r"キーが押されたときにオブジェクトを離す
        if (Input.GetKeyDown(KeyCode.R))
        {
            ForceRelease();
        }
    }
}*/
/*
using UnityEngine;
using Oculus.Interaction.HandGrab;
using Oculus.Interaction;

public class GrabWithKeyboard : GrabInteractor
{
    protected override void Update()
    {
        base.Update();

        // "g"キーが押されたときにオブジェクトをつかむ
        if (Input.GetKeyDown(KeyCode.G))
        {
            GrabInteractable target = ComputeCandidate();
            if (target != null)
            {
                *//*// 手の位置がターゲットオブジェクトに適切にスナップされるように調整
                Pose handGrabPose = this.GetHandGrabPose();
                Movement = this.GenerateMovement(target);
                Movement.UpdateTarget(handGrabPose); // 手がオブジェクトに適切に移動*//*
                //SetGrabStrength(1.0f);
                ForceSelect(target);
            }
        }

        // "r"キーが押されたときにオブジェクトを離す
        if (Input.GetKeyDown(KeyCode.R))
        {
            ForceRelease();

            // PinchStrengthを0にリセット
            //SetGrabStrength(0f);
        }
    }

    // PinchStrengthを変更するメソッドを追加
}
*/