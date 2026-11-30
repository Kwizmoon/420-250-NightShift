using System.Collections;
using UnityEngine;

public class EcranRouge : MonoBehaviour
{
    [Header("Référence (prise automatiquement si vide)")]
    [SerializeField] private CanvasGroup groupe;

    [Header("Intensité")]
    [SerializeField, Range(0f, 1f)] private float opaciteMax = 0.6f;

    [Header("Durées (secondes)")]
    [SerializeField] private float dureeMontee = 0.3f;
    [SerializeField] private float dureeMaintien = 2f;
    [SerializeField] private float dureeDescente = 1.5f;

    [Header("Battement de coeur")]
    [SerializeField] private bool pulser = true;
    [SerializeField] private float battementsParSeconde = 1.5f;
    [SerializeField, Range(0f, 1f)] private float amplitudeBattement = 0.3f;

    public bool EnCours { get; private set; }

    void Awake()
    {
        if (groupe == null) groupe = GetComponent<CanvasGroup>();
        if (groupe == null)
        {
            Debug.LogError("EcranRouge : il faut un CanvasGroup sur cet objet.", this);
            enabled = false;
            return;
        }
        groupe.alpha = 0f;
        groupe.blocksRaycasts = false; 
        groupe.interactable = false;
    }

    public void Declencher()
    {
        if (!enabled || groupe == null) return;
        StopAllCoroutines();
        StartCoroutine(Effet());
    }

    private IEnumerator Effet()
    {
        EnCours = true;
        float depart = groupe.alpha;

        for (float t = 0f; t < dureeMontee; t += Time.deltaTime)
        {
            groupe.alpha = Mathf.Lerp(depart, opaciteMax, t / dureeMontee);
            yield return null;
        }

        for (float t = 0f; t < dureeMaintien; t += Time.deltaTime)
        {
            float battement = pulser
                ? Mathf.Abs(Mathf.Sin(t * battementsParSeconde * Mathf.PI)) * amplitudeBattement
                : 0f;
            groupe.alpha = opaciteMax * (1f - amplitudeBattement + battement);
            yield return null;
        }

        float avantDescente = groupe.alpha;
        for (float t = 0f; t < dureeDescente; t += Time.deltaTime)
        {
            groupe.alpha = Mathf.Lerp(avantDescente, 0f, t / dureeDescente);
            yield return null;
        }

        groupe.alpha = 0f;
        EnCours = false;
    }
}