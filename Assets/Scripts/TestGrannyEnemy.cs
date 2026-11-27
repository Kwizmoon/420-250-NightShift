using UnityEngine;
using UnityEngine.InputSystem;

public class TestGrannyEnemy : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GrannyEnemyController granny;
    void Start()
    {
        if (gameManager == null || granny == null)
        {
            Debug.LogError("TestGrannyEnemy : gameManager ou grandMere non assigné.", this);
            enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null) return; 
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            gameManager.terminerTache();
            Debug.Log("Tâche terminée : " + gameManager.TachesCompletes + "/" + gameManager.NombreTaches);
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            while (!gameManager.tachesFinis())
                gameManager.terminerTache();
            Debug.Log("Toutes les tâches terminées : la grand-mère se transforme.");
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
            Debug.Log("Grand-mère : état = " + granny.Etat + ", active = " + granny.EstActive);
    }
}
