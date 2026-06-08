using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public class OsiPerfCounter
{
	public PerfCounterId Id { get; set; }

	public string Symbol { get; set; }

	public PerfCounterType Kind { get; set; }

	public string FriendlyName { get; set; }

	public string FriendlyDescription { get; set; }
}
