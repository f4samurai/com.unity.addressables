// op: replace
//
// ▼ anchor（GetLocatorFromCatalog でカタログを読む if 文。LoadFromFile(string, bool) は ENABLE_JSON_CATALOG のとき無いのでコンパイルエラーになる）
// 上流: if (Path.GetFileNameWithoutExtension(p).EndsWith("catalog"))
//           return ContentCatalogData.LoadFromFile(p, true).CreateCustomLocator();
// 1.21.x の上流は LoadFromFile(p) なので対象外（patches.json の versions で 2.x だけに当てる）
(?P<cond>if\s*\(\s*Path\.GetFileNameWithoutExtension\(\s*p\s*\)\.EndsWith\(\s*"catalog"\s*\)\s*\))\s*return\s+ContentCatalogData\.LoadFromFile\(\s*p\s*,\s*true\s*\)\.CreateCustomLocator\(\)\s*;
//
// ▼ body
{{cond}}
{
    {{marker}}
#if ENABLE_JSON_CATALOG
    return ContentCatalogData.LoadFromFile(p).CreateCustomLocator();
#else
    return ContentCatalogData.LoadFromFile(p, true).CreateCustomLocator();
#endif
}
