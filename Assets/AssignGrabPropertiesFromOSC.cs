using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script listens for specific OSC messages and assigns their values
/// to the corresponding properties in the SendGrabPropertiesWithOSC component.
/// </summary>
public class AssignGrabPropertiesFromOSC : MonoBehaviour
{
    [Header("OSC Settings")]
    [Tooltip("Reference to the OSC Manager.")]
    [SerializeField] private OSCManager oscManager; // Ensure this is assigned in the Inspector or via code

    [Header("Grab Properties")]
    [Tooltip("Reference to the component that holds grab properties.")]
    [SerializeField] private SendGrabPropertiesWithOSC grabPropertiesOSC;

    // Define the OSC addresses to listen for
    private readonly string tactileThumbAddress = "/tactile/thumb";
    private readonly string tactileIndexAddress = "/tactile/index";
    private readonly string tactileMiddleAddress = "/tactile/middle";

    void Start()
    {
        // If OSCManager is not assigned in the Inspector, try to find it in the scene
        if (oscManager == null)
        {
            oscManager = OSCManager.Instance;
        }

        if (oscManager != null)
        {
            // Subscribe to the DataReceived event
            oscManager.DataReceived += HandleOSCData;
        }
        else
        {
            Debug.LogError("OSCManager instance not found. Please ensure OSCManager is present in the scene.");
        }

        // Validate grabPropertiesOSC reference
        if (grabPropertiesOSC == null)
        {
            Debug.LogError("SendGrabPropertiesWithOSC is not assigned. Please assign it in the Inspector.");
        }
    }

    void OnDestroy()
    {
        if (oscManager != null)
        {
            // Unsubscribe from the DataReceived event to prevent memory leaks
            oscManager.DataReceived -= HandleOSCData;
        }
    }

    /// <summary>
    /// Handles incoming OSC data and assigns values to grab properties based on the OSC address.
    /// </summary>
    /// <param name="address">The OSC address of the incoming message.</param>
    /// <param name="data">The data payload of the OSC message.</param>
    private void HandleOSCData(string address, object data)
    {
        if (grabPropertiesOSC == null)
        {
            Debug.LogWarning("grabPropertiesOSC is not assigned. Cannot assign OSC values.");
            return;
        }

        // Determine which OSC address was received and assign the value accordingly
        switch (address)
        {
            case "/tactile/thumb":
                grabPropertiesOSC.thumbValue = ConvertToInt(data, "thumbValue");
                break;

            case "/tactile/index":
                grabPropertiesOSC.indexValue = ConvertToInt(data, "indexValue");
                break;

            case "/tactile/middle":
                grabPropertiesOSC.middleValue = ConvertToInt(data, "middleValue");
                break;

            // Add more cases here if you have additional tactile sensors
            default:
                // If the OSC address is not one we're interested in, ignore it
                break;
        }
    }

    /// <summary>
    /// Converts the incoming OSC data to an integer. Logs a warning if the data type is unsupported.
    /// </summary>
    /// <param name="data">The OSC data payload.</param>
    /// <param name="propertyName">The name of the property being assigned (for logging purposes).</param>
    /// <returns>The converted integer value, or 0 if conversion fails.</returns>
    private int ConvertToInt(object data, string propertyName)
    {
        if (data is int intValue)
        {
            return intValue;
        }
        else if (data is float floatValue)
        {
            return Mathf.RoundToInt(floatValue);
        }
        else if (data is double doubleValue)
        {
            return Mathf.RoundToInt((float)doubleValue);
        }
        else
        {
            Debug.LogWarning($"Unsupported data type for {propertyName}: {data.GetType()}");
            return 0;
        }
    }
}
