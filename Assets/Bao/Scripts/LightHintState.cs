using UnityEngine;

public class LightHintState
{
    public bool HasTurnedOnFlash { get; private set; }

    // L'indice s'affiche seulement si le flashlight est équipé et jamais utilisé.
    public bool ShouldShow(bool flashlightEquipped) => flashlightEquipped && !HasTurnedOnFlash;

    public void RegisterFlashLightOn() => HasTurnedOnFlash = true;
}
