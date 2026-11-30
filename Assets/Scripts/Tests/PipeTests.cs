using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class PipeTests
{
    private Pipe pipe;

    [SetUp]
    public void Setup()
    {
        GameObject pipeObject = new GameObject("Pipe");
        pipe = pipeObject.AddComponent<Pipe>();
        pipeObject.transform.position = new Vector3(0, 0, 0);
        pipeObject.transform.localScale = new Vector3(2, 4, 10);
        pipeObject.AddComponent<BoxCollider>();
        pipe.Init(null);
    }

    [Test]
    public void Pipe_Correct_Values_On_Initialization()
    {
        Assert.That(pipe.GetDisplayName() == "Cső");
        Assert.That(pipe.GetDisplayImage().name == "pipe_icon");
        Assert.That(pipe.GetLayerMask() == LayerMask.GetMask("Wall_layer"));
        Assert.That(pipe.GetDirectional());
        Assert.That(pipe.informationFlags.Contains(InformationFlag.TEMPERATURE));
        Assert.That(pipe.informationFlags.Contains(InformationFlag.OBJECT_TEMPERATURE));
        Assert.That(pipe.GetRadiationHeat() == 35);
    }

    [Test]
    public void Pipe_With_GridPoint_Inside_Sets_Gridpoint_Heat_And_Locks_It()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        pipe.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetCurrentHeat() == pipe.GetRadiationHeat());
        Assert.That(gridPoint.GetIsLocked());
    }
}
