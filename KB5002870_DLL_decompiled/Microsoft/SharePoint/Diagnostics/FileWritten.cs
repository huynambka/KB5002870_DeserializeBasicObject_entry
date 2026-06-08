using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class FileWritten : SqlExtendedEvent
{
	public SqlserverFileIoMode Mode { get; set; }

	public long FileHandle { get; set; }

	public ulong Offset { get; set; }

	public ushort DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public ushort FileGroupId { get; set; }

	public string Path { get; set; }

	public byte[] IoData { get; set; }

	public override string EventName => "sqlserver.file_written";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileGroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Path = value;
			break;
		case 7:
			IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
