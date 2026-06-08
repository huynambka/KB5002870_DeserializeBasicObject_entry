using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ExperimentDownloadLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ExperimentName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Success { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Cumulative { get; private set; }

	public ExperimentDownloadLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ExperimentName", out var value))
		{
			ExperimentName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Success", out value) && value is bool)
		{
			Success = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("Cumulative", out value) && value is bool)
		{
			Cumulative = (bool)value;
		}
	}
}
