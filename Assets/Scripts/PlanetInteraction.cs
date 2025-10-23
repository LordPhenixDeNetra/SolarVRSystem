// Script: PlanetInteraction.cs
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PlanetInteraction : MonoBehaviour
{
    [SerializeField] private Planet planet;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private float highlightScale = 1.2f;
    
    private Vector3 originalScale;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable;
    
    void Start()
    {
        originalScale = transform.localScale;
        
        // Ajouter l'interaction VR
        interactable = gameObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        
        interactable.selectEntered.AddListener(OnSelect);
        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
    }
    
    void OnSelect(SelectEnterEventArgs args)
    {
        planet.ShowInfo();
        // Afficher le panneau d'informations
        if (infoPanel != null)
        {
            infoPanel.SetActive(true);
        }
    }
    
    void OnHoverEnter(HoverEnterEventArgs args)
    {
        // Agrandir légèrement la planète
        transform.localScale = originalScale * highlightScale;
    }
    
    void OnHoverExit(HoverExitEventArgs args)
    {
        transform.localScale = originalScale;
    }
}