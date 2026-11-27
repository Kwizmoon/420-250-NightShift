using JetBrains.Annotations;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Progression")]
    [SerializeField] private int nombreTaches = 5;
    [SerializeField] private GrannyEnemyController granny;
    [SerializeField] private GrannyDialogue dialogue;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private float delaiGameOver = 1.5f;
   // [SerializeField] private MonoBehaviour[] controleDesactiver;

    private int tachesCompletes = 0;
    //private bool partieTermine = false;
    public int TachesCompletes => tachesCompletes;
    public int NombreTaches => nombreTaches;
    //public bool PartieTermine => partieTermine; 

    void Awake()
    {
        GameRules.IsGameOver = false;
    }

    void Start()
    {
        if (granny == null || gameOverUI == null)
        {
            Debug.LogError("GameManager : granny ou gameOverUI non assigné", this);
            enabled = false;
            return;
        }
        gameOverUI.SetActive(false); 
    }

    
    void Update()
    {
        
    }

    public void terminerTache()
    {
        if (GameRules.IsGameOver) return;
        tachesCompletes = Mathf.Min(tachesCompletes + 1, nombreTaches);
        if (dialogue != null) dialogue.AfficherReplique(tachesCompletes - 1); 

        if(tachesFinis())
        {
            granny.Activer(); 
        }
    }

    public bool tachesFinis()
    {
        return tachesCompletes >= nombreTaches;
    }

    public void GameOver()
    {
        if (GameRules.IsGameOver) return;
        GameRules.IsGameOver = true;

        Invoke(nameof(AfficherGameOver), delaiGameOver);
    }

    private void AfficherGameOver()
    {
        gameOverUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        GameRules.IsGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
