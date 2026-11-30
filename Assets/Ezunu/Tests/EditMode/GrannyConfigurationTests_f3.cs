using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;


public class GrannyConfigurationTests_f3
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
        VerifierAnimatorMonstre();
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

    private void VerifierAnimatorMonstre()
    {
        Animator animator = granny.AnimatorMonstre;
        if (animator == null) animator = granny.FormeMonstre.GetComponentInChildren<Animator>(true);
        Assert.IsNotNull(animator, "Le monstre doit avoir un Animator.");

        AnimatorController ac = animator.runtimeAnimatorController as AnimatorController;
        Assert.IsNotNull(ac, "L'Animator du monstre doit avoir un Animator Controller.");

        VerifierParametre(ac, "Scream_trig", AnimatorControllerParameterType.Trigger);
        VerifierParametre(ac, "Attack_trig", AnimatorControllerParameterType.Trigger);
        VerifierParametre(ac, "Run_bool", AnimatorControllerParameterType.Bool);
        VerifierParametre(ac, "Walk_bool", AnimatorControllerParameterType.Bool);
    }

    private static void VerifierParametre(AnimatorController ac, string nom, AnimatorControllerParameterType type)
    {
        AnimatorControllerParameter parametre = ac.parameters.FirstOrDefault(p => p.name == nom);
        Assert.IsNotNull(parametre, $"Paramètre « {nom} » manquant dans {ac.name}.");
        Assert.AreEqual(type, parametre.type, $"Le paramètre « {nom} » doit être de type {type}.");
    }
}
