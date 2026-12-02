// op: insert-after
// requires: ResetCache
//
// ▼ anchor（Reader のフィールド宣言を探す。ResetCache が無い 1.21.x ではこのパッチごと skip される）
// 上流: StringBuilder stringBuilder;
StringBuilder\s+stringBuilder\s*;
//
// ▼ body（依存セットのオフセットごとに依存リストを共有する。LRU キャッシュとは別で ResetCache では消えない。メインスレッド専用）
{{marker}}
const int k_SharedDependencyListsCapacity = 512;
internal readonly Dictionary<uint, List<ResourceManagement.ResourceLocations.IResourceLocation>> SharedDependencyLists =
    new Dictionary<uint, List<ResourceManagement.ResourceLocations.IResourceLocation>>(k_SharedDependencyListsCapacity);
