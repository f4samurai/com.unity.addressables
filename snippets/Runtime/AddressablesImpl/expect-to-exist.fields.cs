// op: insert-after
//
// ▼ anchor（上流の定数宣言を探す）
// 上流: internal const string kCacheDataFolder = "...";
internal\s+const\s+string\s+kCacheDataFolder\b[^;]*;
//
// ▼ body（ログを抑制する例外の目印と、抑制するハンドルの集合）
{{marker}}
const string kSuppressErrorLogExceptionDataKey = "suppressErrorLog";
HashSet<int> m_SuppressErrorLogHandles = new HashSet<int>();
