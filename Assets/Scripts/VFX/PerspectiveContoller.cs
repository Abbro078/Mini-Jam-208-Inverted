using UnityEngine;

public class InvertCircleController : MonoBehaviour
{
    [Header("Controls")]
    public bool isInverted = false;
    public float transitionSpeed = 3f;

    private float targetRadius = 0f;
    private float currentRadius = 0f;

    public static InvertCircleController Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        Shader.SetGlobalFloat("_Radius", 0f);
    }

    void Update()
    {
        if (isInverted)
        {
            targetRadius = 1.5f; 
        }
        else
        {
            targetRadius = 0f;
        }

        currentRadius = Mathf.Lerp(currentRadius, targetRadius, Time.deltaTime * transitionSpeed);

        Shader.SetGlobalFloat("_Radius", currentRadius);
    }

    public void TriggerInvert()
    {
        isInverted = true;
    }

    public void RemoveInvert()
    {
        isInverted = false;
    }
}