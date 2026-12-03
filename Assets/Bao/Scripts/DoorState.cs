using UnityEngine;

public class DoorState
{
    public const float CloseSoundDelay = 0.9f;

    public bool IsOpen {  get; private set; }
    public bool IsLocked { get; private set; }

    // Retourne true si l'état a changé

    public bool Toggle()
    {
        if (IsLocked) // Si la porte est fermée
        {
            return false; // Refuse de changer d'état
        }

        IsOpen = !IsOpen;
        return true;
    }

    // Verrouiller qu'une porte fermée
    public bool Lock()
    {
        if (IsOpen) // Si la porte est ouverte
        {
            return false; // Ne peut pas lock
        }

        IsLocked = true;
        return true;
    }



    public void Unlock() => IsLocked = false;
}
