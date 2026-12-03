// op: insert-in-block
//
// ▼ anchor（テストクラス）
// 上流: public class ContentCatalogTests { ... }
public\s+class\s+ContentCatalogTests\b
//
// ▼ body（クラス本体の末尾に入る）
{{marker}}
static string DescribeLocations(ContentCatalogData.ResourceLocator locator, object key, Type locType)
{
    Assert.IsTrue(locator.Locate(key, locType, out var locs), $"Locate failed for key {key}");
    var sb = new StringBuilder();
    foreach (var l in locs)
    {
        sb.Append(l.InternalId).Append('|').Append(l.PrimaryKey).Append('|').Append(l.ProviderId).Append('|').Append(l.ResourceType);
        if (l.HasDependencies)
        {
            foreach (var d in l.Dependencies)
                sb.Append('|').Append(d.InternalId);
        }

        sb.Append(';');
    }

    return sb.ToString();
}

// リセット前にキャッシュが効いていることを先に確かめ、API が何もしなくても通るテストにしない。
// 上限 0 はキャッシュ無効、上限 4 は常に押し出しが起きる値で、300 キーを 2 周して両方の経路を通す
[Test]
public void ResetBinaryCatalogLocatorCache_WhenLimitIsFarBelowKeyCount_EvictsCachedObjectsAndLocateReturnsSameResults([Values(0, 4)] int maxCachedObjects)
{
    const int bundleCount = 4;
    const int assetCount = 300;
    var locType = typeof(UnityEngine.Object);
    var entries = new List<ContentCatalogDataEntry>();
    var bundleKeys = new List<object>();
    for (int b = 0; b < bundleCount; b++)
    {
        var bundleKey = $"Bundle.{b}";
        entries.Add(new ContentCatalogDataEntry(typeof(AssetBundle), $"Path/Bundle{b}.bundle", "AssetBundleProvider", new object[] { bundleKey }));
        bundleKeys.Add(bundleKey);
    }

    var assetKeys = new List<object>();
    for (int i = 0; i < assetCount; i++)
    {
        var key = $"Asset.{i}";
        entries.Add(new ContentCatalogDataEntry(
            locType,
            $"Path/Inside/asset{i}.prefab",
            "BundledAssetProvider",
            new object[] { key, $"Label.{i / 10}" },
            new object[] { bundleKeys[i % bundleCount], bundleKeys[(i + 1) % bundleCount] }));
        assetKeys.Add(key);
    }

    var catalog = new ContentCatalogData();
    catalog.SetData(entries);
    var data = catalog.SerializeToByteArray();
    var loadedCatalog = new ContentCatalogData(new BinaryStorageBuffer.Reader(data, 1024, 0, new ContentCatalogData.Serializer()));
    var locator = loadedCatalog.CreateCustomLocator("", null) as ContentCatalogData.ResourceLocator;
    Assert.IsNotNull(locator);

    var expected = new Dictionary<object, string>();
    foreach (var key in assetKeys)
        expected[key] = DescribeLocations(locator, key, locType);

    locator.Locate(assetKeys[0], locType, out var cachedLocations);
    locator.Locate(assetKeys[0], locType, out var cachedLocationsAgain);
    Assert.AreSame(cachedLocations[0], cachedLocationsAgain[0], "Before the reset, the cached instance should be returned for the same key.");

    UnityEngine.AddressableAssets.Addressables.ResetBinaryCatalogLocatorCache(locator, maxCachedObjects);

    locator.Locate(assetKeys[0], locType, out var locationsBeforeEviction);
    var heldLocation = locationsBeforeEviction[0];
    for (int pass = 0; pass < 2; pass++)
    {
        foreach (var key in assetKeys)
            Assert.AreEqual(expected[key], DescribeLocations(locator, key, locType), $"pass {pass}, key {key}");
    }

    locator.Locate(assetKeys[0], locType, out var locationsAfterEviction);
    Assert.AreNotSame(heldLocation, locationsAfterEviction[0], "After iterating far beyond the limit, the location should be evicted and deserialized again.");
}

[Test]
public void BinaryCatalogLocator_WhenAssetsHaveSameDependencySet_SharesDependencyList()
{
    const int bundleCount = 4;
    const int assetCount = 40;
    var locType = typeof(UnityEngine.Object);
    var entries = new List<ContentCatalogDataEntry>();
    var bundleKeys = new List<object>();
    for (int b = 0; b < bundleCount; b++)
    {
        var bundleKey = $"Bundle.{b}";
        entries.Add(new ContentCatalogDataEntry(typeof(AssetBundle), $"Path/Bundle{b}.bundle", "AssetBundleProvider", new object[] { bundleKey }));
        bundleKeys.Add(bundleKey);
    }

    for (int i = 0; i < assetCount; i++)
    {
        entries.Add(new ContentCatalogDataEntry(
            locType,
            $"Path/Inside/asset{i}.prefab",
            "BundledAssetProvider",
            new object[] { $"Asset.{i}" },
            new object[] { bundleKeys[i % bundleCount], bundleKeys[(i + 1) % bundleCount] }));
    }

    var catalog = new ContentCatalogData();
    catalog.SetData(entries);
    var data = catalog.SerializeToByteArray();
    var loadedCatalog = new ContentCatalogData(new BinaryStorageBuffer.Reader(data, 1024, 0, new ContentCatalogData.Serializer()));
    var locator = loadedCatalog.CreateCustomLocator("", null) as ContentCatalogData.ResourceLocator;
    Assert.IsNotNull(locator);

    IList<IResourceLocation> Dependencies(int assetIndex)
    {
        Assert.IsTrue(locator.Locate($"Asset.{assetIndex}", locType, out var locs));
        return locs[0].Dependencies;
    }

    var first = Dependencies(0);
    Assert.AreEqual(2, first.Count);
    Assert.AreSame(first, Dependencies(bundleCount), "Assets with the same dependency set should share the dependency list.");
    Assert.AreNotSame(first, Dependencies(1), "Assets with a different dependency set should get a different list.");

    UnityEngine.AddressableAssets.Addressables.ResetBinaryCatalogLocatorCache(locator, 0);

    var afterReset = Dependencies(bundleCount * 2);
    Assert.AreSame(first, afterReset, "The list should stay shared after the locations are recreated with the cache disabled.");
    Assert.AreEqual("Path/Bundle0.bundle", afterReset[0].InternalId);
    Assert.AreEqual("Path/Bundle1.bundle", afterReset[1].InternalId);
}

[Test]
public void ResetBinaryCatalogLocatorCache_WhenLocatorIsNotBinaryCatalog_DoesNothing()
{
    var locType = typeof(UnityEngine.Object);
    var locationMap = new ResourceLocationMap("test");
    locationMap.Add("a", new ResourceLocationBase("a", "id", "provider", locType));

    Assert.DoesNotThrow(() => UnityEngine.AddressableAssets.Addressables.ResetBinaryCatalogLocatorCache(locationMap, 4));
    Assert.DoesNotThrow(() => UnityEngine.AddressableAssets.Addressables.ResetBinaryCatalogLocatorCache(null, 4));
    Assert.IsTrue(locationMap.Locate("a", locType, out var locs));
    Assert.AreEqual(1, locs.Count);
    Assert.AreEqual("id", locs[0].InternalId);
}
