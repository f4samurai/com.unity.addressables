// op: replace
//
// ▼ anchor（LogException(op, ex) で、失敗した操作のエラーを出す行）
// 上流: Debug.LogError(ex.ToString());
Debug\.LogError\(\s*ex\.ToString\(\)\s*\)\s*;
// Before: Debug.LogError(ex.ToString());
// After:  // f4-patch:<id>
//         if (!ShouldSuppressErrorLog(op, ex))
//             Debug.LogError(ex.ToString());
//
// ▼ body
{{marker}}
if (!ShouldSuppressErrorLog(op, ex))
    Debug.LogError(ex.ToString());
