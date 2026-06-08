using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class VersionBreakdownLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string extension { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int partition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalSizeOfCurrentVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CountOfCurrentVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalBlobs { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalCompressedSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CurrentVersionCompressedSize { get; private set; }

	public VersionBreakdownLog(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("extension", out value))
		{
			extension = value as string;
		}
		if (entry.CustomProperties.TryGetValue("partition", out value) && value is int)
		{
			partition = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalSizeOfCurrentVersion", out value) && value is long)
		{
			TotalSizeOfCurrentVersion = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CountOfCurrentVersion", out value) && value is long)
		{
			CountOfCurrentVersion = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalSize", out value) && value is long)
		{
			TotalSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalBlobs", out value) && value is long)
		{
			TotalBlobs = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalCompressedSize", out value) && value is long)
		{
			TotalCompressedSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CurrentVersionCompressedSize", out value) && value is long)
		{
			CurrentVersionCompressedSize = (long)value;
		}
	}
}
