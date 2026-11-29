using UnityEngine;

public class ObjectRandomSpawn1 : MonoBehaviour
{
    [Header("Objets et positions")]
    [Tooltip("Les objets à déplacer.")]
    [SerializeField] private Transform[] objects;
    [Tooltip("Les positions possibles. Il en faut au moins autant que d'objets.")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Timing")]
    [Tooltip("Secondes entre deux changements de place (mets 5 pour tester).")]
    [SerializeField] private float interval = 20f;

    
    private Transform[] initialParents;

    private void Start()
    {
        if (objects == null || spawnPoints == null || spawnPoints.Length < objects.Length)
        {
            Debug.LogWarning("ObjectRandomSpawn1 : il faut au moins autant de Spawn Points que d'objets.", this);
            enabled = false;
            return;
        }

        initialParents = new Transform[objects.Length];
        for (int i = 0; i < objects.Length; i++)
        {
            initialParents[i] = objects[i] != null ? objects[i].parent : null;
        }

        MoveObjects(); 
        float repeat = Mathf.Max(0.1f, interval);
        InvokeRepeating(nameof(MoveObjects), repeat, repeat);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void MoveObjects()
    {
        
        Transform[] shuffled = (Transform[])spawnPoints.Clone();
        for (int i = shuffled.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }

        for (int i = 0; i < objects.Length; i++)
        {
            Transform obj = objects[i];
            if (obj == null) continue;                     
            if (obj.parent != initialParents[i]) continue; 

            obj.position = shuffled[i].position;

            
            if (obj.TryGetComponent(out Rigidbody rb) && !rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }
}
