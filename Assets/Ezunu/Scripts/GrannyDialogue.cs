using TMPro;
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    [TextArea(2, 4)] public string texte;
    public Color couleur = Color.white; 

}
public class GrannyDialogue : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private TMP_Text textDialogue;

    [Header("Son de frappe(avec Naomi)")]
    [SerializeField] private AudioSource sourceSon;

    [Header("Contenu")]
    [SerializeField] private DialogueLine[] repliques;

    [SerializeField] private AudioClip sonFrappe;

    [Header("Rythme")]
    [SerializeField] private float lettresParSeconde = 25f;
    [SerializeField] private float dureeAffichage = 3.5f;

    private DialogueLine repliqueCourante;
    private float lettresAffichees = 0f;
    private int dernierNombreVisible = 0;
    private float minuteurFin = 0f;
    private bool enCours = false;
    public bool EnCours => enCours;

    void Start()
    {
        if(textDialogue == null)
        {
            Debug.LogError("GrannyDialogue : textDialogue non assigné.", this);
            enabled = false;
            return; 
        }
        if (sourceSon == null || sonFrappe == null)
            Debug.LogWarning("GrannyDialogue : sourceSon ou sonFrappe non assigné (pas de bruit de frappe).", this);

        textDialogue.text = "";
    }

    void Update()
    {
        if (!enCours) return;

        int total = repliqueCourante.texte.Length;

        if(dernierNombreVisible < total)
        {
            lettresAffichees += lettresParSeconde * Time.deltaTime;
            int lettresVisibles = Mathf.Min(Mathf.FloorToInt(lettresAffichees), total);
            if(lettresVisibles > dernierNombreVisible)
            {
                JouerFrappe();
                dernierNombreVisible = lettresVisibles;
                textDialogue.maxVisibleCharacters = lettresVisibles;
                     }
                }
        else
        {
            minuteurFin -= Time.deltaTime;
            if (minuteurFin <= 0f) Effacer();
        }
    }
    public void AfficherReplique(int index)
    {
        if (repliques == null || index < 0 || index >= repliques.Length) return;

        repliqueCourante = repliques[index];
        textDialogue.text = repliqueCourante.texte;
        textDialogue.color = repliqueCourante.couleur;
        textDialogue.ForceMeshUpdate();
        textDialogue.maxVisibleCharacters = 0;

        lettresAffichees = 0f;
        dernierNombreVisible = 0;
        minuteurFin = dureeAffichage;
        enCours = true;
    }

    public void Effacer()
    {
        enCours = false;
        textDialogue.text = "";
    }

    private void JouerFrappe()
    {
        if (sourceSon != null && sonFrappe != null)
            sourceSon.PlayOneShot(sonFrappe);
    }

    public void AfficherRepliqueAleatoire()
    {
        if (repliques == null || repliques.Length == 0) return;

        int indexAleatoire = Random.Range(0, repliques.Length);
        AfficherReplique(indexAleatoire);
    }
}
