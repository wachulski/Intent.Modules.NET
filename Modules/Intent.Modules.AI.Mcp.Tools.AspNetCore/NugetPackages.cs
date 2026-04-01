using System;
using Intent.Engine;
using Intent.Modules.Common.CSharp.Nuget;
using Intent.Modules.Common.VisualStudio;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.CSharp.Templates.NugetPackages", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.AspNetCore
{
    public class NugetPackages : INugetPackages
    {
        public const string ModelContextProtocolPackageName = "ModelContextProtocol";
        public const string ModelContextProtocolAspNetCorePackageName = "ModelContextProtocol.AspNetCore";

        public void RegisterPackages()
        {
            NugetRegistry.Register(ModelContextProtocolPackageName,
                (framework) => (framework.Major, framework.Minor) switch
                    {
                        ( >= 10, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("Microsoft.Extensions.Caching.Abstractions", "10.0.5")
                            .WithNugetDependency("Microsoft.Extensions.Hosting.Abstractions", "10.0.5")
                            .WithNugetDependency("ModelContextProtocol.Core", "1.2.0"),
                        ( >= 9, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("Microsoft.Extensions.Caching.Abstractions", "10.0.5")
                            .WithNugetDependency("Microsoft.Extensions.Hosting.Abstractions", "10.0.5")
                            .WithNugetDependency("ModelContextProtocol.Core", "1.2.0"),
                        ( >= 8, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("Microsoft.Extensions.Caching.Abstractions", "10.0.5")
                            .WithNugetDependency("Microsoft.Extensions.Hosting.Abstractions", "10.0.5")
                            .WithNugetDependency("ModelContextProtocol.Core", "1.2.0"),
                        ( >= 2, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("Microsoft.Extensions.Caching.Abstractions", "10.0.5")
                            .WithNugetDependency("Microsoft.Extensions.Hosting.Abstractions", "10.0.5")
                            .WithNugetDependency("ModelContextProtocol.Core", "1.2.0"),
                        _ => throw new Exception($"Unsupported Framework `{framework.Major}` for NuGet package '{ModelContextProtocolPackageName}'"),
                    }
                );
            NugetRegistry.Register(ModelContextProtocolAspNetCorePackageName,
                (framework) => (framework.Major, framework.Minor) switch
                    {
                        ( >= 10, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("ModelContextProtocol", "1.2.0"),
                        ( >= 9, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("ModelContextProtocol", "1.2.0"),
                        ( >= 8, >= 0) => new PackageVersion("1.2.0")
                            .WithNugetDependency("ModelContextProtocol", "1.2.0"),
                        _ => throw new Exception($"Unsupported Framework `{framework.Major}` for NuGet package '{ModelContextProtocolAspNetCorePackageName}'"),
                    }
                );
        }

        public static NugetPackageInfo ModelContextProtocol(IOutputTarget outputTarget) => NugetRegistry.GetVersion(ModelContextProtocolPackageName, outputTarget.GetMaxNetAppVersion());

        public static NugetPackageInfo ModelContextProtocolAspNetCore(IOutputTarget outputTarget) => NugetRegistry.GetVersion(ModelContextProtocolAspNetCorePackageName, outputTarget.GetMaxNetAppVersion());
    }
}