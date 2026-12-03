using System;
using System.Collections.Generic;

// Gère les objets du joueur en mémoire
public class Inventory
{
    private readonly Dictionary<string, int> items = new Dictionary<string, int>(); // Dictionary -> Id apparaît qu'une seule fois
    private readonly int capacity; // nb max de type d'objets différents

    public event Action<string> ItemAdded; // événement déclenché dès qu'un objet est ajouté avec succès

    public Inventory(int capacity = 6)
    {
        this.capacity = capacity;
    }
    public bool Add(string id, int quantity = 1)
    {
        // Pour vérifier si id est pas null et quantité > 0
        if (string.IsNullOrEmpty(id) || quantity <= 0) return false; 

        // Si objet existe déjà
        if (items.TryGetValue(id, out int current))
        {
            items[id] = current + quantity;
        }
        else
        {
            if (items.Count >= capacity) return false; // inventaire plein
            items[id] = quantity;
        }

        ItemAdded?.Invoke(id);
        return true;
    }

    // Retourne true si objet est présent dans le dictionnaire
    public bool Has(string id) => items.ContainsKey(id); 

    // Retourne quantité possédée de l'objet sinon 0 si pas dans inventaire
    public int Count(string id) => items.TryGetValue(id, out int n) ? n : 0;

    public bool Remove(string id, int quantity = 1)
    {
        // Si objet existe, si quantité > 0 et que quantité dispo est suffisante
        if(!Has(id) || quantity <= 0 || items[id] < quantity)
        {
            return false;
        }

        // Soustrait quantité de 1
        items[id] -= quantity;
        if (items[id] == 0) // si quantité = 0
        {
            items.Remove(id); // Supprime la clé du dictionnaire
            
        }
        return true;
    }
}
