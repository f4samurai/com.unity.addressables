// op: replace
//
// ▼ anchor
// 上流: return ResourceManager.CreateChainOperation(dep, op => LoadAssetAsync<TObject>(loc));
return\s+ResourceManager\.CreateChainOperation\(\s*dep\s*,\s*op\s*=>\s*LoadAssetAsync<TObject>\(\s*loc\s*\)\s*\)\s*;
//
// ▼ body
{{marker}}
return ResourceManager.CreateChainOperation(dep, op => LoadAssetAsync<TObject>(loc, expectToExist));
