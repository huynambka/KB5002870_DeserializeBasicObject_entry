using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class FarmLevelStatistic : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AnalysisRun { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string StatisticName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SignalType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Value { get; private set; }

	public FarmLevelStatistic(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("AnalysisRun", out var value))
		{
			AnalysisRun = value as string;
		}
		if (entry.CustomProperties.TryGetValue("StatisticName", out value))
		{
			StatisticName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SignalType", out value))
		{
			SignalType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Value", out value) && value is int)
		{
			Value = (int)value;
		}
	}
}
