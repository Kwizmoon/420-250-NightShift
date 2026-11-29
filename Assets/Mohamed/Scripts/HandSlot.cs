
public enum EquipResult { Equipped, Unequipped, Invalid }

public class HandSlot<T> where T : class {
    public T Current { get; private set; }
    public bool IsEmpty => Current == null;

    // Règle : main pleine => on déséquipe. Main vide => on équipe l'item.
    public EquipResult Toggle(T item)
    {
        if (!IsEmpty)
        {
            Current = null;
            return EquipResult.Unequipped;
        }

        if (item == null) return EquipResult.Invalid;

        Current = item;
        return EquipResult.Equipped;
    }
}
