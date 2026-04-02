using System.Collections.Generic;
using Intent.Modules.AI.Mcp.Tools.AspNetCore.Templates.McpToolsAspNetCoreConfiguration;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: DefaultIntentManaged(Mode.Fully, Targets = Targets.Usings)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.TemplateExtensions", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.AspNetCore.Templates
{
    public static class TemplateExtensions
    {
        public static string GetMcpToolsAspNetCoreConfigurationName(this IIntentTemplate template)
        {
            return template.GetTypeName(McpToolsAspNetCoreConfigurationTemplate.TemplateId);
        }

    }
}