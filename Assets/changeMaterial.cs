using UnityEngine;

public class changeMaterial : MonoBehaviour
{
    public Material newMaterial;   
    private Renderer rend;
    private bool hasChanged = false;  

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasChanged) return;  

        if (other.CompareTag("Player"))
        {
            rend.material = newMaterial;
            hasChanged = true;   
        }
    }
}
