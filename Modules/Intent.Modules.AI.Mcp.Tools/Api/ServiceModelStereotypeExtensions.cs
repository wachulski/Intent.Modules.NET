using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modelers.Services.Api;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModelExtensions", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.Api
{
    public static class ServiceModelStereotypeExtensions
    {
        public static MCPTool GetMCPTool(this ServiceModel model)
        {
            var stereotype = model.GetStereotype(MCPTool.DefinitionId);
            return stereotype != null ? new MCPTool(stereotype) : null;
        }


        public static bool HasMCPTool(this ServiceModel model)
        {
            return model.HasStereotype(MCPTool.DefinitionId);
        }

        public static bool TryGetMCPTool(this ServiceModel model, out MCPTool stereotype)
        {
            if (!HasMCPTool(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new MCPTool(model.GetStereotype(MCPTool.DefinitionId));
            return true;
        }

        public class MCPTool
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "5905583d-bcae-4f2c-8f53-8b0e16eef2ba";

            public MCPTool(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

        }

    }
}