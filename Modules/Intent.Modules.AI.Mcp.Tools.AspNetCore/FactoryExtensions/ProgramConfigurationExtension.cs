using System.Linq;
using Intent.Engine;
using Intent.Modules.Common;
using Intent.Modules.Common.CSharp.AppStartup;
using Intent.Modules.Common.CSharp.Builder;
using Intent.Modules.Common.CSharp.Templates;
using Intent.Modules.Common.CSharp.VisualStudio;
using Intent.Modules.Common.Plugins;
using Intent.Plugins.FactoryExtensions;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.FactoryExtension", Version = "1.0")]

namespace Intent.Modules.AI.Mcp.Tools.AspNetCore.FactoryExtensions
{
    [IntentManaged(Mode.Fully, Body = Mode.Merge)]
    public class ProgramConfigurationExtension : FactoryExtensionBase
    {
        public override string Id => "Intent.Modules.AI.Mcp.Tools.AspNetCore.ProgramConfigurationExtension";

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
            var programTemplates = application.FindTemplateInstances<IProgramTemplate>("App.Program");
            if (programTemplates == null || !programTemplates.Any())
            {
                return;
            }

            foreach (var programTemplate in programTemplates)
            {
                UpdateProgramFile(programTemplate);
            }
        }

        private static void UpdateProgramFile(IProgramTemplate programTemplate)
        {
            programTemplate.CSharpFile.OnBuild(file =>
            {
                file.AddUsing("ModelContextProtocol.Server");
                file.AddUsing("Microsoft.Extensions.Configuration");
                file.AddUsing("Microsoft.Extensions.Logging");

                programTemplate.ProgramFile.ConfigureMainStatementsBlock(statements =>
                {
                    if (statements.FindStatement(p => p.ToString().Contains("var builder")) is CSharpStatement varBuilder)
                    {
                        
                        varBuilder.InsertBelow(new CSharpStatement("builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly(typeof(ProductCatalogsService).Assembly);"));
                    }
                    
                    if (statements.FindStatement(p => p.ToString().Contains("var app")) is CSharpStatement varApp)
                    {
                        varApp.InsertBelow(new CSharpStatement("app.MapMcp(\"mcp\");"));
                    }
                });
            }, 30);

        }
    }
}