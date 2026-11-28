using UnityEngine;

public class HammerSwing : MonoBehaviour
{
    [SerializeField] private ParticleSystem swingParticles;

    private void Awake()
    {
        if (swingParticles == null)
            swingParticles = GetComponentInChildren<ParticleSystem>();
    }

    public void PlayWhoosh()
    {
        if (swingParticles == null) return;

        swingParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        swingParticles.Play();
    }
}
