// op: insert-in-block
//
// ▼ anchor（上流の OnHandleCompleted メソッド）
// 上流: void OnHandleCompleted(AsyncOperationHandle handle) { ... }
void\s+OnHandleCompleted\s*\(\s*AsyncOperationHandle\s+handle\s*\)
//
// ▼ body（完了したハンドルを抑制の集合から外す）
{{marker}}
m_SuppressErrorLogHandles.Remove(handle.GetHashCode());
