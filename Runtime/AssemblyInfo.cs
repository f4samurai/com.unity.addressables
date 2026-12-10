using System.Reflection;
using System.Runtime.CompilerServices;

[assembly: AssemblyCompany("Unity Technologies")]

#if UNITY_EDITOR
[assembly: InternalsVisibleTo("Unity.Addressables.Editor")]
[assembly: InternalsVisibleTo("Unity.Addressables.Editor.Tests")]
#endif
[assembly: InternalsVisibleTo("Unity.Addressables.Runtime.Tests")]
[assembly: InternalsVisibleTo("Unity.Addressables.Samples.Tests")]
[assembly: InternalsVisibleTo("Unity.Addressables.Android")]
// f4-patch:internals-visible-to
[assembly: InternalsVisibleTo("F4samurai.Addressables.Editor")]
[assembly: InternalsVisibleTo("F4samurai.Infrastructure.Editor")]
