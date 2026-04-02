using Intent.Metadata.Models;
using Intent.Modelers.Services.Api;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public class McpToolOperationParameterModel : IMcpToolOperationParameterModel
{
    public McpToolOperationParameterModel(ParameterModel model)
    {
        Name = model.Name;
        TypeReference = model.TypeReference;
        Id = model.Id;
        //Source = model.Source;
        //HeaderName = model.HeaderName;
        //QueryStringName = model.QueryStringName;
        //MappedPayloadProperty = model.MappedPayloadProperty;
        Value = model.Value;
    }

    public string Name { get; }
    public ITypeReference TypeReference { get; }
    public string Id { get; }
    //public HttpInputSource? Source { get; }
    public string? HeaderName { get; } = string.Empty;
    public string? QueryStringName { get; } = string.Empty;
    public ICanBeReferencedType? MappedPayloadProperty { get; } = default;
    public string? Value { get; }
}