using NUnit.Framework;
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class NaomiConfigTests
{
    [Test]
    public void TestObjectDescriptionConfigInPrincipaleScene()
    {
        // Arrange
        const string scenePath = "Assets/Scenes/PrincipaleScene.unity";

        // Act
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);

        // Assert
        Assert.IsNotNull(sceneAsset, $"Aucune scene n'a ete trouvee a l'emplacement {scenePath}");

        // Act
        var scene = EditorSceneManager.OpenScene(scenePath);

        // Assert
        Assert.IsTrue(scene.isLoaded, "La scene n'est pas chargee");

        // Arrange : on cherche l'objet (meme inactif) qui porte ObjectDescription
        GameObject[] rootObjects = scene.GetRootGameObjects();

        // Act
        ObjectDescription description = rootObjects
            .SelectMany(racine => racine.GetComponentsInChildren<ObjectDescription>(true))
            .FirstOrDefault();

        // Assert
        Assert.IsNotNull(description, "Aucun objet de la scene ne porte le script ObjectDescription.");

        // Aspect 1 : les textes a afficher sont remplis
        Assert.IsFalse(string.IsNullOrWhiteSpace(description.nomObjet), "nomObjet est vide.");
        Assert.IsFalse(string.IsNullOrWhiteSpace(description.description), "description est vide.");

        // Aspect 2 : la zone d'interaction est un trigger
        Collider zone = description.GetComponent<Collider>();
        Assert.IsNotNull(zone, $"L'objet {description.name} n'a pas de Collider.");
        Assert.IsTrue(zone.isTrigger, $"Le Collider de {description.name} doit etre un trigger.");

        // Aspect 3 : les references de l'Inspector sont liees
        Assert.IsNotNull(description.panneau, "La reference panneau n'est pas liee.");
        Assert.IsNotNull(description.typewriter, "La reference typewriter n'est pas liee.");
        Assert.IsNotNull(description.typewriter.zoneTexte, "TypewriterText n'a pas de zoneTexte.");
        Assert.IsNotNull(description.typewriter.sonFrappe, "TypewriterText n'a pas de sonFrappe.");
    }
}
