using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiltManager : MonoBehaviour
{
    [Header("基本の参照")]
    [SerializeField] private SendGrabPropertiesWithOSC grabPropertiesOSC;
    [SerializeField] private GrabWithKeyboard grabWithKeyboard;

    [Header("力センサ関連")]
    [SerializeField] private float inputMin = 2000f;
    [SerializeField] private float inputMax = 4095f;
    [SerializeField] private int outputMin = 90;
    [SerializeField] private int outputMax = 120;
    private float currentForceValue = 0f;  // Ft の値
    private int mappedValue;

    [Header("Shape Factor")]
    [SerializeField] private int shapeThumb = 90;
    [SerializeField] private int shapeIndex = 90;
    [SerializeField] private int shapeMiddle = 90;

    [Header("Softness Factor")]
    [SerializeField] private int k_soft = 10; // softness 用定数（加算/減算する最大値）

    [Header("Inertia Factors")]
    [SerializeField] private float k_inertia_x = 1f;
    [SerializeField] private float k_inertia_y = 1f;

    [Header("Torque Factors")]
    [SerializeField] private float k_torque = 1f;

    [Header("position and particle")]
    [SerializeField] private Transform Bottle;
    [SerializeField] private Transform CoM_origin;
    [SerializeField] private Transform CoM;
    [SerializeField] private ParticleSystem particleSystem; // 例: 水がこぼれるエフェクト用
    [SerializeField] private float graspPositionOffset = 0f;

    [Header("Debug Corrections")]
    [SerializeField] private float debugHorizontalInertia = 0f;
    [SerializeField] private float debugVerticalInertia = 0f;
    [SerializeField] private float debugTorque = 0f;

    private Rigidbody comRb;
    private Coroutine oscRegistrationCoroutine;
    private bool isOSCRegistered = false;

    private void Awake()
    {
        if (CoM != null)
        {
            comRb = CoM.GetComponent<Rigidbody>();
        }
    }

    void OnEnable()
    {
        oscRegistrationCoroutine = StartCoroutine(RegisterOSCManager());
    }

    void OnDisable()
    {
        if (oscRegistrationCoroutine != null)
        {
            StopCoroutine(oscRegistrationCoroutine);
            oscRegistrationCoroutine = null;
        }
        if (isOSCRegistered && OSCManager.Instance != null)
        {
            OSCManager.Instance.DataReceived -= HandleOSCData;
            isOSCRegistered = false;
        }
    }

    private IEnumerator RegisterOSCManager()
    {
        while (OSCManager.Instance == null)
        {
            yield return null; // 次のフレームまで待機
        }
        OSCManager.Instance.DataReceived += HandleOSCData;
        isOSCRegistered = true;
    }

    public void HandleOSCData(string address, object data)
    {
        if (address == "/right/ft")
        {
            if (data is float value)
            {
                currentForceValue = value;
                mappedValue = MapFloatToInt(currentForceValue, inputMin, inputMax, outputMin, outputMax);
            }
        }
    }

    void FixedUpdate()
    {
        // Particle control:
        if (Bottle != null && particleSystem != null)
        {
            float tiltAngle = Vector3.Angle(Bottle.up, Vector3.up);
            if (tiltAngle >= 90f)
            {
                particleSystem.Emit(1);
            }
        }

        // 指の動作（傾きに基づく各種補正処理）
        if (grabPropertiesOSC != null && grabWithKeyboard != null && grabWithKeyboard.isGrabbing)
        {
            // Softness factor:
            float softnessAdjustment = MapFloatToFloat(currentForceValue, inputMin, inputMax, 0f, k_soft);
            // 親指と中指は加算，人差し指は減算
            float thumbVal = shapeThumb + softnessAdjustment;
            float indexVal = shapeIndex - softnessAdjustment;
            float middleVal = shapeMiddle + softnessAdjustment;

            // Ft の下限クランプと epsilon を適用
            float safeFt = Mathf.Max(currentForceValue, 2000f);
            float epsilon = 1f;

            // horizontal Inertia factor
            if (Bottle != null && CoM_origin != null && CoM != null)
            {
                float horizontalDiff = Bottle.position.y - CoM_origin.position.y + graspPositionOffset;
                float comHorizontalDiff = CoM_origin.position.x - CoM.position.x;
                float mass = (comRb != null) ? comRb.mass : 1f;
                float inertiaAdjustment = k_inertia_x * comHorizontalDiff * mass * horizontalDiff / (safeFt + epsilon);
                thumbVal += inertiaAdjustment;
                indexVal += inertiaAdjustment;
                middleVal += inertiaAdjustment;
                debugHorizontalInertia = inertiaAdjustment;
            }

            //// Torque factor
            //if (Bottle != null && CoM_origin != null && CoM != null)
            //{
            //    float horizontalDiff = Bottle.position.y - CoM_origin.position.y + graspPositionOffset;
            //    float mass = (comRb != null) ? comRb.mass : 1f;
            //    // ボトルの上方向と鉛直下方向(Vector3.down)とのなす角を求める
            //    float angle = Vector3.Angle(Bottle.up, Vector3.down);
            //    // x軸方向を正として符号を決定
            //    float cosFactor = Mathf.Cos(angle * Mathf.Deg2Rad) * Mathf.Sign(Bottle.up.x);
            //    float torqueAdjustment = k_torque * mass * horizontalDiff * cosFactor / (safeFt + epsilon);
            //    thumbVal += torqueAdjustment;
            //    indexVal += torqueAdjustment;
            //    middleVal += torqueAdjustment;
            //    debugTorque = torqueAdjustment;
            //}

            // vertical Inertia factor
            if (CoM_origin != null && CoM != null)
            {
                float verticalDiff = CoM_origin.position.y - CoM.position.y;
                float mass = (comRb != null) ? comRb.mass : 1f;
                float verticalAdjustment = k_inertia_y * verticalDiff * mass / (safeFt + epsilon);
                thumbVal -= verticalAdjustment;
                indexVal += verticalAdjustment;
                middleVal += verticalAdjustment;
                debugVerticalInertia = verticalAdjustment;
            }

            // 最終値を OSC 出力用に反映（整数に丸める）
            grabPropertiesOSC.thumbValue = Mathf.RoundToInt(thumbVal);
            grabPropertiesOSC.indexValue = Mathf.RoundToInt(indexVal);
            grabPropertiesOSC.middleValue = Mathf.RoundToInt(middleVal);
        }
    }

    public int MapFloatToInt(float value, float inMin, float inMax, int outMin, int outMax)
    {
        value = Mathf.Clamp(value, inMin, inMax);
        float t = (value - inMin) / (inMax - inMin);
        return Mathf.RoundToInt(Mathf.Lerp(outMin, outMax, t));
    }

    public float MapFloatToFloat(float value, float inMin, float inMax, float outMin, float outMax)
    {
        value = Mathf.Clamp(value, inMin, inMax);
        float t = (value - inMin) / (inMax - inMin);
        return Mathf.Lerp(outMin, outMax, t);
    }
}
