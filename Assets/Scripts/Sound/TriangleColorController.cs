using UnityEngine;
using System.Collections;
using Debug = UnityEngine.Debug;

public class TriangleColorController : MonoBehaviour
{
    [Header("Triangle Settings")]
    public float triangleSize = 1.0f;
    public Vector2 screenPosition = new Vector2(0, 0);

    [Header("Command Colors")]
    public Color attackColor = Color.red;
    public Color defendColor = Color.blue;
    public Color jumpColor = Color.green;
    public Color specialColor = Color.yellow;
    public Color powerColor = Color.magenta;
    public Color comboColor = Color.cyan;
    public Color ultimateColor = new Color(1f, 0.5f, 0f); // Orange
    public Color dashColor = Color.gray;
    public Color defaultColor = Color.white;

    private Material triangleMaterial;
    private Mesh triangleMesh;
    private SpeechRecognition speechRecognition;

    void Start()
    {
        Debug.Log("🎨 TriangleColorController: Initializing");

        // Create triangle material
        CreateTriangleMaterial();

        // Create triangle mesh
        CreateTriangleMesh();

        // Find speech recognition system
        speechRecognition = FindObjectOfType<SpeechRecognition>();
        if (speechRecognition != null)
        {
            // Subscribe to voice commands
            Debug.Log("🎨 Connected to Speech Recognition system");
        }
        else
        {
            Debug.LogError("🎨 Could not find Speech Recognition system!");
        }
    }

    void CreateTriangleMaterial()
    {
        // Create a simple unlit material
        Shader shader = Shader.Find("Unlit/Color");
        triangleMaterial = new Material(shader);
        triangleMaterial.color = defaultColor;

        Debug.Log("🎨 Triangle material created");
    }

    void CreateTriangleMesh()
    {
        triangleMesh = new Mesh();
        triangleMesh.name = "Triangle";

        // Triangle vertices (equilateral triangle)
        Vector3[] vertices = new Vector3[3];
        vertices[0] = new Vector3(0, triangleSize, 0); // Top
        vertices[1] = new Vector3(-triangleSize, -triangleSize, 0); // Bottom left
        vertices[2] = new Vector3(triangleSize, -triangleSize, 0); // Bottom right

        // Triangle indices
        int[] triangles = new int[] { 0, 1, 2 };

        // UV coordinates
        Vector2[] uv = new Vector2[3];
        uv[0] = new Vector2(0.5f, 1f);
        uv[1] = new Vector2(0f, 0f);
        uv[2] = new Vector2(1f, 0f);

        triangleMesh.vertices = vertices;
        triangleMesh.triangles = triangles;
        triangleMesh.uv = uv;
        triangleMesh.RecalculateNormals();

        Debug.Log("🎨 Triangle mesh created");
    }

    void Update()
    {
        // Check for voice commands and change color accordingly
        if (speechRecognition != null && speechRecognition.lastRecognizedCommand != "None")
        {
            string command = speechRecognition.lastRecognizedCommand.ToLower();
            ChangeColorBasedOnCommand(command);
        }

        // Manual color testing with number keys
        if (Input.GetKeyDown(KeyCode.Alpha1)) ChangeColor(attackColor, "Attack");
        if (Input.GetKeyDown(KeyCode.Alpha2)) ChangeColor(defendColor, "Defend");
        if (Input.GetKeyDown(KeyCode.Alpha3)) ChangeColor(jumpColor, "Jump");
        if (Input.GetKeyDown(KeyCode.Alpha4)) ChangeColor(specialColor, "Special");
        if (Input.GetKeyDown(KeyCode.Alpha5)) ChangeColor(powerColor, "Power");
        if (Input.GetKeyDown(KeyCode.Alpha6)) ChangeColor(comboColor, "Combo");
        if (Input.GetKeyDown(KeyCode.Alpha7)) ChangeColor(ultimateColor, "Ultimate");
        if (Input.GetKeyDown(KeyCode.Alpha8)) ChangeColor(dashColor, "Dash");
        if (Input.GetKeyDown(KeyCode.Alpha0)) ChangeColor(defaultColor, "Default");
    }

    void ChangeColorBasedOnCommand(string command)
    {
        switch (command)
        {
            case "attack p1":
            case "attack p2":
                ChangeColor(attackColor, "Attack");
                break;
            case "defend":
                ChangeColor(defendColor, "Defend");
                break;
            case "jump":
                ChangeColor(jumpColor, "Jump");
                break;
            case "special":
                ChangeColor(specialColor, "Special");
                break;
            case "power":
                ChangeColor(powerColor, "Power");
                break;
            case "combo":
                ChangeColor(comboColor, "Combo");
                break;
            case "ultimate":
                ChangeColor(ultimateColor, "Ultimate");
                break;
            case "dash":
                ChangeColor(dashColor, "Dash");
                break;
            default:
                Debug.Log($"🎨 Unknown command for color change: {command}");
                break;
        }
    }

    void ChangeColor(Color newColor, string colorName)
    {
        if (triangleMaterial != null)
        {
            triangleMaterial.color = newColor;
            Debug.Log($"🎨 Triangle color changed to: {colorName} ({newColor})");

            // Optional: Add a flash effect
            StartCoroutine(FlashEffect());
        }
    }

    IEnumerator FlashEffect()
    {
        // Store original color
        Color originalColor = triangleMaterial.color;

        // Flash to white briefly
        triangleMaterial.color = Color.white;
        yield return new WaitForSeconds(0.1f);

        // Return to original color
        triangleMaterial.color = originalColor;
    }

    void OnRenderObject()
    {
        if (triangleMesh != null && triangleMaterial != null)
        {
            // Set up transformation matrix for screen position
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(screenPosition.x, screenPosition.y, 0),
                Quaternion.identity,
                Vector3.one
            );

            // Apply material and draw mesh
            triangleMaterial.SetPass(0);
            Graphics.DrawMeshNow(triangleMesh, matrix);
        }
    }

    void OnDestroy()
    {
        // Clean up resources
        if (triangleMesh != null)
        {
            DestroyImmediate(triangleMesh);
        }
        if (triangleMaterial != null)
        {
            DestroyImmediate(triangleMaterial);
        }

        Debug.Log("🎨 TriangleColorController: Cleaned up resources");
    }

    // Public method to be called from SpeechRecognition
    public void HandleVoiceCommand(string command)
    {
        Debug.Log($"🎨 Triangle received voice command: {command}");
        ChangeColorBasedOnCommand(command.ToLower());
    }
}