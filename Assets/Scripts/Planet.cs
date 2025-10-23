// Script: Planet.cs
using UnityEngine;

public class Planet : MonoBehaviour
{
    [Header("Orbital Settings")]
    [SerializeField] private Transform orbitCenter; // Le Soleil
    [SerializeField] private float orbitSpeed = 10f;
    [SerializeField] private float orbitDistance = 20f;
    [SerializeField] private float orbitTilt = 0f;
    
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 50f;
    
    [Header("Planet Info")]
    [SerializeField] private string planetName;
    [SerializeField] private string planetInfo;
    
    private float currentAngle = 0f;
    
    void Start()
    {
        // Position initiale aléatoire sur l'orbite
        currentAngle = Random.Range(0f, 360f);
        UpdatePosition();
    }
    
    void Update()
    {
        // Rotation sur elle-même
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Orbite autour du Soleil
        currentAngle += orbitSpeed * Time.deltaTime;
        UpdatePosition();
    }
    
    void UpdatePosition()
    {
        float radians = currentAngle * Mathf.Deg2Rad;
        float x = Mathf.Cos(radians) * orbitDistance;
        float z = Mathf.Sin(radians) * orbitDistance;
        
        Vector3 position = orbitCenter.position + new Vector3(x, 0, z);
        transform.position = position;
    }
    
    // Pour l'interaction VR
    public void ShowInfo()
    {
        Debug.Log($"{planetName}: {planetInfo}");
        // Ici vous pouvez afficher un panneau UI avec les infos
    }
}