// op: replace
//
// ▼ anchor（player ビルドの準備で、コンテンツの link.xml を Assets/Addressables_Temp にコピーするブロック）
// 上流: string buildPath = Addressables.BuildPath + "/AddressablesLink/link.xml";
//       if (File.Exists(buildPath)) { ... File.Copy(buildPath, projectPath, true); ... }
string\s+buildPath\s*=\s*Addressables\.BuildPath\s*\+\s*"/AddressablesLink/link\.xml"\s*;\s*if\s*\(\s*File\.Exists\(\s*buildPath\s*\)\s*\)\s*\{[^{}]*\}
// Before: string buildPath = ...; if (File.Exists(buildPath)) { ...コピー... }
// After:  // f4-patch:<id>
//         // link.xml は AddressablesLinkXmlLinkerProcessor がストリップに直接渡す
//
// ▼ body
{{marker}}
// link.xml は AddressablesLinkXmlLinkerProcessor がストリップに直接渡す
