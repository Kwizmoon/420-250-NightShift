using System.Collections;
using TMPro;
using UnityEngine;


public class TypewriterText : MonoBehaviour
{

    public TMP_Text zoneTexte;
    public AudioSource sonFrappe;
    public float delaiParLettre = 0.04f;

    private string texte;
    private bool termine = true;

    public void AfficherTexte(string message)
    {
        StopAllCoroutines();
        texte = message;
        StartCoroutine(Ecrire());
    }

    public bool EstTermine()
    {
        return termine;
    }

    IEnumerator Ecrire()
    {
        termine = false;
        zoneTexte.text = "";

        foreach (char lettre in texte)
        {
            zoneTexte.text += lettre;

            if (lettre != ' ' && lettre != '\n')
            {
                sonFrappe.PlayOneShot(sonFrappe.clip);
            }

            yield return new WaitForSeconds(delaiParLettre);
        }

        termine = true;
    }


}