using UnityEngine;
using UnityEngine.InputSystem;
public class ILLBEYOURROUNDABOUT : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            transform.Rotate(0, 0, 120);
            Debug.Log("PERFECT ROTATION (L)");
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            transform.Rotate(0, 0, -120);
            Debug.Log("PERFECT ROTATION (R)");
        }
    }
}
