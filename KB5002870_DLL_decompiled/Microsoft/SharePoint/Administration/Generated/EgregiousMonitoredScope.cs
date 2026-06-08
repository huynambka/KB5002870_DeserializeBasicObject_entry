using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class EgregiousMonitoredScope : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ParentName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Duration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CpuDuration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int QueryCount { get; private set; }

	public EgregiousMonitoredScope(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Name", out var value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ParentName", out value))
		{
			ParentName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Duration", out value) && value is long)
		{
			Duration = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CpuDuration", out value) && value is long)
		{
			CpuDuration = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryCount", out value) && value is int)
		{
			QueryCount = (int)value;
		}
	}
}
