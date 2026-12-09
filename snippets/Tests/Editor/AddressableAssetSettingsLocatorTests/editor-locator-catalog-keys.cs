// op: insert-in-block
//
// ▼ anchor（ロケーターのテストクラスの宣言。クラス本体の末尾に足す）
// 上流: public class AddressableAssetSettingsLocatorTests { ... }
public\s+class\s+AddressableAssetSettingsLocatorTests\b
// Before: public class AddressableAssetSettingsLocatorTests
//         {
//             ...
//         }
// After:  public class AddressableAssetSettingsLocatorTests
//         {
//             ...
//             // f4-patch:<id>
//             [TestCase(...)] public void WhenGroupExcludesKeyFromCatalog_...() { ... }
//         }
//
// ▼ body（クラス本体の末尾、閉じ括弧の直前に入る）
{{marker}}
[TestCase(false, true, true)]
[TestCase(true, false, true)]
[TestCase(true, true, false)]
public void WhenGroupExcludesKeyFromCatalog_LocateWithExcludedKeyFails(bool includeAddress, bool includeGuid, bool includeLabels)
{
    var path = GetPath("asset1.asset");
    var guid = CreateAsset("asset1", path);
    var entry = m_Settings.CreateOrMoveEntry(guid, m_Settings.DefaultGroup);
    entry.address = "address1";
    entry.SetLabel("label1", true, true);
    var schema = m_Settings.DefaultGroup.GetSchema<BundledAssetGroupSchema>();
    schema.IncludeAddressInCatalog = includeAddress;
    schema.IncludeGUIDInCatalog = includeGuid;
    schema.IncludeLabelsInCatalog = includeLabels;
    var locator = new AddressableAssetSettingsLocator(m_Settings);

    void AssertLocate(object key, bool included)
    {
        if (included)
            AssertLocateResult<UnityEngine.AddressableAssets.Tests.TestObject>(locator, key, path);
        else
            Assert.IsFalse(locator.Locate(key, typeof(UnityEngine.AddressableAssets.Tests.TestObject), out _), $"Key {key} should not be located");
    }

    AssertLocate("address1", includeAddress);
    AssertLocate(guid, includeGuid);
    AssertLocate("label1", includeLabels);
}
