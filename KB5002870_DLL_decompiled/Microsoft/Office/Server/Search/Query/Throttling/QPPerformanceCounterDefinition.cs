using System.Globalization;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QPPerformanceCounterDefinition
{
	internal string MachineName { get; set; }

	internal string CategoryName { get; set; }

	internal string CounterName { get; set; }

	internal string InstanceName { get; set; }

	internal string FullPath => string.Format(CultureInfo.InvariantCulture, "\\{0}\\{1}\\{2}\\{3}", MachineName, CategoryName, InstanceName, CounterName);

	public QPPerformanceCounterDefinition(string machineName, string categoryName, string counterName, string instanceName)
	{
		MachineName = machineName;
		CategoryName = categoryName;
		CounterName = counterName;
		InstanceName = instanceName;
	}
}
