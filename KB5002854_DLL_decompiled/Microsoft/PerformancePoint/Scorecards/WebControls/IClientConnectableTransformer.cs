using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public interface IClientConnectableTransformer
{
	string AssemblyQualifiedName { get; }

	string ID { get; set; }

	List<string> InUseParameterNames { get; }

	void LoadConfiguration(string configuration);

	string SaveConfiguration();
}
