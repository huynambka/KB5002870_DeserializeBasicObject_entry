using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class LargeFileUploadCallEvent : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Method { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid UploadId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long FileOffset { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Length { get; private set; }

	public LargeFileUploadCallEvent(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Method", out var value))
		{
			Method = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UploadId", out value) && value is Guid)
		{
			UploadId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("FileOffset", out value) && value is long)
		{
			FileOffset = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Length", out value) && value is long)
		{
			Length = (long)value;
		}
	}
}
