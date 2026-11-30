using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using static UnityEngine.Audio.ProcessorInstance;

[TestFixture]
public class DoorTests
{
    private Door door;

    [SetUp]
    public void Setup()
    {
        GameObject doorObject = new GameObject("Door");
        door = doorObject.AddComponent<Door>();
        doorObject.transform.position = new Vector3(0, 0, 0);
        doorObject.transform.localScale = new Vector3(2, 4, 10);
        doorObject.AddComponent<BoxCollider>();
        door.Init(null);
    }

    [Test]
    public void Door_Correct_Values_On_Initialization()
    {
        Assert.That(door.GetDoorMaterial() == DoorMaterial.WOOD);
        Assert.That(door.GetDiffusivity() == EnumHelper.GetDoorMaterialDiffusivity(DoorMaterial.WOOD));
        Assert.That(door.GetDisplayName() == "Ajtó");
        Assert.That(door.GetDisplayImage().name == "door");
        Assert.That(door.GetLayerMask() == LayerMask.GetMask("Wall_layer"));
        Assert.That(door.GetDirectional());
        Assert.That(door.informationFlags.Contains(InformationFlag.DIFFUSIVITY));
        Assert.That(door.informationFlags.Contains(InformationFlag.DOOR_MATERIAL));
    }

    [Test]
    public void Door_Material_Change_Changes_Diffusivity()
    {
        float originalDiffusivity = door.GetDiffusivity();

        door.SetMaterial(DoorMaterial.PLASTIC);

        Assert.That(door.GetDiffusivity() != originalDiffusivity);
    }

    [Test]
    public void Door_With_GridPoint_Inside_Sets_Gridpoint_Diffusivity()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        door.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetDiffusivity() == door.GetDiffusivity());
    }
}
