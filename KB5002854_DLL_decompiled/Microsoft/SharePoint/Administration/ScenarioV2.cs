using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class ScenarioV2
{
	public string Name { get; set; }

	public IEnumerable<string> Deps { get; set; }

	public IEnumerable<string> Bundles { get; set; }

	public IEnumerable<string> IncludedFlights { get; set; }

	public IEnumerable<string> ExcludedFlights { get; set; }
}
