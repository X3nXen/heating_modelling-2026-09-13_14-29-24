using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class FireplaceTests
{
    private Fireplace fireplace;

    [SetUp]
    public void Setup()
    {
        GameObject fireplaceObject = new GameObject("Fireplace");
        fireplace = fireplaceObject.AddComponent<Fireplace>();
        fireplaceObject.transform.position = new Vector3(0, 0, 0);
        fireplaceObject.transform.localScale = new Vector3(2, 4, 10);
        fireplaceObject.AddComponent<BoxCollider>();
        fireplace.Init(null);
    }

    [Test]
    public void Fireplace_Correct_Values_On_Initialization()
    {
        Assert.That(fireplace.GetDisplayName() == "Kályha");
        Assert.That(fireplace.GetDisplayImage().name == "fireplace");
        Assert.That(fireplace.GetLayerMask() == LayerMask.GetMask("House_layer"));
        Assert.That(!fireplace.GetDirectional());
        Assert.That(fireplace.informationFlags.Contains(InformationFlag.TEMPERATURE));
        Assert.That(fireplace.informationFlags.Contains(InformationFlag.OBJECT_TEMPERATURE));
        Assert.That(fireplace.GetRadiationHeat() == 60);
    }

    [Test]
    public void Fireplace_With_GridPoint_Inside_Sets_Gridpoint_Heat_And_Locks_It()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        fireplace.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetCurrentHeat() == fireplace.GetRadiationHeat());
        Assert.That(gridPoint.GetIsLocked());
    }
}
