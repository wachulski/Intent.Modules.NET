using System;
using System.Collections.Generic;
using Intent.Engine;
using Intent.Modules.AI.Mcp.Tools.Api;
using Intent.Modules.Common;
using Intent.Modules.Common.CSharp.Builder;
using Intent.Modules.Common.CSharp.Templates;
using Intent.Modules.Common.Templates;
using Intent.Modules.Constants;
using Intent.RoslynWeaver.Attributes;
using Intent.Templates;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.CSharp.Templates.CSharpTemplatePartial", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.Templates.McpToolClass
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public partial class McpToolClassTemplate : CSharpTemplateBase<IMcpToolContainerModel>, ICSharpFileBuilderTemplate
    {
        public const string TemplateId = "Intent.Modules.AI.Mcp.Tools.McpToolClassTemplate";

        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public McpToolClassTemplate(IOutputTarget outputTarget, IMcpToolContainerModel model) : base(TemplateId, outputTarget, model)
        {
            AddNugetDependency(NugetPackages.ModelContextProtocol(outputTarget));
            
            AddUsing("ModelContextProtocol.Server");
            AddUsing("System.ComponentModel");
            
            AddTypeSource(TemplateRoles.Application.Contracts.Dto, "List<{0}>");
            AddTypeSource(TemplateRoles.Application.Command);
            AddTypeSource(TemplateRoles.Application.Query);
            AddTypeSource(TemplateRoles.Application.Contracts.Enum);
            
            FulfillsRole("Mcp.Tools.Api");
            
            CSharpFile = new CSharpFile(this.GetNamespace(), this.GetFolderPath())
                .AddClass($"{Model.Name}",
                    @class =>
                    {
                        @class.AddAttribute("McpServerToolType");
                        @class.AddConstructor();

                        foreach (var operation in model.Operations)
                        {
                            @class.AddMethod(
                                operation.ReturnType != null
                                    ? $"Task<{GetTypeName(operation.ReturnType)}"
                                    : "Task",
                                operation,
                                method =>
                                {
                                    method.Async();
                                    method.AddAttribute("McpServerTool", attr =>
                                    {
                                        if (operation.IsReadOnly)
                                        {
                                            attr.AddArgument($"ReadOnly = true");
                                        }
                                    });

                                    if (!string.IsNullOrEmpty(operation.Comment))
                                    {
                                        method.AddAttribute("Description",
                                            desc => desc.AddArgument($"\"{operation.Comment}\""));
                                    }

                                    foreach (var parameter in operation.Parameters)
                                    {
                                        method.AddParameter(parameter);
                                    }

                                    if (operation.ReturnType != null)
                                    {
                                        method.AddReturn("default");
                                    }
                                });
                        }
                    });
        }

        [IntentManaged(Mode.Fully)]
        public CSharpFile CSharpFile { get; }

        [IntentManaged(Mode.Fully)]
        protected override CSharpFileConfig DefineFileConfig()
        {
            return CSharpFile.GetConfig();
        }

        [IntentManaged(Mode.Fully)]
        public override string TransformText()
        {
            return CSharpFile.ToString();
        }

        public CSharpStatement GetReturnStatement(IMcpToolOperationModel operationModel)
        {
            var resultExpression = default(string);
            if (operationModel.ReturnType != null)
            {
                resultExpression = "result";
            }

            return new CSharpReturnStatement(resultExpression);
        }
    }
}