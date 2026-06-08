using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class AnalysisRunStatistics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AnalysisName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long WallclockSeconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long AggregatedTargetRuntimeSeconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long NetworkBytesRead { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long NetworkBytesWritten { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DiskBytesRead { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DiskBytesWritten { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long PeakDiskUsageBytes { get; private set; }

	public AnalysisRunStatistics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("AnalysisName", out var value))
		{
			AnalysisName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WallclockSeconds", out value) && value is long)
		{
			WallclockSeconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AggregatedTargetRuntimeSeconds", out value) && value is long)
		{
			AggregatedTargetRuntimeSeconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("NetworkBytesRead", out value) && value is long)
		{
			NetworkBytesRead = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("NetworkBytesWritten", out value) && value is long)
		{
			NetworkBytesWritten = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DiskBytesRead", out value) && value is long)
		{
			DiskBytesRead = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DiskBytesWritten", out value) && value is long)
		{
			DiskBytesWritten = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PeakDiskUsageBytes", out value) && value is long)
		{
			PeakDiskUsageBytes = (long)value;
		}
	}
}
