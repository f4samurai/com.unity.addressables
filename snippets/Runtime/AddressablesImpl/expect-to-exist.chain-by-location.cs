// op: replace
//
// ▼ anchor
// 上流: return TrackHandle(LoadAssetWithChain<TObject>(ChainOperation, location));
return\s+TrackHandle\(\s*LoadAssetWithChain<TObject>\(\s*ChainOperation\s*,\s*location\s*\)\s*\)\s*;
//
// ▼ body
{{marker}}
return TrackHandle(LoadAssetWithChain<TObject>(ChainOperation, location, expectToExist));
