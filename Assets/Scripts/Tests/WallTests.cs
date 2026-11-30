using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class WallTests
{
    private Wall wall;

    [SetUp]
    public void Setup()
    {
        GameObject wallObject = new GameObject("Wall");
        wall = wallObject.AddComponent<Wall>();
        wallObject.transform.position = new Vector3(0, 0, 0);
        wallObject.transform.localScale = new Vector3(2, 4, 10);
        wallObject.AddComponent<BoxCollider>();
        wall.Init(null);
    }

    [Test]
    public void Wall_Correct_Values_After_Init()
    {
        Assert.That(wall.GetWallMaterial() == WallMaterial.BRICK_COMMON);
        Assert.That(!wall.GetIsInsulated());
        Assert.That(wall.GetDiffusivity() == EnumHelper.GetWallMaterialDiffusivity(WallMaterial.BRICK_COMMON, false));
        Assert.That(wall.GetDisplayName() == "Fal");
        Assert.That(wall.GetDisplayImage().name == "wall");
        Assert.That(wall.GetLayerMask() == LayerMask.GetMask("House_layer"));
        Assert.That(!wall.GetDirectional());
        Assert.That(wall.informationFlags.Contains(InformationFlag.DIFFUSIVITY));
        Assert.That(wall.informationFlags.Contains(InformationFlag.WALL_MATERIAL));
        Assert.That(wall.informationFlags.Contains(InformationFlag.WALL_INSULATED));
        Assert.That(!wall.GetCanDelete());
    }

    [Test]
    public void Wall_Change_Material_Changes_Diffusivity()
    {
        float originalDiffusivity = wall.GetDiffusivity();
        wall.SetMaterial(WallMaterial.BRICK_ADOBE);
        Assert.That(wall.GetDiffusivity() != originalDiffusivity);
    }

    [Test]
    public void Wall_Change_Insulation_Changes_Diffusivity()
    {
        float originalDiffusivity = wall.GetDiffusivity();
        wall.SetInsulated(true);
        Assert.That(wall.GetDiffusivity() != originalDiffusivity);
    }

    [Test]
    public void Wall_With_GridPoint_Inside_Sets_Gridpoint_Diffusivity()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        wall.OnTriggerEnter(collider);
        

        Assert.That(gridPoint.GetDiffusivity() == wall.GetDiffusivity());
    }
}
