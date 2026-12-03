// op: replace
//
// ▼ anchor（上流の internal class 宣言を探す）
// 上流: internal class DelayedActionManager : ComponentSingleton<DelayedActionManager>
(?<![\w.])internal\s+(?P<decl>class\s+DelayedActionManager\b)
// Before: internal class DelayedActionManager
// After:  // f4-patch:<id>
//         public class DelayedActionManager
//
// ▼ body（宣言の直前にマーカー行を足して public にする）
{{marker}}
public {{decl}}
