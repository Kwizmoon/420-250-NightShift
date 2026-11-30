using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BreakablePlayModeTests
{
    private const string BottleName = "TestBottle";

    private readonly List<GameObject> created = new List<GameObject>();

    [SetUp]
    public void CreateFloor()
    {
        // Sol dont la surface est à y = 0.
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "TestFloor";
        floor.transform.localScale = new Vector3(20f, 1f, 20f);
        floor.transform.position = new Vector3(0f, -0.5f, 0f);
        created.Add(floor);
    }

    [TearDown]
    public void CleanUp()
    {
        foreach (GameObject go in created)
        {
            if (go != null) UnityEngine.Object.Destroy(go);
        }
        created.Clear();

        foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.name == BottleName + "_shard") UnityEngine.Object.Destroy(go);
        }
    }

    private GameObject CreateBottle(float dropHeight)
    {
        GameObject bottle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bottle.name = BottleName;
        bottle.transform.localScale = Vector3.one * 0.2f;
        bottle.transform.position = new Vector3(0f, dropHeight + 0.1f, 0f);

        Rigidbody rb = bottle.AddComponent<Rigidbody>();
        rb.mass = 0.5f;
        bottle.AddComponent<Breakable>(); 

        created.Add(bottle);
        return bottle;
    }

    private static int CountShards()
    {
        int count = 0;
        foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.name == BottleName + "_shard") count++;
        }
        return count;
    }

   
    private static IEnumerator WaitUntil(Func<bool> condition, float timeoutSeconds)
    {
        float end = Time.time + timeoutSeconds;
        while (!condition() && Time.time < end)
        {
            yield return new WaitForFixedUpdate();
        }
    }

    [Test]
    public IEnumerator Bottle_DroppedFromHigh_BreaksIntoShards()
    {
        
        GameObject bottle = CreateBottle(2f);

        yield return WaitUntil(() => bottle == null, 3f);

        Assert.IsTrue(bottle == null, "La bouteille aurait dû se briser après une chute de 2 m.");
        Assert.Greater(CountShards(), 0, "Des éclats auraient dû apparaître à la casse.");
    }

    [Test]
    public IEnumerator Bottle_DroppedFromLow_LandsWithoutBreaking()
    {
        
        GameObject bottle = CreateBottle(0.3f);

       
        yield return WaitUntil(() => bottle == null || bottle.transform.position.y < 0.15f, 3f);
        yield return new WaitForSeconds(0.5f); 

        Assert.IsTrue(bottle != null, "La bouteille ne doit pas se briser après une petite chute.");
        Assert.Less(bottle.transform.position.y, 0.2f, "La bouteille aurait dû atteindre le sol.");
        Assert.AreEqual(0, CountShards(), "Aucun éclat ne doit apparaître sans casse.");
    }
}
