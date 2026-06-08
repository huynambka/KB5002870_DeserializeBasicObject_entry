namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public class OsiPerfCounterCategory
{
	public string Symbol { get; set; }

	public string FriendlyName { get; set; }

	public string FriendlyDescription { get; set; }

	public uint MaxInstanceCount { get; set; }

	public OsiPerfCounter[] Counters { get; set; }
}
