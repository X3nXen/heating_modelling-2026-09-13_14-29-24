using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class ACUnitTests
{
    private ACUnit acunit;

    [SetUp]
    public void Setup()
    {
        GameObject acunitObject = new GameObject("ACUnit");
        acunit = acunitObject.AddComponent<ACUnit>();
        acunitObject.transform.position = new Vector3(0, 0, 0);
        acunitObject.transform.localScale = new Vector3(2, 4, 10);
        acunitObject.AddComponent<BoxCollider>();
        acunit.Init(null);
    }

    [Test]
    public void ACUnit_Correct_Values_On_Initialization()
    {
        Assert.That(acunit.GetDisplayName() == "Klíma");
        Assert.That(acunit.GetDisplayImage().name == "acunit");
        Assert.That(acunit.GetLayerMask() == LayerMask.GetMask("Wall_layer"));
        Assert.That(acunit.GetDirectional());
        Assert.That(acunit.informationFlags.Contains(InformationFlag.TEMPERATURE));
        Assert.That(acunit.informationFlags.Contains(InformationFlag.OBJECT_TEMPERATURE));
        Assert.That(acunit.GetRadiationHeat() == 50);
    }

    [Test]
    public void ACUnit_With_GridPoint_Inside_Sets_Gridpoint_Heat_And_Locks_It()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        acunit.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetCurrentHeat() == acunit.GetRadiationHeat());
        Assert.That(gridPoint.GetIsLocked());
    }
}
