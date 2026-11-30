using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class WindowTests
{
    private Window window;

    [SetUp]
    public void Setup()
    {
        GameObject windowObject = new GameObject("Window");
        window = windowObject.AddComponent<Window>();
        windowObject.transform.position = new Vector3(0, 0, 0);
        windowObject.transform.localScale = new Vector3(2, 4, 10);
        windowObject.AddComponent<BoxCollider>();
        window.Init(null);
    }

    [Test]
    public void Window_Correct_Values_On_Initialization()
    {
        Assert.That(window.GetWindowMaterial() == WindowMaterial.PLASTIC_DOUBLE);
        Assert.That(window.GetDiffusivity() == EnumHelper.GetWindowMaterialDiffusivity(WindowMaterial.PLASTIC_DOUBLE));
        Assert.That(window.GetDisplayName() == "Ablak");
        Assert.That(window.GetDisplayImage().name == "window");
        Assert.That(window.GetLayerMask() == LayerMask.GetMask("Wall_layer"));
        Assert.That(window.GetDirectional());
        Assert.That(window.informationFlags.Contains(InformationFlag.DIFFUSIVITY));
        Assert.That(window.informationFlags.Contains(InformationFlag.WINDOW_MATERIAL));
    }

    [Test]
    public void Window_Material_Change_Changes_Diffusivity()
    {
        float originalDiffusivity = window.GetDiffusivity();

        window.SetMaterial(WindowMaterial.WOOD_SINGLE);

        Assert.That(window.GetDiffusivity() != originalDiffusivity);
    }

    [Test]
    public void Window_With_GridPoint_Inside_Sets_Gridpoint_Diffusivity()
    {
        GameObject point = new GameObject("Point");
        point.tag = "GridPoint";
        Collider collider = point.AddComponent<BoxCollider>();
        GridPoint gridPoint = point.AddComponent<GridPoint>();
        gridPoint.Init(null);

        window.OnTriggerEnter(collider);


        Assert.That(gridPoint.GetDiffusivity() == window.GetDiffusivity());
    }
}
