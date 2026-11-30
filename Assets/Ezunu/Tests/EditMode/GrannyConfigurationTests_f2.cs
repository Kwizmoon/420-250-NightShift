using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Test de configuration : vérifie les aspects du prefab GrannyTransformation.
//  1) Les deux formes (humaine / monstre) sont assignées et font partie du prefab.
//  2) La physique permet à OnTriggerEnter de détecter le joueur (Rigidbody cinématique, colliders en trigger).
// Le test passe par les propriétés publiques du script, pas par les noms des champs privés :
// renommer un champ privé (refactorisation) ne le fait plus échouer.
public class GrannyConfigurationTests
{
    private const string CheminPrefab = "Assets/Ezunu/Prefabs/GrannyTransformation.prefab";

    private GameObject prefab;
    private GrannyEnemyController granny;

    [SetUp]
    public void SetUp()
    {
        prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheminPrefab);
        Assert.IsNotNull(prefab, "Prefab introuvable : " + CheminPrefab);

        granny = prefab.GetComponent<GrannyEnemyController>();
        Assert.IsNotNull(granny, "Le prefab doit avoir un GrannyEnemyController sur sa racine.");
    }

    [Test]
    public void PrefabGranny_EstConfigurePourSeTransformerEtAttaquer()
    {
        VerifierFormes();
        VerifierPhysique();
    }

    private void VerifierFormes()
    {
        GameObject humain = granny.FormeHumaine;
        GameObject monstre = granny.FormeMonstre;
        Assert.IsNotNull(humain, "La forme humaine n'est pas assignée.");
        Assert.IsNotNull(monstre, "La forme monstre n'est pas assignée.");
        Assert.AreNotSame(humain, monstre, "Les deux formes doivent être des objets différents.");
        Assert.IsTrue(humain.transform.IsChildOf(prefab.transform), "La forme humaine doit être un enfant du prefab.");
        Assert.IsTrue(monstre.transform.IsChildOf(prefab.transform), "La forme monstre doit être un enfant du prefab.");
    }

    private void VerifierPhysique()
    {
        Rigidbody corps = prefab.GetComponent<Rigidbody>();
        Assert.IsNotNull(corps, "Il faut un Rigidbody sur la racine pour recevoir OnTriggerEnter.");
        Assert.IsTrue(corps.isKinematic, "Le Rigidbody doit être cinématique (la granny est déplacée par le script).");
        Assert.IsFalse(corps.useGravity, "Le Rigidbody ne doit pas utiliser la gravité.");

        Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
        Assert.IsNotEmpty(colliders, "Le prefab doit contenir au moins un Collider.");
        foreach (Collider c in colliders)
            Assert.IsTrue(c.isTrigger, $"Le collider de « {c.name} » doit être en Is Trigger, sinon il repousse le joueur.");
    }
}
