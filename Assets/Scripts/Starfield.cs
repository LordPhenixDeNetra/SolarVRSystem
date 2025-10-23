// Script: Starfield.cs
using UnityEngine;

public class Starfield : MonoBehaviour
{
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private int numberOfStars = 1000;
    [SerializeField] private float fieldRadius = 500f;
    
    void Start()
    {
        CreateStarfield();
    }
    
    void CreateStarfield()
    {
        for (int i = 0; i < numberOfStars; i++)
        {
            Vector3 randomPosition = Random.insideUnitSphere * fieldRadius;
            GameObject star = Instantiate(starPrefab, randomPosition, Quaternion.identity, transform);
            star.transform.localScale = Vector3.one * Random.Range(0.1f, 0.5f);
        }
    }
}