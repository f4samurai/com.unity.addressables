// op: insert-in-block
//
// ▼ anchor（上流の BuildData メソッドを探す）
// 上流: public TResult BuildData<TResult>(AddressablesDataBuilderInput builderInput) where TResult : IDataBuilderResult { ... }
public\s+TResult\s+BuildData\s*<\s*TResult\s*>\s*\(
// Before: public TResult BuildData<TResult>(...) { ...; return result; }
// After:  public TResult BuildData<TResult>(...) { ...; return result;
//             // f4-patch:<id>
//             void CollectInnerExceptionInfo(...) { ... }
//         }
//
// ▼ body（メソッド本体の末尾にローカル関数として入る。depth 0 の例外は呼び出し元が出力済みなので書かない）
{{marker}}
void CollectInnerExceptionInfo(Exception ex, System.Text.StringBuilder sb, int depth)
{
    if (ex == null)
        return;

    if (depth > 0)
    {
        string indent = new string(' ', depth * 2);
        sb.AppendLine($"{indent}[Exception depth: {depth}]");
        sb.AppendLine($"{indent}Type       : {ex.GetType().FullName}");
        sb.AppendLine($"{indent}Message    : {ex.Message}");
        sb.AppendLine($"{indent}StackTrace :");
        sb.AppendLine($"{indent}{ex.StackTrace}");
    }

    if (ex is AggregateException aggEx)
    {
        foreach (var inner in aggEx.InnerExceptions)
            CollectInnerExceptionInfo(inner, sb, depth + 1);
    }
    else if (ex.InnerException != null)
    {
        sb.AppendLine($"{new string(' ', depth * 2)}↓ InnerException");
        CollectInnerExceptionInfo(ex.InnerException, sb, depth + 1);
    }
}
