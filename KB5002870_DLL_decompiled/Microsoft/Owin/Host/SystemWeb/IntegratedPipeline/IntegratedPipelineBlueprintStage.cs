using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;

internal class IntegratedPipelineBlueprintStage
{
	public string Name { get; set; }

	public IntegratedPipelineBlueprintStage NextStage { get; set; }

	public Func<IDictionary<string, object>, Task> EntryPoint { get; set; }
}
