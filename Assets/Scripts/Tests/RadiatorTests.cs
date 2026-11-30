using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class RadiatorTests
{
    private Radiator radiator;

    [SetUp]
    public void Setup()
    {
        GameObject radiatorObject = new GameObject("Radiator");
        radiator = radiatorObject.AddComponent<Radiator>();
        radiatorObject.transform.position = new Vector3(0, 0, 0);
        radiatorObject.transform.localScale = new Vector3(2, 4, 10);
        radiatorObject.AddComponent<BoxCollider>();
        radiator.Init(null);
    }

    [Test]
    public void Radiator_Correct_Values_On_Initialization()
    {
        Assert.That(radiator.GetDisplayName() == "Radiátor");
        Assert.That(radiator.GetDisplayImage().name == "radiator");
        Assert.That(radiator.GetLayerMask() == LayerMask.GetMask("House_layer"));
        Assert.That(!radiator.GetDirectional());
        Assert.That(radiator.informationFlags.Contains(InformationFlag.TEMPERATURE));
        Assert.That(radiator.informationFlags.Contains(InformationFlag.OBJECT_TEMPERATURE));
        Assert.That(radiator.GetRadiationHeat() == 40);
    }

    [Test]
    public void Radiator_With_GridPoint_Inside_Sets_Gridpoint_Heat_And_Locks_It()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        radiator.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetCurrentHeat() == radiator.GetRadiationHeat());
        Assert.That(gridPoint.GetIsLocked());
    }
}
