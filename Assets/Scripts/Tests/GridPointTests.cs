using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[TestFixture]
public class GridpointTests
{
    private GridPoint gridPoint;

    [SetUp]
    public void Setup()
    {
        GameObject empty = new GameObject("Teszt");
        empty.AddComponent<MeshRenderer>();
        gridPoint = empty.AddComponent<GridPoint>();
        gridPoint.Init(null);
    }

    [Test]
    public void GridPoint_Correct_Initial_Values()
    {
        Assert.That(gridPoint.GetDiffusivity() == 0.000019f);
    }

    [Test]
    public void GridPoint_Correct_Default_Temperature_Assignment()
    {
        gridPoint.SetOutsideHeat(10);
        gridPoint.SetCurrentHeat(10);
        gridPoint.SetInsideHeat(20);
        GameObject go = new GameObject("TestColliderObject");
        Collider other = go.AddComponent<BoxCollider>();
        go.AddComponent<MeshRenderer>();
        other.tag = "Building";
        gridPoint.OnTriggerEnter(other);
        Assert.That(gridPoint.GetCurrentHeat() == 20);
        Assert.That(gridPoint.IsInside());
    }

    [Test]
    public void GridPoint_Correct_Static_Creation()
    {
        GameObject empty = new GameObject("Teszt");
        empty.AddComponent<MeshRenderer>();
        SimulationGrid simulationGrid = empty.AddComponent<SimulationGrid>();
        gridPoint = GridPoint.CreateGridpointGameobject(ResourceLoader.Get("Prefabs/GridPoint") as GameObject, Vector3.one, simulationGrid);
        Assert.That(gridPoint.gameObject.GetComponent<MeshRenderer>().sharedMaterial.name == "Invisible");
    }
}


