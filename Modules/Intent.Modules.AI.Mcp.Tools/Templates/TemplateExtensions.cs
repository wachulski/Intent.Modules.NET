using System.Collections.Generic;
using Intent.Modules.AI.Mcp.Tools.Api;
using Intent.Modules.AI.Mcp.Tools.Templates.McpToolClass;
using Intent.Modules.AI.Mcp.Tools.Templates.Startup;
using Intent.Modules.Common.Templates;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: DefaultIntentManaged(Mode.Fully, Targets = Targets.Usings)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.TemplateExtensions", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.Templates
{
    public static class TemplateExtensions
    {
        public static string GetMcpToolClassTemplateName<T>(this IIntentTemplate<T> template) where T : IMcpToolContainerModel
        {
            return template.GetTypeName(McpToolClassTemplate.TemplateId, template.Model);
        }

        public static string GetMcpToolClassTemplateName(this IIntentTemplate template, IMcpToolContainerModel model)
        {
            return template.GetTypeName(McpToolClassTemplate.TemplateId, model);
        }

        public static string GetStartupTemplateName(this IIntentTemplate template)
        {
            return template.GetTypeName(StartupTemplate.TemplateId);
        }

    }
}