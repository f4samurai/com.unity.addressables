// op: replace
//
// ▼ anchor
// 上流: public AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(object key)
public\s+AsyncOperationHandle<TObject>\s+LoadAssetAsync<TObject>\(\s*object\s+key\s*\)
//
// ▼ body
{{marker}}
public AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(object key, bool expectToExist = true)
