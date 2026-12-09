// op: replace
// extend: block
//
// ▼ anchor（エントリのアドレス・GUID・ラベルをキーの表に積むメソッドの宣言。extend: block で本体の閉じ括弧まで）
// 上流: static void AddEntriesToTables(Dictionary<object, HashSet<AddressableAssetEntry>> keyToEntries, AddressableAssetEntry e) { ... }
static\s+void\s+AddEntriesToTables\s*\(\s*Dictionary\s*<\s*object\s*,\s*HashSet\s*<\s*AddressableAssetEntry\s*>\s*>\s+keyToEntries\s*,\s*AddressableAssetEntry\s+e\s*\)
// Before: static void AddEntriesToTables(..., AddressableAssetEntry e) { AddEntry(e, e.address, ...); AddEntry(e, e.guid, ...); if (e.labels != null) ... }
// After:  // f4-patch:<id>
//         static void AddEntriesToTables(..., AddressableAssetEntry e, bool includeAddress, bool includeGuid, bool includeLabels)
//         { 引数が false のキーは積まない }
//
// ▼ body（メソッド全体を置き換える）
{{marker}}
static void AddEntriesToTables(Dictionary<object, HashSet<AddressableAssetEntry>> keyToEntries, AddressableAssetEntry e, bool includeAddress, bool includeGuid, bool includeLabels)
{
    if (includeAddress)
        AddEntry(e, e.address, keyToEntries);
    if (includeGuid)
        AddEntry(e, e.guid, keyToEntries);

    if (includeLabels && e.labels != null)
    {
        foreach (string l in e.labels)
        {
            AddEntry(e, l, keyToEntries);
        }
    }
}
