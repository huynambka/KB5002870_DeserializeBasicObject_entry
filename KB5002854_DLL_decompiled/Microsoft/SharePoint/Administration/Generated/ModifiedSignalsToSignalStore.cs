using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ModifiedSignalsToSignalStore : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfEntriesFilteredOut { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfSignalsSucceeded { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NumberOfSignalsFailed { get; private set; }

	public ModifiedSignalsToSignalStore(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("NumberOfEntriesFilteredOut", out var value) && value is int)
		{
			NumberOfEntriesFilteredOut = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfSignalsSucceeded", out value) && value is int)
		{
			NumberOfSignalsSucceeded = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NumberOfSignalsFailed", out value) && value is int)
		{
			NumberOfSignalsFailed = (int)value;
		}
	}
}
