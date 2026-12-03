// op: replace
//
// ▼ anchor
// 上流: public AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(IResourceLocation location)
public\s+AsyncOperationHandle<TObject>\s+LoadAssetAsync<TObject>\(\s*IResourceLocation\s+location\s*\)
//
// ▼ body
{{marker}}
public AsyncOperationHandle<TObject> LoadAssetAsync<TObject>(IResourceLocation location, bool expectToExist = true)
