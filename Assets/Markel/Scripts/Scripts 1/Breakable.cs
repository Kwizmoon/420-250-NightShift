using UnityEngine;

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Breakable : MonoBehaviour
{
    [Header("Seuil de casse")]
    [Tooltip("Changement de vitesse (m/s) à partir duquel l'objet casse. " +
             "~3 = verre très fragile, ~5 = fragile, ~8 = solide.")]
    [SerializeField] private float breakSpeed = 4f;

    [Header("Casse automatique")]
    [Tooltip("L'objet se brise tout seul après un délai tiré au hasard entre X (minimum) et Y (maximum), " +
             "en secondes. Exemple : 60 et 600 = entre 1 et 10 minutes. 0 et 0 = désactivé.")]
    [SerializeField] private Vector2 autoBreakRange = Vector2.zero;
    [Tooltip("Si coché (avec Respawn), l'objet se brise de nouveau après chaque retour.")]
    [SerializeField] private bool repeatAutoBreak = true;

    [Header("Retour à la place")]
    [Tooltip("Si coché, l'objet n'est pas détruit : il réapparaît à sa place d'origine.")]
    [SerializeField] private bool respawn = false;
    [Tooltip("Secondes entre la casse et le retour de l'objet.")]
    [SerializeField] private float respawnDelay = 5f;

    [Header("Son")]
    [Tooltip("Un son est choisi au hasard dans cette liste (ex : Assets/Sounds/Glass).")]
    [SerializeField] private AudioClip[] breakSounds;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    [Header("Éclats")]
    [Tooltip("Optionnel : prefab de débris instancié à la casse. " +
             "Si vide, des petits cubes avec le même matériau sont générés.")]
    [SerializeField] private GameObject debrisPrefab;
    [SerializeField] private int shardCount = 8;
    [SerializeField] private float shardLifetime = 6f;
    [SerializeField] private float shardForce = 2f;

    private Rigidbody rb;
    private bool broken;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Transform originalParent;
    private bool wasKinematic;
    private Renderer[] renderers;
    private bool[] rendererStates;
    private Collider[] colliders;
    private bool[] colliderStates;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        startPosition = transform.position;
        startRotation = transform.rotation;
        originalParent = transform.parent;
        wasKinematic = rb.isKinematic;

        renderers = GetComponentsInChildren<Renderer>(true);
        rendererStates = new bool[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) rendererStates[i] = renderers[i].enabled;

        colliders = GetComponentsInChildren<Collider>(true);
        colliderStates = new bool[colliders.Length];
        for (int i = 0; i < colliders.Length; i++) colliderStates[i] = colliders[i].enabled;
    }

    private void Start()
    {
        if (HasAutoBreak()) StartCoroutine(AutoBreak());
    }

    private bool HasAutoBreak()
    {
        return autoBreakRange.y > 0f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (broken) return;

        if (BreakRules.ShouldBreak(collision.impulse.magnitude, rb.mass, breakSpeed))
        {
            Break(collision.GetContact(0).point);
        }
    }

    public void Break()
    {
        Break(transform.position);
    }

    private IEnumerator AutoBreak()
    {
        float minDelay = Mathf.Max(0f, Mathf.Min(autoBreakRange.x, autoBreakRange.y));
        float maxDelay = Mathf.Max(0f, Mathf.Max(autoBreakRange.x, autoBreakRange.y));
        yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

       
        while (transform.parent != originalParent) yield return null;

        Break();
    }

    private void Break(Vector3 point)
    {
        if (broken) return;
        broken = true;

        if (breakSounds != null && breakSounds.Length > 0)
        {
            AudioClip clip = breakSounds[Random.Range(0, breakSounds.Length)];
            if (clip != null) AudioSource.PlayClipAtPoint(clip, point, volume);
        }

        if (debrisPrefab != null)
        {
            Instantiate(debrisPrefab, transform.position, transform.rotation);
        }
        else
        {
            SpawnShards(); 
        }

        if (respawn)
        {
            Hide();
            StartCoroutine(RespawnAfterDelay());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    
    private void Hide()
    {
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;

        foreach (Renderer r in renderers) r.enabled = false;
        foreach (Collider c in colliders) c.enabled = false;
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(Mathf.Max(0.1f, respawnDelay));

        transform.SetPositionAndRotation(startPosition, startRotation);

        for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = rendererStates[i];
        for (int i = 0; i < colliders.Length; i++) colliders[i].enabled = colliderStates[i];

        rb.isKinematic = wasKinematic;
        if (!wasKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        broken = false;

        if (HasAutoBreak() && repeatAutoBreak) StartCoroutine(AutoBreak());
    }

    private void SpawnShards()
    {
        Renderer[] shardRenderers = GetComponentsInChildren<Renderer>();
        if (shardRenderers.Length == 0) return;

        Bounds bounds = shardRenderers[0].bounds;
        for (int i = 1; i < shardRenderers.Length; i++) bounds.Encapsulate(shardRenderers[i].bounds);

        Material material = shardRenderers[0].sharedMaterial;
        float edge = Mathf.Clamp(bounds.size.magnitude / 8f, 0.03f, 0.25f);
        Vector3 inheritedVelocity = rb.isKinematic ? Vector3.zero : rb.linearVelocity * 0.5f;

        for (int i = 0; i < shardCount; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z));

            GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shard.name = name + "_shard";
            shard.transform.SetPositionAndRotation(position, Random.rotation);
            shard.transform.localScale = new Vector3(
                edge * Random.Range(0.5f, 1.2f),
                edge * Random.Range(0.3f, 0.8f),
                edge * Random.Range(0.5f, 1.2f));

            if (material != null) shard.GetComponent<Renderer>().sharedMaterial = material;

            Rigidbody shardBody = shard.AddComponent<Rigidbody>();
            shardBody.mass = 0.05f;
            shardBody.linearVelocity = inheritedVelocity;
            Vector3 outward = (position - bounds.center).normalized;
            shardBody.AddForce((outward + Random.insideUnitSphere * 0.5f) * shardForce * 0.1f,
                               ForceMode.Impulse);

            Destroy(shard, shardLifetime);
        }
    }
}
/*
[RequireComponent(typeof(Rigidbody))]
public class Breakable : MonoBehaviour
{
    [Header("Seuil de casse")]
    [Tooltip("Changement de vitesse (m/s) à partir duquel l'objet casse. " +
             "~3 = verre très fragile, ~5 = fragile, ~8 = solide.")]
    [SerializeField] private float breakSpeed = 4f;

    [Header("Son")]
    [Tooltip("Un son est choisi au hasard dans cette liste (ex : Assets/Sounds/Glass).")]
    [SerializeField] private AudioClip[] breakSounds;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    [Header("Éclats")]
    [Tooltip("Optionnel : prefab de débris instancié à la casse. " +
             "Si vide, des petits cubes avec le même matériau sont générés.")]
    [SerializeField] private GameObject debrisPrefab;
    [SerializeField] private int shardCount = 8;
    [SerializeField] private float shardLifetime = 6f;
    [SerializeField] private float shardForce = 2f;

    private Rigidbody rb;
    private bool broken;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (broken) return;

        float speedChange = collision.impulse.magnitude / rb.mass;
        if (speedChange >= breakSpeed)
        {
            Break(collision.GetContact(0).point);
        }
    }
    public void Break()
    {
        Break(transform.position);
    }

    private void Break(Vector3 point)
    {
        if (broken) return;
        broken = true;

        if (breakSounds != null && breakSounds.Length > 0)
        {
            AudioClip clip = breakSounds[Random.Range(0, breakSounds.Length)];
            if (clip != null) AudioSource.PlayClipAtPoint(clip, point, volume);
        }

        if (debrisPrefab != null)
        {
            Instantiate(debrisPrefab, transform.position, transform.rotation);
        }
        else
        {
            SpawnShards();
        }

        Destroy(gameObject);
    }

    private void SpawnShards()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);

        Material material = renderers[0].sharedMaterial;
        float edge = Mathf.Clamp(bounds.size.magnitude / 8f, 0.03f, 0.25f);
        Vector3 inheritedVelocity = rb.linearVelocity * 0.5f;

        for (int i = 0; i < shardCount; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z));

            GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shard.name = name + "_shard";
            shard.transform.SetPositionAndRotation(position, Random.rotation);
            shard.transform.localScale = new Vector3(
                edge * Random.Range(0.5f, 1.2f),
                edge * Random.Range(0.3f, 0.8f),
                edge * Random.Range(0.5f, 1.2f));

            if (material != null) shard.GetComponent<Renderer>().sharedMaterial = material;

            Rigidbody shardBody = shard.AddComponent<Rigidbody>();
            shardBody.mass = 0.05f;
            shardBody.linearVelocity = inheritedVelocity;
            Vector3 outward = (position - bounds.center).normalized;
            shardBody.AddForce((outward + Random.insideUnitSphere * 0.5f) * shardForce * 0.1f,
                               ForceMode.Impulse);

            Destroy(shard, shardLifetime);
        }
    }
}
*/ 