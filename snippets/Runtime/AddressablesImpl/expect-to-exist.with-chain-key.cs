// op: replace
//
// ▼ anchor
// 上流: AsyncOperationHandle<TObject> LoadAssetWithChain<TObject>(AsyncOperationHandle dep, object key)
AsyncOperationHandle<TObject>\s+LoadAssetWithChain<TObject>\(\s*AsyncOperationHandle\s+dep\s*,\s*object\s+key\s*\)
//
// ▼ body
{{marker}}
AsyncOperationHandle<TObject> LoadAssetWithChain<TObject>(AsyncOperationHandle dep, object key, bool expectToExist = true)
