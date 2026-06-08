using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMActionDelta : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Version { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Action { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LastSeenCorrelationId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long BeginTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FirstChance { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NetworkDone { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ServerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EUPL { get; private set; }

	public RUMActionDelta(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Version", out var value) && value is int)
		{
			Version = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Action", out value) && value is int)
		{
			Action = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("LastSeenCorrelationId", out value))
		{
			LastSeenCorrelationId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BeginTime", out value) && value is long)
		{
			BeginTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("FirstChance", out value) && value is int)
		{
			FirstChance = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NetworkDone", out value) && value is int)
		{
			NetworkDone = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ServerTime", out value) && value is int)
		{
			ServerTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("EUPL", out value) && value is int)
		{
			EUPL = (int)value;
		}
	}
}
