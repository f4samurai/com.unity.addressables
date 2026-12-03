// op: replace
//
// ▼ anchor
// 上流: return TrackHandle(ResourceManager.ProvideResource<TObject>(location));
return\s+TrackHandle\(\s*ResourceManager\.ProvideResource<TObject>\(\s*location\s*\)\s*\)\s*;
//
// ▼ body
{{marker}}
var handle = ResourceManager.ProvideResource<TObject>(location);
if (!expectToExist)
    m_SuppressErrorLogHandles.Add(handle.GetHashCode());
return TrackHandle(handle);
