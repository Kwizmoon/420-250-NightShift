using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float distanceInteraction = 2.5f;
    [SerializeField] private GameObject indicationInteraction; 

    private InputAction interagir;
    private Door porteVisee;

    void Awake()
    {
        interagir = new InputAction("Interagir", InputActionType.Button, "<Keyboard>/e");
    }

    void OnEnable() { interagir.Enable(); }
    void OnDisable() { interagir.Disable(); }

    void Update()
    {
        if (GameRules.IsGameOver) return; 

        porteVisee = TrouverPorteVisee();

        if (indicationInteraction != null)
            indicationInteraction.SetActive(porteVisee != null);

        if (porteVisee != null && interagir.WasPressedThisFrame())
            porteVisee.Basculer();
    }

    private Door TrouverPorteVisee()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distanceInteraction))
            return hit.collider.GetComponentInParent<Door>();
        return null;
    }
}