using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class GrannyConfigurationTests
{
    private const string CheminPrefab = "Assets/Ezunu/Prefabs/GrannyTransformation.prefab";

    [Test]
    public void PrefabGranny_EstConfigure()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CheminPrefab);
        GrannyEnemyController script = prefab.GetComponent<GrannyEnemyController>();
        SerializedObject champs = new SerializedObject(script);

        Assert.IsNotNull(champs.FindProperty("modeHumain").objectReferenceValue);
        Assert.IsNotNull(champs.FindProperty("modeMonstre").objectReferenceValue);

        Assert.IsNotNull(prefab.GetComponent<Rigidbody>());

        Assert.IsNotNull(prefab.GetComponentInChildren<Collider>(true));
    }
}
