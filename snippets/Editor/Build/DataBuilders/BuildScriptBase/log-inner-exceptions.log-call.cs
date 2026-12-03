// op: insert-after
// blank: no
//
// ▼ anchor（BuildData の catch で、ビルドの例外のメッセージを出す行）
// 上流: Debug.LogError(errMessage);
Debug\.LogError\(\s*errMessage\s*\)\s*;
// Before: Debug.LogError(errMessage);
//         return ...;
// After:  Debug.LogError(errMessage);
//         // f4-patch:<id>
//         if (e.InnerException != null) { ... }
//         return ...;
//
// ▼ body（アンカーの次の行に入る）
{{marker}}
if (e.InnerException != null)
{
    var sb = new System.Text.StringBuilder();
    CollectInnerExceptionInfo(e.InnerException, sb, 0);
    Debug.LogError(sb.ToString());
}
