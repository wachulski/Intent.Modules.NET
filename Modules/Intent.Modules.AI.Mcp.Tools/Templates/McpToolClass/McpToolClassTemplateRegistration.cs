using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.Domain.Api;
using Intent.Modelers.Services.Api;
using Intent.Modules.AI.Mcp.Tools.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.Registrations;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.TemplateRegistration.FilePerModel", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.Templates.McpToolClass
{
    [IntentManaged(Mode.Merge, Body = Mode.Merge, Signature = Mode.Fully)]
    public class McpToolClassTemplateRegistration : FilePerModelTemplateRegistration<IMcpToolContainerModel>
    {
        private readonly IMetadataManager _metadataManager;

        public McpToolClassTemplateRegistration(IMetadataManager metadataManager)
        {
            _metadataManager = metadataManager;
        }

        public override string TemplateId => McpToolClassTemplate.TemplateId;

        [IntentManaged(Mode.Fully)]
        public override ITemplate CreateTemplateInstance(IOutputTarget outputTarget, IMcpToolContainerModel model)
        {
            return new McpToolClassTemplate(outputTarget, model);
        }

        [IntentManaged(Mode.Merge, Body = Mode.Ignore, Signature = Mode.Fully)]
        public override IEnumerable<IMcpToolContainerModel> GetModels(IApplication application)
        {
            return _metadataManager.Services(application)
                .GetServiceModels()
                .Where(serv => serv.HasMCPTool())
                .Select(serv => new TraditionalServiceMcpToolContainerModel(serv, application))
                .ToList();
        }
    }
}