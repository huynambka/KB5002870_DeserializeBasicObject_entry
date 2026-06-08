using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class CompressionInfoLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileExtension { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalUncompressedSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalCompressedSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CompressionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CompressionLevel { get; private set; }

	public CompressionInfoLog(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("FileExtension", out value))
		{
			FileExtension = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TotalUncompressedSize", out value) && value is long)
		{
			TotalUncompressedSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalCompressedSize", out value) && value is long)
		{
			TotalCompressedSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CompressionType", out value))
		{
			CompressionType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CompressionLevel", out value) && value is int)
		{
			CompressionLevel = (int)value;
		}
	}
}
