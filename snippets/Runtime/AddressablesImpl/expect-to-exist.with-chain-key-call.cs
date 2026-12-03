// op: replace
//
// ▼ anchor
// 上流: return ResourceManager.CreateChainOperation(dep, op => LoadAssetAsync<TObject>(key));
return\s+ResourceManager\.CreateChainOperation\(\s*dep\s*,\s*op\s*=>\s*LoadAssetAsync<TObject>\(\s*key\s*\)\s*\)\s*;
//
// ▼ body
{{marker}}
return ResourceManager.CreateChainOperation(dep, op => LoadAssetAsync<TObject>(key, expectToExist));
