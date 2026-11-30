using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class ResourceLoaderTest
{
    [Test]
    public void ResourceLoader_Stores_Loaded_Object()
    {
        ResourceLoader.Get("Prefabs/GridPoint");

        Dictionary<string, Object[]> loaded = ResourceLoader.GetLoadedData();

        Assert.That(loaded.ContainsKey("Prefabs/GridPoint"));
        Assert.That(loaded["Prefabs/GridPoint"][0] != null);
    }

    [Test]
    public void ResourceLoader_Stores_All_Loaded_Object()
    {
        ResourceLoader.GetAll("Prefabs/Buildings");

        Dictionary<string, Object[]> loaded = ResourceLoader.GetLoadedData();

        Assert.That(loaded.ContainsKey("Prefabs/Buildings"));
        Assert.That(loaded["Prefabs/Buildings"][0] != null);
        Assert.That(loaded["Prefabs/Buildings"][1] != null);
        Assert.That(loaded["Prefabs/Buildings"][0].name == "Box_house");
        Assert.That(loaded["Prefabs/Buildings"][1].name == "L_house");
    }

    [Test]
    public void ResourceLoader_Second_Call_Takes_From_Dictionary()
    {
        ResourceLoader.GetAll("Prefabs/Buildings");

        Dictionary<string, Object[]> loaded = ResourceLoader.GetLoadedData();

        ResourceLoader.GetAll("Prefabs/Buildings");

        Assert.That(ResourceLoader.GetLoadedData().Count == loaded.Count);
    }
}
