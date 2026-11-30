using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class GrannyConfigurationTests_f1
{
    private const string CheminPrefab = "Assets/Ezunu/Prefabs/GrannyTransformation.prefab";

    [Test]
    public void PrefabGranny_EstConfigurePourSeTransformerEtAttaquer()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheminPrefab);
        Assert.IsNotNull(prefab, "Prefab introuvable : " + CheminPrefab);
        GrannyEnemyController script = prefab.GetComponent<GrannyEnemyController>();
        Assert.IsNotNull(script, "Le prefab doit avoir un GrannyEnemyController.");
        SerializedObject champs = new SerializedObject(script);

        GameObject humain = champs.FindProperty("modeHumain").objectReferenceValue as GameObject;
        GameObject monstre = champs.FindProperty("modeMonstre").objectReferenceValue as GameObject;
        Assert.IsNotNull(humain, "modeHumain n'est pas assigné.");
        Assert.IsNotNull(monstre, "modeMonstre n'est pas assigné.");
        Assert.AreNotSame(humain, monstre, "Les deux formes doivent être des objets différents.");
        Assert.IsTrue(humain.transform.IsChildOf(prefab.transform), "modeHumain doit être un enfant du prefab.");
        Assert.IsTrue(monstre.transform.IsChildOf(prefab.transform), "modeMonstre doit être un enfant du prefab.");

        Rigidbody corps = prefab.GetComponent<Rigidbody>();
        Assert.IsNotNull(corps, "Il faut un Rigidbody sur la racine pour recevoir OnTriggerEnter.");
        Assert.IsTrue(corps.isKinematic, "Le Rigidbody doit être cinématique.");
        Assert.IsFalse(corps.useGravity, "Le Rigidbody ne doit pas utiliser la gravité.");

        Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
        Assert.IsNotEmpty(colliders, "Le prefab doit contenir au moins un Collider.");
        foreach (Collider c in colliders)
            Assert.IsTrue(c.isTrigger, $"Le collider de « {c.name} » doit être en Is Trigger.");
    }
}
