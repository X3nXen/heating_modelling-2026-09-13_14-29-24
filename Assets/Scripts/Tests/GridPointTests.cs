using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[TestFixture]
public class GridpointTests
{
    private GridPoint gridPoint;
    private SimulationGrid simulationGrid;
    [SetUp]
    public void Setup()
    {
        GameObject empty = new GameObject("Teszt");
        empty.AddComponent<MeshRenderer>();
        simulationGrid = empty.AddComponent<SimulationGrid>();
        gridPoint = GridPoint.CreateGridpointGameobject(ResourceLoader.Get("Prefabs/GridPoint") as GameObject, Vector3.one, simulationGrid);
        gridPoint.Init(null);
    }

    [Test]
    public void GridPoint_Correct_Initial_Values()
    {
        Assert.That(gridPoint.GetDiffusivity() == 0.000019f);
        Assert.That(!gridPoint.GetCanMove());
        Assert.That(gridPoint.GetGradient() != null);
        Assert.That(gridPoint.GetPropertyBlock() != null);
    }

    [Test]
    public void GridPoint_Correct_Static_Creation()
    {
        Assert.That(gridPoint.gameObject.GetComponent<MeshRenderer>().sharedMaterial.name == "Invisible");
        Assert.That(gridPoint.GetVisibleMaterial() != null);
        Assert.That(gridPoint.GetBarelyVisibleMaterial() != null);
        Assert.That(gridPoint.GetHeatmapMaterial() != null);
        Assert.That(gridPoint.gameObject.tag == "GridPoint");
    }

    [Test]
    public void GridPoint_Correct_Default_Temperature_Assignment()
    {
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
    public void GridPoint_Recalculates_Temperature()
    {
        Vector3[] positions = new Vector3[6] { new Vector3(1, 0, 0), new Vector3(-1, 0, 0), new Vector3(0, -1, 0), new Vector3(0, 1, 0), new Vector3(0, 0, 1), new Vector3(0, 0, -1) };
        List<GridPoint> neighbors = new List<GridPoint>();

        gridPoint.gameObject.transform.position = new Vector3(0, 0, 0);
        float tempBeforeChange = 10;
        gridPoint.SetCurrentHeat(10);
        for(int i = 0; i < 6; i++)
        {
            neighbors.Add(GridPoint.CreateGridpointGameobject(ResourceLoader.Get("Prefabs/GridPoint") as GameObject, positions[i], simulationGrid));
            neighbors[i].SetCurrentHeat(10);
        }
        neighbors[2].SetCurrentHeat(60);
        neighbors[2].SetIsLocked(true);
        gridPoint.SetNeighbors(neighbors);

        gridPoint.CalculateNextHeat(1, 1);
        gridPoint.ApplyNextHeat();

        Assert.That(tempBeforeChange != gridPoint.GetCurrentHeat());
        Assert.That(tempBeforeChange < gridPoint.GetCurrentHeat());
    }

    [Test]
    public void GridPoint_Gains_More_Temperature_Closer()
    {
        Vector3[] positions = new Vector3[] { new Vector3(-1, 0, 0), new Vector3(0, 0, 0), new Vector3(1, 0, 0) };

        gridPoint.gameObject.transform.position = positions[1];
        gridPoint.SetCurrentHeat(10);

        GridPoint neighborLeft = GridPoint.CreateGridpointGameobject(ResourceLoader.Get("Prefabs/GridPoint") as GameObject, positions[0], simulationGrid);
        neighborLeft.SetCurrentHeat(10);
        neighborLeft.Init(null);

        GridPoint neighborRight = GridPoint.CreateGridpointGameobject(ResourceLoader.Get("Prefabs/GridPoint") as GameObject, positions[2], simulationGrid);
        neighborRight.SetCurrentHeat(60);
        neighborRight.SetIsLocked(true);

        neighborLeft.SetNeighbors(new List<GridPoint> { gridPoint });
        neighborRight.SetNeighbors(new List<GridPoint> { gridPoint });
        gridPoint.SetNeighbors(new List<GridPoint> { neighborLeft, neighborRight });

        gridPoint.CalculateNextHeat(1, 1);
        neighborLeft.CalculateNextHeat(1, 1);

        gridPoint.ApplyNextHeat();
        neighborLeft.ApplyNextHeat();

        Assert.That(gridPoint.GetCurrentHeat() != neighborLeft.GetCurrentHeat());
        Assert.That(gridPoint.GetCurrentHeat() > neighborLeft.GetCurrentHeat());
    }

    [Test]
    public void GridPoint_Loses_Heat()
    {
        gridPoint.gameObject.transform.position = new Vector3(0, 0, 0);
        gridPoint.SetCurrentHeat(20);
        float tempBeforeChange = 20;

        GridPoint leftNeighbor = GridPoint.CreateGridpointGameobject(ResourceLoader.Get("Prefabs/GridPoint") as GameObject, new Vector3(1, 0, 0), simulationGrid);
        leftNeighbor.SetCurrentHeat(5);
        leftNeighbor.Init(null);

        float tempDifference = 15;

        gridPoint.SetNeighbors(new List<GridPoint>() { leftNeighbor });
        leftNeighbor.SetNeighbors(new List<GridPoint>() { gridPoint });

        gridPoint.CalculateNextHeat(1, 1);
        leftNeighbor.CalculateNextHeat(1, 1);

        gridPoint.ApplyNextHeat();
        leftNeighbor.ApplyNextHeat();

        Assert.That(gridPoint.GetCurrentHeat() != tempBeforeChange);
        Assert.That(gridPoint.GetCurrentHeat() < tempBeforeChange);
        Assert.That(gridPoint.GetCurrentHeat() - leftNeighbor.GetCurrentHeat() < tempDifference);
    }

    [Test]
    public void GridPoint_Switch_Look()
    {
        gridPoint.SetIsInside(true);
        gridPoint.SetOutsideHeat(5);
        gridPoint.SetInsideHeat(10);
        gridPoint.SetCurrentHeat(7);
        gridPoint.SwitchLook(false);
        MeshRenderer meshRenderer = gridPoint.gameObject.GetComponent<MeshRenderer>();
        Assert.That(meshRenderer.sharedMaterial.name == "Gradient");
        Assert.That(gridPoint.GetPropertyBlock().GetColor(Shader.PropertyToID("_BaseColor")) != null);
    }
}


