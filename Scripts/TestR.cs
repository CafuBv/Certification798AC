using UnityEngine;

public class TestR : MonoBehaviour
{


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.LogError("RECENTER REQUEST");
            OVRManager.display.RecenterPose();
        }
    }
}
