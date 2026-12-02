// op: insert-after
//
// ▼ anchor（ResourceLocator のフィールド宣言。internal-locator-fields で internal になっていても一致する）
// 上流: string providerSuffix;
(?:internal\s+)?string\s+providerSuffix\s*;
//
// ▼ body
{{marker}}
internal void ResetReaderCache(int maxCachedObjects, uint minCachedObjSize)
{
    reader.ResetCache(maxCachedObjects, minCachedObjSize);
}
