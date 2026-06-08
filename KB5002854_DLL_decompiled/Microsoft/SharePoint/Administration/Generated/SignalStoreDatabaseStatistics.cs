using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SignalStoreDatabaseStatistics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double ServerTotalDiskMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double ServerFreeDiskMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double DatabaseLogTotalMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double DatabaseLogUsedMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double DatabaseLogFreeMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double DatabaseTotalMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double DatabaseFreeMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double SignalCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double TotalMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double DataMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double IndexSizeMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double FreeMegabytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int AvgSignalSizeInBytes { get; private set; }

	public SignalStoreDatabaseStatistics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DatabaseName", out var value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ServerTotalDiskMegabytes", out value) && value is double)
		{
			ServerTotalDiskMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("ServerFreeDiskMegabytes", out value) && value is double)
		{
			ServerFreeDiskMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseLogTotalMegabytes", out value) && value is double)
		{
			DatabaseLogTotalMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseLogUsedMegabytes", out value) && value is double)
		{
			DatabaseLogUsedMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseLogFreeMegabytes", out value) && value is double)
		{
			DatabaseLogFreeMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseTotalMegabytes", out value) && value is double)
		{
			DatabaseTotalMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseFreeMegabytes", out value) && value is double)
		{
			DatabaseFreeMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("SignalCount", out value) && value is double)
		{
			SignalCount = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalMegabytes", out value) && value is double)
		{
			TotalMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("DataMegabytes", out value) && value is double)
		{
			DataMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("IndexSizeMegabytes", out value) && value is double)
		{
			IndexSizeMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("FreeMegabytes", out value) && value is double)
		{
			FreeMegabytes = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AvgSignalSizeInBytes", out value) && value is int)
		{
			AvgSignalSizeInBytes = (int)value;
		}
	}
}
