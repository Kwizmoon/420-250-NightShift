using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
public class ObjectPhysicsConfigTests
{
   
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string PickUpTag = "canPickUp";
    private const string HoldLayer = "holdLayer";
    private const string PlayerTag = "Player";

    private Scene scene;
    private bool openedByTest;

    [OneTimeSetUp]
    public void OpenScene()
    {
        Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath),
            $"Scène introuvable : {ScenePath}. Corrige la constante ScenePath en haut du fichier.");

        scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            openedByTest = true;
        }
    }

    [OneTimeTearDown]
    public void CloseScene()
    {
        if (openedByTest && scene.isLoaded) EditorSceneManager.CloseScene(scene, true);
    }

    

    private List<T> Find<T>() where T : Component
    {
        var result = new List<T>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            result.AddRange(root.GetComponentsInChildren<T>(true));
        }
        return result;
    }

    private static bool HasSolidCollider(GameObject go)
    {
        return go.GetComponentsInChildren<Collider>(true).Any(c => c.enabled && !c.isTrigger);
    }

    
    private HashSet<GameObject> FallTargets()
    {
        var set = new HashSet<GameObject>();
        foreach (ObjectEventTrigger trigger in Find<ObjectEventTrigger>())
        {
            SerializedProperty targets = new SerializedObject(trigger).FindProperty("targets");
            for (int i = 0; i < targets.arraySize; i++)
            {
                SerializedProperty t = targets.GetArrayElementAtIndex(i);
                GameObject obj = t.FindPropertyRelative("obj").objectReferenceValue as GameObject;
                var action = (ObjectEventTrigger.EventAction)t.FindPropertyRelative("action").enumValueIndex;
                if (obj != null && action == ObjectEventTrigger.EventAction.Fall) set.Add(obj);
            }
        }
        return set;
    }

    // ---------- Objets cassables ----------

    [Test]
    public void Breakable_ObjectsHaveDynamicRigidbodyWithGravity()
    {
        List<Breakable> breakables = Find<Breakable>();
        Assert.That(breakables, Is.Not.Empty, "Aucun objet Breakable dans la scène.");
        HashSet<GameObject> fallTargets = FallTargets();

        foreach (Breakable b in breakables)
        {
            Rigidbody rb = b.GetComponent<Rigidbody>();
            Assert.IsNotNull(rb, $"{b.name} : Rigidbody manquant.");
            Assert.Greater(rb.mass, 0f, $"{b.name} : la masse doit être positive.");
            Assert.IsTrue(rb.useGravity, $"{b.name} : Use Gravity doit être activé.");

            // Un objet qui doit tomber lors d'un événement reste cinématique jusque-là.
            if (fallTargets.Contains(b.gameObject)) continue;
            Assert.IsFalse(rb.isKinematic, $"{b.name} : Is Kinematic doit être désactivé.");
        }
    }

    [Test]
    public void Breakable_ObjectsHaveSolidCollider()
    {
        List<Breakable> breakables = Find<Breakable>();
        Assert.That(breakables, Is.Not.Empty, "Aucun objet Breakable dans la scène.");

        foreach (Breakable b in breakables)
        {
            Assert.IsTrue(HasSolidCollider(b.gameObject),
                $"{b.name} : il faut un collider activé avec Is Trigger décoché.");
        }
    }

    // ---------- Tous les objets physiques ----------

    [Test]
    public void DynamicObjects_HaveNoNonConvexMeshCollider()
    {
        List<Rigidbody> dynamics = Find<Rigidbody>().Where(rb => !rb.isKinematic).ToList();
        Assert.That(dynamics, Is.Not.Empty, "Aucun Rigidbody dynamique dans la scène.");

        foreach (Rigidbody rb in dynamics)
        {
            foreach (MeshCollider mc in rb.GetComponentsInChildren<MeshCollider>(true))
            {
                Assert.IsFalse(mc.enabled && !mc.convex,
                    $"{rb.name} : un Rigidbody dynamique ne marche pas avec un Mesh Collider non convexe " +
                    $"(sur {mc.name}). Décoche-le ou coche Convex.");
            }
        }
    }

    // ---------- Objets ramassables (PickUpScript) ----------

    [Test]
    public void PickUp_TagAndLayerAreDefined()
    {
        Assert.That(InternalEditorUtility.tags, Does.Contain(PickUpTag),
            $"Le tag « {PickUpTag} » n'existe pas (Edit > Project Settings > Tags and Layers).");
        Assert.GreaterOrEqual(LayerMask.NameToLayer(HoldLayer), 0,
            $"Le layer « {HoldLayer} » n'existe pas (Edit > Project Settings > Tags and Layers).");
    }

    [Test]
    public void PickUpObjects_HaveRigidbodyAndSolidCollider()
    {
        Assert.That(InternalEditorUtility.tags, Does.Contain(PickUpTag),
            $"Le tag « {PickUpTag} » n'existe pas.");

        List<Transform> pickables = Find<Transform>().Where(t => t.CompareTag(PickUpTag)).ToList();
        Assert.That(pickables, Is.Not.Empty, $"Aucun objet avec le tag {PickUpTag} dans la scène.");

        foreach (Transform t in pickables)
        {
            Rigidbody rb = t.GetComponent<Rigidbody>();
            Assert.IsNotNull(rb, $"{t.name} : Rigidbody manquant (le tag doit être sur l'objet qui le porte).");
            Assert.IsFalse(rb.isKinematic, $"{t.name} : Is Kinematic doit être désactivé au repos.");
            Assert.IsTrue(HasSolidCollider(t.gameObject), $"{t.name} : collider solide manquant.");
        }
    }

    [Test]
    public void PickUpScript_HasHoldPosAssigned()
    {
        List<PickUpScript> scripts = Find<PickUpScript>();
        Assert.That(scripts, Is.Not.Empty, "Aucun PickUpScript dans la scène (il va sur la caméra du joueur).");

        foreach (PickUpScript script in scripts)
        {
            SerializedProperty holdPos = new SerializedObject(script).FindProperty("holdPos");
            Assert.IsNotNull(holdPos.objectReferenceValue, $"{script.name} : Hold Pos n'est pas assigné.");
        }
    }

    // ---------- Zones de déclenchement (ObjectEventTrigger) ----------

    [Test]
    public void EventTriggers_ZonesAndTargetsAreConfigured()
    {
        List<ObjectEventTrigger> triggers = Find<ObjectEventTrigger>();
        Assert.That(triggers, Is.Not.Empty, "Aucune zone ObjectEventTrigger dans la scène.");

        foreach (ObjectEventTrigger trigger in triggers)
        {
            BoxCollider box = trigger.GetComponent<BoxCollider>();
            Assert.IsNotNull(box, $"{trigger.name} : Box Collider manquant.");
            Assert.IsTrue(box.isTrigger, $"{trigger.name} : Is Trigger doit être activé sur la zone.");

            SerializedProperty targets = new SerializedObject(trigger).FindProperty("targets");
            Assert.Greater(targets.arraySize, 0, $"{trigger.name} : aucune cible dans Targets.");

            for (int i = 0; i < targets.arraySize; i++)
            {
                SerializedProperty t = targets.GetArrayElementAtIndex(i);
                GameObject obj = t.FindPropertyRelative("obj").objectReferenceValue as GameObject;
                Assert.IsNotNull(obj, $"{trigger.name} : la cible {i} est vide.");

                var action = (ObjectEventTrigger.EventAction)t.FindPropertyRelative("action").enumValueIndex;
                if (action == ObjectEventTrigger.EventAction.Fall)
                    Assert.IsNotNull(obj.GetComponent<Rigidbody>(), $"{obj.name} : Rigidbody requis pour tomber.");
                else
                    Assert.IsNotNull(obj.GetComponent<Breakable>(), $"{obj.name} : Breakable requis pour se briser.");
            }
        }
    }

    [Test]
    public void Player_HasPlayerTag()
    {
        bool found = Find<Transform>().Any(t => t.CompareTag(PlayerTag));
        Assert.IsTrue(found, "Aucun objet avec le tag Player : les zones ne détecteront pas le joueur.");
    }

    // ---------- Déplacement aléatoire (ObjectRandomSpawn1) ----------

    [Test]
    public void RandomSpawner_HasEnoughSpawnPoints()
    {
        List<ObjectRandomSpawn1> spawners = Find<ObjectRandomSpawn1>();
        Assert.That(spawners, Is.Not.Empty, "Aucun ObjectRandomSpawn1 dans la scène.");

        foreach (ObjectRandomSpawn1 spawner in spawners)
        {
            var so = new SerializedObject(spawner);
            SerializedProperty objects = so.FindProperty("objects");
            SerializedProperty points = so.FindProperty("spawnPoints");

            Assert.Greater(objects.arraySize, 0, $"{spawner.name} : la liste Objects est vide.");
            Assert.GreaterOrEqual(points.arraySize, objects.arraySize,
                $"{spawner.name} : il faut au moins autant de Spawn Points que d'objets.");
            Assert.Greater(so.FindProperty("interval").floatValue, 0f, $"{spawner.name} : Interval doit être positif.");

            for (int i = 0; i < objects.arraySize; i++)
                Assert.IsNotNull(objects.GetArrayElementAtIndex(i).objectReferenceValue, $"{spawner.name} : objet {i} vide.");
            for (int i = 0; i < points.arraySize; i++)
                Assert.IsNotNull(points.GetArrayElementAtIndex(i).objectReferenceValue, $"{spawner.name} : point {i} vide.");
        }
    }
}
*/ 