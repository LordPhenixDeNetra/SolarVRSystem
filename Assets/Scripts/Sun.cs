using UnityEngine;

public class Sun : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private Light sunLight;
    
    void Start()
    {
        // Ajouter une lumière
        if (sunLight == null)
        {
            sunLight = gameObject.AddComponent<Light>();
            sunLight.type = LightType.Point;
            sunLight.range = 200f;
            sunLight.intensity = 2f;
            sunLight.color = Color.yellow;
        }
    }
    
    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
