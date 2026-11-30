using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using static UnityEngine.Audio.ProcessorInstance;

[TestFixture]
public class BoilerTests
{
    private Boiler boiler;

    [SetUp]
    public void Setup()
    {
        GameObject boilerObject = new GameObject("Boiler");
        boiler = boilerObject.AddComponent<Boiler>();
        boilerObject.transform.position = new Vector3(0, 0, 0);
        boilerObject.transform.localScale = new Vector3(2, 4, 10);
        boilerObject.AddComponent<BoxCollider>();
        boiler.Init(null);
    }

    [Test]
    public void Boiler_Correct_Values_On_Initialization()
    {
        Assert.That(boiler.GetDisplayName() == "Kandalló");
        Assert.That(boiler.GetDisplayImage().name == "boiler");
        Assert.That(boiler.GetLayerMask() == LayerMask.GetMask("House_layer"));
        Assert.That(!boiler.GetDirectional());
        Assert.That(boiler.informationFlags.Contains(InformationFlag.TEMPERATURE));
        Assert.That(boiler.informationFlags.Contains(InformationFlag.OBJECT_TEMPERATURE));
        Assert.That(boiler.GetRadiationHeat() == 60);
    }

    [Test]
    public void Boiler_With_GridPoint_Inside_Sets_Gridpoint_Heat_And_Locks_It()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        boiler.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetCurrentHeat() == boiler.GetRadiationHeat());
        Assert.That(gridPoint.GetIsLocked());
    }
}
