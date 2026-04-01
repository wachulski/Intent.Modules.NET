using Intent.Metadata.Models;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public interface IMcpToolOperationParameterModel : IHasName, IHasTypeReference, IMetadataModel
{
    //HttpInputSource? Source { get; }
    string? HeaderName { get; }
    string? QueryStringName { get; }
    ICanBeReferencedType? MappedPayloadProperty { get; }
    string? Value { get; }
}