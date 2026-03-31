using System;
using Intent.Engine;
using Intent.Modules.Common.CSharp.Nuget;
using Intent.Modules.Common.VisualStudio;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.CSharp.Templates.NugetPackages", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools
{
    public class NugetPackages : INugetPackages
    {
        public const string ModelContextProtocolPackageName = "ModelContextProtocol";

        public void RegisterPackages()
        {
            NugetRegistry.Register(ModelContextProtocolPackageName,
                (framework) => (framework.Major, framework.Minor) switch
                    {
                        _ => throw new Exception($"Unsupported Framework `{framework.Major}` for NuGet package '{ModelContextProtocolPackageName}'"),
                    }
                );
        }

        public static NugetPackageInfo ModelContextProtocol(IOutputTarget outputTarget) => NugetRegistry.GetVersion(ModelContextProtocolPackageName, outputTarget.GetMaxNetAppVersion());
    }
}