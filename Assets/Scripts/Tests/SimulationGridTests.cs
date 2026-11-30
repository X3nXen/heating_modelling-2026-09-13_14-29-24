using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class SimulationGridTests
{
    private SimulationGrid grid;

    [SetUp]
    public void Setup()
    {
        GameObject empty = new GameObject("Empty");
        grid = empty.AddComponent<SimulationGrid>();
        grid.SetPointRepresentation(ResourceLoader.Get("Prefabs/GridPoint") as GameObject);
        grid.StartSim(null, 10, 0);
    }
    [Test]
    public void SimulationGrid_Correct_Values_On_Toggle()
    {
        Assert.That(grid.GetHorizontalPointCount() == 31);
        Assert.That(grid.GetVerticalPointCount() == 31);
        Assert.That(grid.GetDepthPointCount() == 10);

        Assert.That(grid.GetGameObjects().Count == 9610);
        Assert.That(grid.GetGridPoints().Length == 9610);
        Assert.That(grid.GetGridPoints()[0, 0, 0] != null);

        for(int i = 0; i < 2; i++)
        {
            for(int j = 0; j < 2; j++)
            {
                for(int k = 0; k < 2; k++)
                {
                    Assert.That(grid.GetGridPoints()[i, j, k].GetNeighbors() != null);
                    Assert.That(grid.GetGridPoints()[i, j, k].GetNeighbors().Count > 0);
                }
            }
        }
    }

    [Test]
    public void SimulationGrid_Makes_Gridpoints_Recalculate()
    {
        float insideTempBeforeChange = grid.GetAverageInsideTemperature();
        bool hasChanged = false;
        grid.GetGridPoints()[10, 10, 5].SetCurrentHeat(60);
        float[,,] originalTemps = new float[31, 31, 10];
        for(int i = 0; i < 31; i++)
        {
            for(int j = 0;j < 31; j++)
            {
                for (int k = 0;k < 10; k++)
                {
                    originalTemps[i, j, k] = grid.GetGridPoints()[i, j, k].GetCurrentHeat();
                }
            }
        }
        grid.RecalculatePoints(1);


        Assert.That(insideTempBeforeChange != grid.GetAverageInsideTemperature());
        for (int i = 0; i < originalTemps.GetLength(0); i++)
        {
            for (int j = 0; j < originalTemps.GetLength(1); j++)
            {
                for (int k = 0; k < originalTemps.GetLength(2); k++)
                {
                    if (grid.GetGridPoints()[i, j, k].GetCurrentHeat() != originalTemps[i, j, k])
                    {
                        hasChanged = true;
                    }
                }
            }
        }
        Assert.That(hasChanged);
    }

    [Test]
    public void SimulationGrid_Switch_View_Switches_Point_View()
    {
        string[,,] originalMaterials = new string[31, 31, 10];
        for(int i = 0;i < 31; i++)
        {
            for(int j = 0;j < 31; j++)
            {
                for(int k = 0; k < 10; k++)
                {
                    originalMaterials[i, j, k] = grid.GetGridPoints()[i, j, k].gameObject.GetComponent<MeshRenderer>().sharedMaterial.name;
                }
            }
        }

        grid.SetView(false);

        for(int i = 0; i < 31; i++)
        {
            for(int j =0; j < 31; j++)
            {
                for (int k = 0;k < 10; k++)
                {
                    if(grid.GetGridPoints()[i, j, k].IsInside())
                    {
                        Assert.That(grid.GetGridPoints()[i, j, k].gameObject.GetComponent<MeshRenderer>().sharedMaterial.name != originalMaterials[i, j, k]);
                        Assert.That(grid.GetGridPoints()[i, j, k].gameObject.GetComponent<MeshRenderer>().sharedMaterial.name == "Gradient");
                    } else
                    {
                        Assert.That(grid.GetGridPoints()[i, j, k].gameObject.GetComponent<MeshRenderer>().sharedMaterial.name == originalMaterials[i, j, k]);
                        Assert.That(grid.GetGridPoints()[i, j, k].gameObject.GetComponent<MeshRenderer>().sharedMaterial.name == "Invisible");
                    }
                }
            }
        }
    }
}
