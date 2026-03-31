using System.Collections.Generic;
using Intent.Metadata.Models;
using Intent.Modules.Common.Types.Api;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public interface IMcpToolContainerModel: IMetadataModel, IHasName, IHasTypeReference, IHasFolder<IFolder>, IHasStereotypes
{
    IElement? InternalElement { get; }
    
    IReadOnlyCollection<IMcpToolOperationModel> Operations { get; }
}