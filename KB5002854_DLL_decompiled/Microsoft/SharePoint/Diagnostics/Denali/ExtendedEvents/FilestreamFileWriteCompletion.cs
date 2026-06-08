using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FilestreamFileWriteCompletion : SqlDenaliExtendedEvent
{
	public ushort CompletionCount { get; set; }

	public byte[] Offsets { get; set; }

	public byte[] Sizes { get; set; }

	public override string EventName => "sqlserver.filestream_file_write_completion";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CompletionCount = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Offsets = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 2:
			Sizes = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
