using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.Services.Api;
using Intent.Modules.Common.Types.Api;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public class TraditionalServiceMcpToolContainerModel : IMcpToolContainerModel
{
    public TraditionalServiceMcpToolContainerModel(ServiceModel service, ISoftwareFactoryExecutionContext context)
    {
        Id = service.Id;
        Name = service.Name;
        TypeReference = service.InternalElement.TypeReference;
        Folder = service.Folder;
        Stereotypes = service.Stereotypes;
        InternalElement = service.InternalElement;
        Operations = service.Operations
            .Select(op => new TraditionalServiceMcpToolOperationModel(this, op, context))
            .ToList();
    }

    public string Id { get; }
    public string Name { get; }
    public ITypeReference TypeReference { get; }
    public IFolder Folder { get; }
    public IEnumerable<IStereotype> Stereotypes { get; }
    public IElement InternalElement { get; }
    
    public IReadOnlyCollection<IMcpToolOperationModel> Operations { get; }
}