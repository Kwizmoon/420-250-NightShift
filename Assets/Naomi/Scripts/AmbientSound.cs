using UnityEngine;


public class AmbientSound : MonoBehaviour
{

    private AudioSource source;
    private float volume = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;

        // Le volume du menu Options revient a 1 a chaque lancement, on remet celui sauvegarde
        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 0.5f);

        Demarrer();
    }

    public void Demarrer()
    {
        source.volume = volume;
        source.Play();
    }

    public void Arreter()
    {
        source.Stop();
    }

    public void DefinirVolume(float valeur)
    {
        volume = valeur;
        source.volume = volume;
    }


}