using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class BuildingTests
{
    private BuildingManager buildingManager;

    [SetUp]
    public void Setup()
    {
        GameObject managerObject = new GameObject("Manager");
        buildingManager = managerObject.AddComponent<BuildingManager>();
        buildingManager.Awake();
    }

    [Test]
    public void BuildingManager_Setting_House_Sets_Correct_Defaults()
    {
        Camera.main.transform.position = new Vector3(-1f, 1.5f, 15f);
        GameObject housePrefab = ResourceLoader.Get("Prefabs/Buildings/Box_house") as GameObject;
        buildingManager.SetBuildingObject(housePrefab, null);

        Assert.That(buildingManager.GetXScale() == 1);
        Assert.That(buildingManager.GetYScale() == 1);
        Assert.That(buildingManager.GetZScale() == 1);
        Assert.That(buildingManager.GetWalls() != null);
        Assert.That(buildingManager.GetWalls().Count == 4);
        Assert.That(buildingManager.GetFloorObject() != null);
        Assert.That(buildingManager.GetFloorObject().GetComponent<Floor>() != null);
        Assert.That(buildingManager.GetCollisionBox() != null);
        foreach(GameObject wallObject in buildingManager.GetWalls())
        {
            Assert.That(wallObject.GetComponent<MeshRenderer>().sharedMaterial != null);
            if(wallObject.name == "Wall_S")
            {
                Assert.That(wallObject.GetComponent<MeshRenderer>().sharedMaterial.name == "Invisible");
            }
        }
    }

    [Test]
    public void BuildingManager_Correct_X_Scaling_Effects()
    {
        GameObject housePrefab = ResourceLoader.Get("Prefabs/Buildings/Box_house") as GameObject;
        buildingManager.SetBuildingObject(housePrefab, null);
        List<GameObject> walls = buildingManager.GetWalls();
        float wallWScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_W").transform.localScale.x;
        float wallEScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_E").transform.localScale.x;
        float wallSScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_S").transform.localScale.x;
        float wallNScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_N").transform.localScale.x;
        float floorScaleBeforeChange = buildingManager.GetFloorObject().transform.localScale.x;
        float collisionScaleBeforeChange = buildingManager.GetCollisionBox().transform.localScale.x;
        float ceilingScaleBeforeChange = buildingManager.GetCeiling().transform.localScale.x;

        buildingManager.ScaleBuildingX(2);

        List<GameObject> wallsAfterChange = buildingManager.GetWalls();
        foreach(GameObject wallObject in wallsAfterChange)
        {
            switch (wallObject.name)
            {
                case "Wall_W":
                    Assert.That(wallObject.transform.localScale.x != wallWScaleBeforeChange);
                    break;
                case "Wall_E":
                    Assert.That(wallObject.transform.localScale.x != wallEScaleBeforeChange);
                    break;
                case "Wall_S":
                    Assert.That(wallObject.transform.localScale.x == wallSScaleBeforeChange);
                    break;
                case "Wall_N":
                    Assert.That(wallObject.transform.localScale.x == wallNScaleBeforeChange);
                    break;

            }
        }
        Assert.That(floorScaleBeforeChange != buildingManager.GetFloorObject().transform.localScale.x);
        Assert.That(ceilingScaleBeforeChange != buildingManager.GetCeiling().transform.localScale.x);
        Assert.That(collisionScaleBeforeChange != buildingManager.GetCollisionBox().transform.localScale.x);
        Assert.That(buildingManager.GetXScale() == 2);
    }

    [Test]
    public void BuildingManager_Correct_Z_Scaling_Effects()
    {
        GameObject housePrefab = ResourceLoader.Get("Prefabs/Buildings/Box_house") as GameObject;
        buildingManager.SetBuildingObject(housePrefab, null);
        List<GameObject> walls = buildingManager.GetWalls();
        float wallWScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_W").transform.localScale.z;
        float wallEScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_E").transform.localScale.z;
        float wallSScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_S").transform.localScale.z;
        float wallNScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_N").transform.localScale.z;
        float floorScaleBeforeChange = buildingManager.GetFloorObject().transform.localScale.z;
        float collisionScaleBeforeChange = buildingManager.GetCollisionBox().transform.localScale.z;
        float ceilingScaleBeforeChange = buildingManager.GetCeiling().transform.localScale.z;

        buildingManager.ScaleBuildingZ(2);

        List<GameObject> wallsAfterChange = buildingManager.GetWalls();
        foreach (GameObject wallObject in wallsAfterChange)
        {
            switch (wallObject.name)
            {
                case "Wall_W":
                    Assert.That(wallObject.transform.localScale.z == wallWScaleBeforeChange);
                    break;
                case "Wall_E":
                    Assert.That(wallObject.transform.localScale.z == wallEScaleBeforeChange);
                    break;
                case "Wall_S":
                    Assert.That(wallObject.transform.localScale.z != wallSScaleBeforeChange);
                    break;
                case "Wall_N":
                    Assert.That(wallObject.transform.localScale.z != wallNScaleBeforeChange);
                    break;

            }
        }
        Assert.That(floorScaleBeforeChange != buildingManager.GetFloorObject().transform.localScale.z);
        Assert.That(ceilingScaleBeforeChange != buildingManager.GetCeiling().transform.localScale.z);
        Assert.That(collisionScaleBeforeChange != buildingManager.GetCollisionBox().transform.localScale.z);
        Assert.That(buildingManager.GetZScale() == 2);
    }

    [Test]
    public void BuildingManager_Correct_Y_Scaling_Effects()
    {
        GameObject housePrefab = ResourceLoader.Get("Prefabs/Buildings/Box_house") as GameObject;
        buildingManager.SetBuildingObject(housePrefab, null);
        List<GameObject> walls = buildingManager.GetWalls();
        float wallWScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_W").transform.localScale.y;
        float wallEScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_E").transform.localScale.y;
        float wallSScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_S").transform.localScale.y;
        float wallNScaleBeforeChange = walls.Find((GameObject wallObject) => wallObject.name == "Wall_N").transform.localScale.y;
        float collisionHeightBeforeChange = buildingManager.GetCollisionBox().transform.localScale.y;
        Vector3 collisionPositionBeforeChange = buildingManager.GetCollisionBox().transform.position;
        Vector3 ceilingPositionBeforeChange = buildingManager.GetCeiling().transform.position;

        buildingManager.ScaleBuildingY(2);

        List<GameObject> wallsAfterChange = buildingManager.GetWalls();
        foreach (GameObject wallObject in wallsAfterChange)
        {
            switch (wallObject.name)
            {
                case "Wall_W":
                    Assert.That(wallObject.transform.localScale.y != wallWScaleBeforeChange);
                    break;
                case "Wall_E":
                    Assert.That(wallObject.transform.localScale.y != wallEScaleBeforeChange);
                    break;
                case "Wall_S":
                    Assert.That(wallObject.transform.localScale.y != wallSScaleBeforeChange);
                    break;
                case "Wall_N":
                    Assert.That(wallObject.transform.localScale.y != wallNScaleBeforeChange);
                    break;

            }
        }
        Assert.That(collisionHeightBeforeChange != buildingManager.GetCollisionBox().transform.localScale.y);
        Assert.That(collisionPositionBeforeChange != buildingManager.GetCollisionBox().transform.position);
        Assert.That(ceilingPositionBeforeChange != buildingManager.GetCeiling().transform.position);
        Assert.That(buildingManager.GetYScale() == 2);
    }
}
