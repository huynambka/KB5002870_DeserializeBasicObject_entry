using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PerfFileTransfer : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsUpload { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long FileSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long PutFileOptions { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool CloneStreamNeeded { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool CloneUnknownStream { get; private set; }

	public PerfFileTransfer(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("IsUpload", out var value) && value is bool)
		{
			IsUpload = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("FileSize", out value) && value is long)
		{
			FileSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PutFileOptions", out value) && value is long)
		{
			PutFileOptions = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CloneStreamNeeded", out value) && value is bool)
		{
			CloneStreamNeeded = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("CloneUnknownStream", out value) && value is bool)
		{
			CloneUnknownStream = (bool)value;
		}
	}
}
