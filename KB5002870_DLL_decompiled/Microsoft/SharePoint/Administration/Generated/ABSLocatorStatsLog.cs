using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ABSLocatorStatsLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ABSLocatorId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Count { get; private set; }

	public ABSLocatorStatsLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ServerName", out var value))
		{
			ServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseName", out value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ABSLocatorId", out value))
		{
			ABSLocatorId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Count", out value) && value is int)
		{
			Count = (int)value;
		}
	}
}
