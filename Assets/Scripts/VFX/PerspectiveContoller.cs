using UnityEngine;

public class InvertCircleController : MonoBehaviour
{
    [Header("Controls")]
    public bool isInverted = false; // Check/Uncheck this in the inspector to test!
    public float transitionSpeed = 3f;

    // We need to go up to 1.5 so the circle reaches the far corners of the screen
    private float targetRadius = 0f;
    private float currentRadius = 0f;

    void Start()
    {
        // Start with the effect completely hidden
        Shader.SetGlobalFloat("_Radius", 0f);
    }

    void Update()
    {
        // 1. Determine how big the circle should be based on our bool
        if (isInverted)
        {
            targetRadius = 1.5f; // Fully expanded
        }
        else
        {
            targetRadius = 0f;   // Completely gone
        }

        // 2. Smoothly grow or shrink the circle
        currentRadius = Mathf.Lerp(currentRadius, targetRadius, Time.deltaTime * transitionSpeed);

        // 3. Send the size to the Shader
        Shader.SetGlobalFloat("_Radius", currentRadius);
    }

    // Call these from your player or enemy scripts!
    public void TriggerInvert()
    {
        isInverted = true;
    }

    public void RemoveInvert()
    {
        isInverted = false;
    }
}