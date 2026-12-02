// op: replace
//
// ▼ anchor
// 上流: AsyncOperationHandle<TObject> LoadAssetWithChain<TObject>(AsyncOperationHandle dep, IResourceLocation loc)
AsyncOperationHandle<TObject>\s+LoadAssetWithChain<TObject>\(\s*AsyncOperationHandle\s+dep\s*,\s*IResourceLocation\s+loc\s*\)
//
// ▼ body
{{marker}}
AsyncOperationHandle<TObject> LoadAssetWithChain<TObject>(AsyncOperationHandle dep, IResourceLocation loc, bool expectToExist = true)
