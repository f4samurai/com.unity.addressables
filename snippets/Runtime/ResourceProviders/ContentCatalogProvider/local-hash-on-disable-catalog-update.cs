// op: insert-after
// blank: no
//
// ▼ anchor（オフライン時に「キャッシュがあればキャッシュを読む」if ブロック全体。直後に else が無いときだけ一致する）
// 上流: if (!string.IsNullOrEmpty(m_LocalHashValue) && !m_Retried && !string.IsNullOrEmpty(Application.persistentDataPath)) { ... }
// 1.21.x の上流はすでに else でローカルハッシュを設定している（patches.json の versions で 2.x だけに当てる）
if\s*\(\s*!string\.IsNullOrEmpty\(\s*m_LocalHashValue\s*\)\s*&&\s*!m_Retried\s*&&\s*!string\.IsNullOrEmpty\(\s*Application\.persistentDataPath\s*\)\s*\)[^\n]*\n\s*\{[^{}]*\}(?!\s*else\b)
// Before: if (...) { idToLoad = ...; }
// After:  if (...) { idToLoad = ...; }
//         // f4-patch:<id>
//         else
//         {
//             m_LocalHashValue = Hash128.Compute(idToLoad).ToString();
//         }
//
// ▼ body（if ブロックの閉じ括弧の次の行に、空行を挟まずに入る）
{{marker}}
else
{
    m_LocalHashValue = Hash128.Compute(idToLoad).ToString();
}
