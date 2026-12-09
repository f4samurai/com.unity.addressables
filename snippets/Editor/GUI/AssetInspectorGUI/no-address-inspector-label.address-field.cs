// op: replace
//
// ▼ anchor（1 アセット選択時に、アドレス欄を編集不可で出すかを決める if の条件まで）
// 上流: if (!entryInfo.IsMainAsset || entryInfo.MainAssetEntry.IsSubAsset)
if\s*\(\s*!\s*entryInfo\s*\.\s*IsMainAsset\s*\|\|\s*entryInfo\s*\.\s*MainAssetEntry\s*\.\s*IsSubAsset\s*\)
// Before: if (!entryInfo.IsMainAsset || entryInfo.MainAssetEntry.IsSubAsset) { 編集不可のアドレス欄 } else { 編集できるアドレス欄 }
// After:  // f4-patch:<id>
//         if (!IncludesAddressInCatalog(entryInfo.MainAssetEntry.parentGroup)) { 「アドレスなし」の表示 }
//         else if (!entryInfo.IsMainAsset || ...) { 編集不可のアドレス欄 } else { 編集できるアドレス欄 }
//
// ▼ body（if の条件までを置き換える。続く本体と else は上流のまま）
{{marker}}
if (!IncludesAddressInCatalog(entryInfo.MainAssetEntry.parentGroup))
{
    using (new EditorGUI.DisabledScope(true))
        EditorGUILayout.LabelField(s_noAddressInCatalogContent, EditorStyles.textField, GUILayout.ExpandWidth(true));
}
else {{match}}
