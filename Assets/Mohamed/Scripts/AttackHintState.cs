
public class AttackHintState {
    public bool HasAttackedWithHammer { get; private set; }

    // L'indice s'affiche seulement si le marteau est équipé et jamais utilisé.
    public bool ShouldShow(bool hammerEquipped) => hammerEquipped && !HasAttackedWithHammer;

    public void RegisterHammerAttack() => HasAttackedWithHammer = true;
}
