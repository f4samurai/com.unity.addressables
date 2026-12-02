// op: insert-after
// extend: block
//
// ▼ anchor（上流の AddressablesPlayerBuildProcessor クラス。1.21.x は #if で古い Unity 用の同名クラスも持つので、基底クラスまで含めて一致させる）
// 上流: public class AddressablesPlayerBuildProcessor : BuildPlayerProcessor { ... }
public\s+class\s+AddressablesPlayerBuildProcessor\s*:\s*BuildPlayerProcessor\b
//
// ▼ body（クラスの直後に空行を挟んで入る。Assets へのコピーは、AssetImportWorker の CleanTemporaryPlayerBuildData がストリップ前に消すことがあるので使わない）
{{marker}}
internal sealed class AddressablesLinkXmlLinkerProcessor : UnityEditor.UnityLinker.IUnityLinkerProcessor
{
    public int callbackOrder => 0;

    public string GenerateAdditionalLinkXmlFile(UnityEditor.Build.Reporting.BuildReport report, UnityEditor.UnityLinker.UnityLinkerBuildPipelineData data)
    {
        string path = Path.GetFullPath(Path.Combine(Addressables.BuildPath, "AddressablesLink", "link.xml"));
        if (!File.Exists(path))
        {
            Debug.LogWarning($"Addressables link.xml was not found, so it is not passed to the linker: {path}");
            return null;
        }

        return path;
    }
}
