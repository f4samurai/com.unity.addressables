// op: insert-after
// extend: block
//
// ▼ anchor（上流のこのプロパティを探す。上流側は変更しない）
// 上流: public static IEnumerable<IResourceLocator> ResourceLocators { ... }
public\s+static\s+IEnumerable<IResourceLocator>\s+ResourceLocators\b
//
// ▼ body（アンカーの直後に空行を挟んで入る）
{{marker}}
/// <summary>
/// Recreates the deserialization cache of a binary catalog locator with a new size limit. Cached objects are discarded.
/// The cache grows with the number of keys on every load request, so use this to shrink the cache of a rarely used catalog.
/// The cache only reuses deserialized objects, so shrinking it does not change lookup results.
/// </summary>
/// <param name="locator">The locator to reset. Does nothing if it is not created from a binary catalog.</param>
/// <param name="maxCachedObjects">The maximum number of cached objects. 0 disables the cache.</param>
public static void ResetBinaryCatalogLocatorCache(IResourceLocator locator, int maxCachedObjects)
{
#if !ENABLE_JSON_CATALOG
    if (locator is ContentCatalogData.ResourceLocator binaryCatalogLocator)
    {
        binaryCatalogLocator.ResetReaderCache(maxCachedObjects, 0);
    }
#endif
}
