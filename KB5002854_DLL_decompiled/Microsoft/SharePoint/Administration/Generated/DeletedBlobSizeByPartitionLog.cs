using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class DeletedBlobSizeByPartitionLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Partition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int count { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Size { get; private set; }

	public DeletedBlobSizeByPartitionLog(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("Partition", out value) && value is int)
		{
			Partition = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("count", out value) && value is int)
		{
			count = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Size", out value) && value is long)
		{
			Size = (long)value;
		}
	}
}
