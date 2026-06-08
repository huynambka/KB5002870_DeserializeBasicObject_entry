using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class LargeFileUploadBrowserEvent : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MimeType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long FileSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid UploadId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Method { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ChunkNumber { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ChunkSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int HttpStatus { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UploadTime { get; private set; }

	public LargeFileUploadBrowserEvent(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("MimeType", out var value))
		{
			MimeType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FileSize", out value) && value is long)
		{
			FileSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("UploadId", out value) && value is Guid)
		{
			UploadId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("Method", out value))
		{
			Method = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ChunkNumber", out value) && value is int)
		{
			ChunkNumber = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ChunkSize", out value) && value is int)
		{
			ChunkSize = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("HttpStatus", out value) && value is int)
		{
			HttpStatus = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("UploadTime", out value) && value is long)
		{
			UploadTime = (long)value;
		}
	}
}
