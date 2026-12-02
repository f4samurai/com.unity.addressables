// op: replace
//
// ▼ anchor
// 上流: return m_Addressables.LoadAssetAsync<TObject>(key);
return\s+m_Addressables\.LoadAssetAsync<TObject>\(\s*key\s*\)\s*;
//
// ▼ body
{{marker}}
return m_Addressables.LoadAssetAsync<TObject>(key, expectToExist);
