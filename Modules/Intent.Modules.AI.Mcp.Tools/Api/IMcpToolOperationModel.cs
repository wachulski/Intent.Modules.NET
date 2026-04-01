using System.Collections.Generic;
using Intent.Metadata.Models;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public interface IMcpToolOperationModel : IMetadataModel, IHasName, IHasTypeReference, IHasStereotypes
{
    string Comment { get; }
    ITypeReference? ReturnType { get; }
    //HttpVerb Verb { get; }
    string? Route { get; }
    //HttpMediaType? MediaType { get; }
    IElement InternalElement { get; }
    IMcpToolContainerModel Container { get; }
    IList<IMcpToolOperationParameterModel> Parameters { get; }
    
    bool IsReadOnly { get; }
}