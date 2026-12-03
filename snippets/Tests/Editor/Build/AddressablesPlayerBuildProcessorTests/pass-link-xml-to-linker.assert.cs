// op: replace
//
// ▼ anchor
// 上流: Assert.IsTrue(File.Exists(projectPath), "Link.xml file not found at project path when preparing for build");
Assert\.IsTrue\(\s*File\.Exists\(\s*projectPath\s*\)\s*,\s*"Link\.xml file not found at project path when preparing for build"\s*\)\s*;
//
// ▼ body
{{marker}}
Assert.IsFalse(File.Exists(projectPath), "Link.xml file should not be copied to the project path when preparing for build");
