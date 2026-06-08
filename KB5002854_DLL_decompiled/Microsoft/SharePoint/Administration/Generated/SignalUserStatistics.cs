using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SignalUserStatistics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfUsers { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfSignals { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int MaxSignalsPerUser { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int MinSignalsPerUser { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AvgSignalsPerUser { get; private set; }

	public SignalUserStatistics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("NumberOfUsers", out var value) && value is int)
		{
			NumberOfUsers = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfSignals", out value) && value is int)
		{
			NumberOfSignals = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxSignalsPerUser", out value) && value is int)
		{
			MaxSignalsPerUser = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("MinSignalsPerUser", out value) && value is int)
		{
			MinSignalsPerUser = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("AvgSignalsPerUser", out value) && value is double)
		{
			AvgSignalsPerUser = (double)value;
		}
	}
}
