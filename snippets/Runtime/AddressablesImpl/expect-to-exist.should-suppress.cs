// op: insert-after
// extend: block
//
// ▼ anchor（上流の LogException(op, ex) メソッド）
// 上流: public void LogException(AsyncOperationHandle op, Exception ex) { ... }
public\s+void\s+LogException\s*\(\s*AsyncOperationHandle\s+op\s*,\s*Exception\s+ex\s*\)
//
// ▼ body（ハンドルを作った後の失敗はハンドルの集合で、作る前の失敗は例外の Data で判定する）
{{marker}}
bool ShouldSuppressErrorLog(AsyncOperationHandle op, Exception ex)
{
    if (m_SuppressErrorLogHandles.Contains(op.GetHashCode()))
        return true;

    return ex.Data.Contains(kSuppressErrorLogExceptionDataKey) && ex.Data[kSuppressErrorLogExceptionDataKey] is bool expectToExist && !expectToExist;
}
