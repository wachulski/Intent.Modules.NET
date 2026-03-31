using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modelers.Services.Api;
using OperationModel = Intent.Modelers.Services.Api.OperationModel;

namespace Intent.Modules.AI.Mcp.Tools.Api;

public class TraditionalServiceMcpToolOperationModel : IMcpToolOperationModel
{
    public TraditionalServiceMcpToolOperationModel(IMcpToolContainerModel container, OperationModel operationModel, ISoftwareFactoryExecutionContext context)
    {
        Id = operationModel.Id;
        Name = operationModel.Name;
        InternalElement = operationModel.InternalElement;
        Container = container;
        Comment = operationModel.Comment;
        TypeReference = operationModel.TypeReference;
        //Verb = httpEndpoint.Verb;
        //Route = BuildRoute(httpEndpoint.BaseRoute, httpEndpoint.SubRoute);
        //MediaType = httpEndpoint.MediaType;
        Parameters = operationModel.Parameters.Select(GetInput).ToList();
        ReturnType = operationModel.TypeReference.Element != null ? operationModel.TypeReference : null;
        Stereotypes = operationModel.InternalElement.Stereotypes;
    }

    public string Id { get; }
    public string Name { get; }
    public ITypeReference TypeReference { get; }
    public IEnumerable<IStereotype> Stereotypes { get; }
    public string Comment { get; }
    public ITypeReference? ReturnType { get; }
    //public HttpVerb Verb { get; }
    public string? Route { get; }
    //public HttpMediaType? MediaType { get; }
    public IElement InternalElement { get; }
    public IMcpToolContainerModel Container { get; }
    public IList<IMcpToolOperationParameterModel> Parameters { get; }
    
    private static IMcpToolOperationParameterModel GetInput(ParameterModel model)
    {
        return new McpToolOperationParameterModel(model);
    }
}