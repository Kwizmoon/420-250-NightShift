using UnityEngine;


public class AdaptiveMusic : MonoBehaviour
{

    public AudioSource musiqueTension;
    public AmbientSound ambiance;
    public Transform joueur;
    public Transform ennemi;

    public float distanceMin = 3f;
    public float distanceMax = 20f;
    private bool ennemiActif = false;

    // Update is called once per frame
    void Update()
    {
        if (!ennemiActif && ennemi.gameObject.activeInHierarchy)
        {
            ActiverMusiqueAdaptative();
        }

        if (ennemiActif)
        {
            float distance = Vector3.Distance(joueur.position, ennemi.position);
            MettreAJourMusique(distance);
        }
    }

    // Peut aussi etre appelee quand l'ennemi apparait (par exemple dans GrandMere.Apparaitre())
    public void ActiverMusiqueAdaptative()
    {
        ennemiActif = true;

        musiqueTension.loop = true;
        musiqueTension.volume = 0f;
        musiqueTension.Play();
    }

    // Retourne 1 si l'ennemi est tres proche, 0 s'il est loin
    public float CalculerIntensite(float distance)
    {
        float intensite = Mathf.InverseLerp(distanceMax, distanceMin, distance);
        return intensite;
    }

    public void MettreAJourMusique(float distance)
    {
        float intensite = CalculerIntensite(distance);

        musiqueTension.volume = intensite;
        ambiance.DefinirVolume(1f - intensite);
    }


}