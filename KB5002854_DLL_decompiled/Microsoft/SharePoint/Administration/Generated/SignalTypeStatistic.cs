using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SignalTypeStatistic : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Type { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfSignals { get; private set; }

	public SignalTypeStatistic(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Type", out var value))
		{
			Type = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfSignals", out value) && value is int)
		{
			NumberOfSignals = (int)value;
		}
	}
}
