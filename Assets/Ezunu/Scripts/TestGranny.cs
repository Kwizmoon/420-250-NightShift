using UnityEngine;

public class TestGranny : MonoBehaviour
{
    [SerializeField] private GrannyEnemyController granny;
    [SerializeField] private float delai = 3f;

    private void Start()
    {
        if (granny == null)
        {
            Debug.LogError("TestGranny : granny n'est pas assigné", this);
            return;
        }

        Debug.Log("TestGranny : transformation dans " + delai + " secondes");
        Invoke(nameof(Declencher), delai);
    }

    private void Declencher()
    {
        Debug.Log("TestGranny : transformation demandée");
        granny.Activer();
    }
}