// op: replace
//
// ▼ anchor（key から見つけたロケーションでロードする if 文。本体が1文なので波括弧で包む）
// 上流: if (provider != null)
//           return TrackHandle(ResourceManager.ProvideResource<TObject>(loc));
(?P<cond>if\s*\(\s*provider\s*!=\s*null\s*\))\s*return\s+TrackHandle\(\s*ResourceManager\.ProvideResource<TObject>\(\s*loc\s*\)\s*\)\s*;
//
// ▼ body
{{cond}}
{
    {{marker}}
    var handle = ResourceManager.ProvideResource<TObject>(loc);
    if (!expectToExist)
        m_SuppressErrorLogHandles.Add(handle.GetHashCode());
    return TrackHandle(handle);
}
