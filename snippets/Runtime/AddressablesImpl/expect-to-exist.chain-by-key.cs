// op: replace
//
// ▼ anchor
// 上流: return TrackHandle(LoadAssetWithChain<TObject>(ChainOperation, key));
return\s+TrackHandle\(\s*LoadAssetWithChain<TObject>\(\s*ChainOperation\s*,\s*key\s*\)\s*\)\s*;
//
// ▼ body
{{marker}}
return TrackHandle(LoadAssetWithChain<TObject>(ChainOperation, key, expectToExist));
