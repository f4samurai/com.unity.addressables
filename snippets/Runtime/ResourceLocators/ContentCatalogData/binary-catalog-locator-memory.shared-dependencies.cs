// op: replace
//
// ▼ anchor（バイナリカタログのロケーションが依存リストを初めて作るところ）
// 上流: _deps = new List<IResourceLocation>();
//       reader.ProcessObjectArray<ResourceLocation, ResourceLocation>(dependencyDataOffset, out var size, this, ProcDependencies, true);
_deps\s*=\s*new\s+List<IResourceLocation>\(\)\s*;\s*reader\.ProcessObjectArray<ResourceLocation,\s*ResourceLocation>\(\s*dependencyDataOffset\s*,\s*out\s+var\s+size\s*,\s*this\s*,\s*ProcDependencies\s*,\s*true\s*\)\s*;
//
// ▼ body（同じ依存セットのロケーションは、Reader が持つ同じリストを使い回す）
{{marker}}
if (!reader.SharedDependencyLists.TryGetValue(dependencyDataOffset, out var sharedDeps))
{
    reader.ProcessObjectArray<ResourceLocation, ResourceLocation>(dependencyDataOffset, out var size, this, ProcDependencies, true);
    sharedDeps = _deps ?? new List<IResourceLocation>();
    reader.SharedDependencyLists.Add(dependencyDataOffset, sharedDeps);
}
_deps = sharedDeps;
