// op: replace
//
// ▼ anchor（key に合うロケーションが無いときの失敗。ハンドルを作る前なので、例外の Data に印を付ける）
// 上流: return ResourceManager.CreateCompletedOperationWithException<TObject>(default(TObject), new InvalidKeyException(key, t, this));
return\s+ResourceManager\.CreateCompletedOperationWithException<TObject>\(\s*default\(TObject\)\s*,\s*new\s+InvalidKeyException\(\s*key\s*,\s*t\s*,\s*this\s*\)\s*\)\s*;
//
// ▼ body
{{marker}}
var ex = new InvalidKeyException(key, t, this);
ex.Data.Add(kSuppressErrorLogExceptionDataKey, expectToExist);
return ResourceManager.CreateCompletedOperationWithException<TObject>(default(TObject), ex);
