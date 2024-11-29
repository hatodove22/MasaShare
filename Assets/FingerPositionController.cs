using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FingerPositionController : MonoBehaviour
{
    [SerializeField]
    private float forceStrength = 0.01f; // InspectorÇ≈í≤êÆâ¬î\Ç»óÕÇÃã≠Ç≥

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
