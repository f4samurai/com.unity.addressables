// op: insert-after
// extend: expr
//
// ▼ anchor（グループのドロップダウンのラベルを持つフィールド。extend: expr で宣言の ';' まで）
// 上流: static GUIContent s_GroupsDropdownLabelContent = new GUIContent("Group", "...");
static\s+GUIContent\s+s_GroupsDropdownLabelContent\s*=
// Before: static GUIContent s_GroupsDropdownLabelContent = ...;
// After:  static GUIContent s_GroupsDropdownLabelContent = ...;
//
//         // f4-patch:<id>
//         private static readonly GUIContent s_noAddressInCatalogContent = ...;
//         private static bool IncludesAddressInCatalog(AddressableAssetGroup group) { ... }
//
// ▼ body（アンカーの宣言の次に、空行を挟んで入る）
{{marker}}
private static readonly GUIContent s_noAddressInCatalogContent = new GUIContent("(No address: not included in the catalog)",
    "Include Addresses in Catalog is disabled for this group, so this asset cannot be loaded by its address on device. Load it by a key this group includes in the catalog (GUID / label), or as a dependency.");

private static bool IncludesAddressInCatalog(AddressableAssetGroup group)
{
    var schema = group != null ? group.GetSchema<UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema>() : null;
    return schema == null || schema.IncludeAddressInCatalog;
}
