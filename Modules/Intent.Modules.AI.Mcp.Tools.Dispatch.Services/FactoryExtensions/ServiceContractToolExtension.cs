using System.Linq;
using Intent.Engine;
using Intent.Modules.AI.Mcp.Tools.Api;
using Intent.Modules.AI.Mcp.Tools.Templates.McpToolClass;
using Intent.Modules.Application.Contracts.Templates.ServiceContract;
using Intent.Modules.Application.Dtos.Templates.DtoModel;
using Intent.Modules.Common;
using Intent.Modules.Common.Plugins;
using Intent.Modules.Common.Templates;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.Dispatch.Services.FactoryExtensions
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class ServiceContractToolExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Modules.AI.Mcp.Tools.Dispatch.Services.ServiceContractToolExtension";

        [IntentManaged(Mode.Ignore)]
        public override int Order => 0;

        /// <summary>
        /// This is an example override which would extend the
        /// <see cref="ExecutionLifeCycleSteps.AfterTemplateRegistrations"/> phase of the Software Factory execution.
        /// See <see cref="FactoryExtensionBase"/> for all available overrides.
        /// </summary>
        /// <remarks>
        /// It is safe to update or delete this method.
        /// </remarks>
        protected override void OnAfterTemplateRegistrations(IApplication application)
        {
            var templates = application.FindTemplateInstances<McpToolClassTemplate>(TemplateDependency.OnTemplate(McpToolClassTemplate.TemplateId));
            foreach (var template in templates)
            {
                if (template.Model is not TraditionalServiceMcpToolContainerModel)
                {
                    continue;
                }

                InstallServiceContractDispatch(template);
            }
        }

        private void InstallServiceContractDispatch(McpToolClassTemplate template)
        {
            template.AddTypeSource(DtoModelTemplate.TemplateId, "List<{0}>");
            template.CSharpFile.OnBuild(file =>
            {
                var @class = file.Classes.First();
                var ctor = @class.Constructors.First();
                ctor.AddParameter(template.GetTypeName(ServiceContractTemplate.TemplateId, template.Model), "appService", p =>
                {
                    p.IntroduceReadonlyField((_, assignment) => assignment.ThrowArgumentNullException());
                });

                foreach (var method in @class.Methods)
                {
                    if (method.RepresentedModel is not IMcpToolOperationModel operationModel)
                    {
                        continue;
                    }

                    template.CSharpFile.OnBuild(_ =>
                    {
                        method.InsertStatement(0, $"""
                                                   var cancellationToken = {template.UseType("System.Threading.CancellationToken")}.None;
                                                   """);
                    }, int.MaxValue);

                    var awaitModifier = string.Empty;
                    var arguments = string.Join(", ", operationModel.Parameters
                        .Select(param => param.TypeReference.HasGuidType() ? $"{param.Name}" : param.Name ?? ""));

                    if (!operationModel.InternalElement.HasStereotype("Synchronous"))
                    {
                        awaitModifier = "await ";
                    }

                    // if NOT async or IS async but the "no cancellation token" property is not true
                    if (!operationModel.InternalElement.HasStereotype("Synchronous") &&
                        !(operationModel.InternalElement.HasStereotype("Asynchronous") &&
                         operationModel.InternalElement.GetStereotype("Asynchronous").TryGetProperty("2801e2a9-5797-406f-b289-43af8fbb2d7e", out var property) &&
                         property.Value == "true"))
                    {
                        
                        arguments = string.IsNullOrEmpty(arguments)
                            ? "cancellationToken"
                            : $"{arguments}, cancellationToken";
                    }

                    if (operationModel.ReturnType != null)
                    {
                        var defaultResultValue = GetDefaultValue(template.GetTypeName(operationModel));

                        method.AddStatement($"var result = {defaultResultValue};");
                        method.AddStatement($"result = {awaitModifier}_appService.{operationModel.Name}({arguments});",
                            stmt => stmt.AddMetadata("service-contract-dispatch", true)
                                .AddMetadata("dispatch-command", "service-contract"));
                    }
                    else
                    {
                        method.AddStatement($"{awaitModifier}_appService.{operationModel.Name}({arguments});",
                            stmt => stmt.AddMetadata("service-contract-dispatch", true)
                                .AddMetadata("dispatch-command", "service-contract"));
                    }

                    var returnStatement = method.Statements.LastOrDefault(x => x.ToString()!.Trim().StartsWith("return "));
                    if (returnStatement != null)
                    {
                        returnStatement.Remove();
                        returnStatement = template.GetReturnStatement(operationModel);
                        method.AddStatement(returnStatement);
                    }
                }
            });

        }

        /// <summary>
        /// This is an example override which would extend the
        /// <see cref="ExecutionLifeCycleSteps.BeforeTemplateExecution"/> phase of the Software Factory execution.
        /// See <see cref="FactoryExtensionBase"/> for all available overrides.
        /// </summary>
        /// <remarks>
        /// It is safe to update or delete this method.
        /// </remarks>
        protected override void OnBeforeTemplateExecution(IApplication application)
        {
            // Your custom logic here.
        }
        
        private static string GetDefaultValue(string type) => type switch
        {
            "Guid" => "Guid.Empty",
            _ => $"default({type})"
        };
    }
}