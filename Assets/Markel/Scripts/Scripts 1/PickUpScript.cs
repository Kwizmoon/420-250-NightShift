using UnityEngine;

public class PickUpScript : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("La racine du joueur. Si vide, la racine de la caméra est utilisée.")]
    [SerializeField] private GameObject player;
    [Tooltip("Point vide placé devant la caméra, où l'objet est tenu.")]
    [SerializeField] private Transform holdPos;

    [Header("Réglages")]
    [SerializeField] private float throwForce = 500f;
    [SerializeField] private float pickUpRange = 5f;
    [SerializeField] private float rotationSensitivity = 1f;

    [Header("Touches, tag et layer")]
    [SerializeField] private KeyCode pickUpKey = KeyCode.E;   
    [SerializeField] private KeyCode rotateKey = KeyCode.R;   
    [SerializeField] private string pickUpTag = "canPickUp";  
    [SerializeField] private string holdLayerName = "holdLayer";

    private GameObject heldObj;
    private Rigidbody heldRb;
    private Collider[] heldColliders;
    private Transform originalParent;
    private int originalLayer;

    private Collider[] playerColliders;
    private int holdLayer;
    private bool canDrop = true; 

    private void Awake()
    {
        if (player == null) player = transform.root.gameObject;
        playerColliders = player.GetComponentsInChildren<Collider>();

        holdLayer = LayerMask.NameToLayer(holdLayerName);
        if (holdLayer < 0)
        {
            Debug.LogWarning($"PickUpScript : le layer « {holdLayerName} » n'existe pas. " +
                             "Crée-le dans Tag/Layer, sinon l'objet tenu peut traverser le décor.", this);
        }

        if (holdPos == null)
        {
            Debug.LogError("PickUpScript : « Hold Pos » n'est pas assigné.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(pickUpKey))
        {
            if (heldObj == null) TryPickUp();
            else if (canDrop) Release(false);
        }

        if (heldObj != null)
        {
            heldObj.transform.position = holdPos.position; // garde l'objet à sa place de main
            HandleRotation();

            if (Input.GetKeyDown(KeyCode.Mouse0) && canDrop) Release(true); // clic gauche = lancer
        }
    }

    private void TryPickUp()
    {
        // Rayon depuis la caméra vers l'avant.
        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, pickUpRange)) return;

        // hit.rigidbody fonctionne même si le collider est sur un enfant de l'objet.
        Rigidbody rb = hit.rigidbody;
        if (rb == null || !rb.CompareTag(pickUpTag)) return;

        heldObj = rb.gameObject;
        heldRb = rb;
        heldColliders = heldObj.GetComponentsInChildren<Collider>();
        originalParent = heldObj.transform.parent;
        originalLayer = heldObj.layer;

        heldRb.isKinematic = true;
        heldObj.transform.SetParent(holdPos);
        if (holdLayer >= 0) heldObj.layer = holdLayer;

        SetIgnorePlayerCollision(true); // évite les bugs de collision avec le joueur
    }

    private void Release(bool throwIt)
    {
        StopClipping(); // empêche l'objet de finir dans un mur

        SetIgnorePlayerCollision(false);
        heldObj.layer = originalLayer;
        heldObj.transform.SetParent(originalParent, true);
        heldRb.isKinematic = false;

        if (throwIt) heldRb.AddForce(transform.forward * throwForce);

        heldObj = null;
        heldRb = null;
        heldColliders = null;
    }

    private void HandleRotation()
    {
        if (Input.GetKey(rotateKey))
        {
            canDrop = false;

            float x = Input.GetAxis("Mouse X") * rotationSensitivity;
            float y = Input.GetAxis("Mouse Y") * rotationSensitivity;
            heldObj.transform.Rotate(Vector3.down, x);
            heldObj.transform.Rotate(Vector3.right, y);
        }
        else
        {
            canDrop = true;
        }
    }

    // Si un mur se trouve entre la caméra et l'objet, on ramène l'objet près de la caméra.
    private void StopClipping()
    {
        float clipRange = Vector3.Distance(heldObj.transform.position, transform.position);
        RaycastHit[] hits = Physics.RaycastAll(transform.position, transform.forward, clipRange);

        // Plus d'un résultat = on a touché autre chose que l'objet tenu.
        if (hits.Length > 1)
        {
            // Léger décalage vers le bas. Si le joueur est petit, utilise une valeur plus faible (ex : -0.1f).
            heldObj.transform.position = transform.position + new Vector3(0f, -0.5f, 0f);
        }
    }

    private void SetIgnorePlayerCollision(bool ignore)
    {
        foreach (Collider held in heldColliders)
        {
            foreach (Collider body in playerColliders)
            {
                Physics.IgnoreCollision(held, body, ignore);
            }
        }
    }
}
