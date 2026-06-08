using Cil;
using Cil.Events.Internal;

namespace Microsoft.Office.Project.Server.Diagnostics;

internal class SPAssemblyVersionMetricEvent : IMetricEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Count => 1;

	[LoggingField(LogProperty = true)]
	public string AssemblyVersion { get; set; }

	public SPAssemblyVersionMetricEvent(string assemblyVersion)
	{
		AssemblyVersion = assemblyVersion;
	}
}
