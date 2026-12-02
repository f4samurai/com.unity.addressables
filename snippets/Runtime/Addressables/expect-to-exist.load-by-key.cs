// op: replace
//
// ▼ anchor
// 上流: public static AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(object key)
public\s+static\s+AsyncOperationHandle<TObject>\s+LoadAssetAsync<TObject>\(\s*object\s+key\s*\)
//
// ▼ body（ドキュメントコメントの末尾に引数の説明を足す）
/// <param name="expectToExist">If false, no error is logged when the asset cannot be found or loaded.</param>
{{marker}}
public static AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(object key, bool expectToExist = true)
