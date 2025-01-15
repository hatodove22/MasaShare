using System.Collections;
using UnityEngine;

namespace Deform
{
    public class DeformByForce : MonoBehaviour
    {
        [SerializeField] private CurveScaleDeformer curveScaleDeformer; // CurveScaleDeformerへの参照
        [SerializeField] private SquashAndStretchDeformer squashAndStretchDeformer; // SquashAndStretchDeformerへの参照
        [SerializeField] private string oscAddress = "/right/ft"; // OSCアドレス
        [SerializeField] private float inputMin = 0f; // forceValueの最小値
        [SerializeField] private float inputMax = 4095f; // forceValueの最大値
        [SerializeField] private float factorMin = 0f; // factorの最小値
        [SerializeField] private float factorMax = -0.5f; // factorの最大値

        private void Start()
        {
            // OSCManagerからデータ受信イベントにハンドラを登録
            OSCManager.Instance.DataReceived += HandleOSCData;
        }

        private void OnDestroy()
        {
            if (OSCManager.Instance != null)
            {
                OSCManager.Instance.DataReceived -= HandleOSCData;
            }
        }

        /// <summary>
        /// OSCデータを処理する関数
        /// </summary>
        /// <param name="address">OSCアドレス</param>
        /// <param name="data">受信データ</param>
        private void HandleOSCData(string address, object data)
        {
            if (address == oscAddress) // 指定したOSCアドレスと一致するか確認
            {
                if (data is float value)
                {
                    // forceValueをfactorにマッピング
                    float mappedFactor = MapFloat(value, inputMin, inputMax, factorMin, factorMax);

                    // CurveScaleDeformerのfactorを更新
                    if (curveScaleDeformer != null)
                    {
                        curveScaleDeformer.Factor = mappedFactor;
                        //Debug.Log($"Updated CurveScaleDeformer factor to: {mappedFactor}");
                    }

                    // SquashAndStretchDeformerのfactorを更新
                    if (squashAndStretchDeformer != null)
                    {
                        squashAndStretchDeformer.Factor = mappedFactor;
                        //Debug.Log($"Updated SquashAndStretchDeformer factor to: {mappedFactor}");
                    }
                }
                else
                {
                    Debug.LogWarning($"Unsupported data type received for OSC value: {data.GetType()}");
                }
            }
        }

        /// <summary>
        /// float値を範囲内でマッピングする関数
        /// </summary>
        /// <param name="value">入力値</param>
        /// <param name="inMin">入力範囲の最小値</param>
        /// <param name="inMax">入力範囲の最大値</param>
        /// <param name="outMin">出力範囲の最小値</param>
        /// <param name="outMax">出力範囲の最大値</param>
        /// <returns>マップされた値</returns>
        private float MapFloat(float value, float inMin, float inMax, float outMin, float outMax)
        {
            // 値を範囲内にクランプ
            value = Mathf.Clamp(value, inMin, inMax);

            // 線形補間で値を変換
            return Mathf.Lerp(outMin, outMax, (value - inMin) / (inMax - inMin));
        }
    }
}
