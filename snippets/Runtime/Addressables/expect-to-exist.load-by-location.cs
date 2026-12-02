// op: replace
//
// ▼ anchor
// 上流: public static AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(IResourceLocation location)
public\s+static\s+AsyncOperationHandle<TObject>\s+LoadAssetAsync<TObject>\(\s*IResourceLocation\s+location\s*\)
//
// ▼ body（ドキュメントコメントの末尾に引数の説明を足す）
/// <param name="expectToExist">If false, no error is logged when the asset cannot be loaded.</param>
{{marker}}
public static AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(IResourceLocation location, bool expectToExist = true)
