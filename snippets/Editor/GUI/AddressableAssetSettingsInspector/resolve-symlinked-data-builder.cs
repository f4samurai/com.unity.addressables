// op: insert-after
// blank: no
//
// ▼ anchor（OnAddDataBuilder で、ファイル選択ダイアログの結果が空なら抜けるところまで）
// 上流: var assetPath = EditorUtility.OpenFilePanelWithFilters("Data Builder", ...); if (string.IsNullOrEmpty(assetPath)) return;
EditorUtility\.OpenFilePanelWithFilters\(\s*"Data Builder"[^;]*;\s*if\s*\(\s*string\.IsNullOrEmpty\(\s*assetPath\s*\)\s*\)\s*return\s*;
// Before: if (string.IsNullOrEmpty(assetPath))
//             return;
//         var builder = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath.Substring(assetPath.IndexOf("Assets/", ...)));
// After:  if (string.IsNullOrEmpty(assetPath))
//             return;
//         // f4-patch:<id>
//         if (File.Exists(assetPath) && assetPath.IndexOf("Assets/", ...) == -1) { ... }
//         var builder = ...;
//
// ▼ body（シンボリックリンク越しに選ぶと実体のパスが返り "Assets/" を含まないので、同名の ScriptableObject を探して確認のうえ差し替える）
{{marker}}
if (File.Exists(assetPath) && assetPath.IndexOf("Assets/", StringComparison.Ordinal) == -1)
{
    UnityEngine.Debug.Log("Data Builder asset is not in the Assets folder, this is a symbol link searching by name...");
    string fileName = Path.GetFileNameWithoutExtension(assetPath);
    var files = AssetDatabase.FindAssets(fileName + " t:ScriptableObject");
    if (files == null || files.Length == 0)
    {
        return;
    }
    if (files.Length > 1)
    {
        UnityEngine.Debug.LogError("Data Builder asset must be only one asset with that name in the Assets folder.");
        return;
    }
    bool result = EditorUtility.DisplayDialog(
        "Title",
        $"{assetPath} はSymbol Linkファイルので、Unityでこのファイル名を使って探した、{AssetDatabase.GUIDToAssetPath(files[0])}正しいファイルですか？",
        "はい",
        "いいえ"
    );
    if (result)
    {
        assetPath = AssetDatabase.GUIDToAssetPath(files[0]);
        UnityEngine.Debug.Log($"Correct file path in Unity is {assetPath}.");
    }
    else
    {
        return;
    }
}
