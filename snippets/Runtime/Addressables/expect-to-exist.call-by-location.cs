// op: replace
//
// ▼ anchor
// 上流: return m_Addressables.LoadAssetAsync<TObject>(location);
return\s+m_Addressables\.LoadAssetAsync<TObject>\(\s*location\s*\)\s*;
//
// ▼ body
{{marker}}
return m_Addressables.LoadAssetAsync<TObject>(location, expectToExist);
