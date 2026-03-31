using Intent.Metadata.Models;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public interface IMcpToolOperationParameterModel
{
    //HttpInputSource? Source { get; }
    string? HeaderName { get; }
    string? QueryStringName { get; }
    ICanBeReferencedType? MappedPayloadProperty { get; }
    string? Value { get; }
}