// op: replace
//
// ▼ anchor（RebuildInternalData で、グループのエントリをキーの表に積む foreach 全体）
// 上流: foreach (AddressableAssetEntry e in g.entries) { AddEntriesToTables(m_keyToEntries, e); }
foreach\s*\(\s*AddressableAssetEntry\s+e\s+in\s+g\s*\.\s*entries\s*\)\s*\{\s*AddEntriesToTables\s*\(\s*m_keyToEntries\s*,\s*e\s*\)\s*;\s*\}
// Before: foreach (AddressableAssetEntry e in g.entries)
//         {
//             AddEntriesToTables(m_keyToEntries, e);
//         }
// After:  // f4-patch:<id>
//         var schema = g.GetSchema<...>(); bool includeAddress = ...; ...
//         foreach (AddressableAssetEntry e in g.entries)
//         {
//             AddEntriesToTables(m_keyToEntries, e, includeAddress, includeGuid, includeLabels);
//         }
//
// ▼ body（foreach を置き換える）
{{marker}}
var schema = g.GetSchema<GroupSchemas.BundledAssetGroupSchema>();
bool includeAddress = schema == null || schema.IncludeAddressInCatalog;
bool includeGuid = schema == null || schema.IncludeGUIDInCatalog;
bool includeLabels = schema == null || schema.IncludeLabelsInCatalog;
foreach (AddressableAssetEntry e in g.entries)
{
    AddEntriesToTables(m_keyToEntries, e, includeAddress, includeGuid, includeLabels);
}
