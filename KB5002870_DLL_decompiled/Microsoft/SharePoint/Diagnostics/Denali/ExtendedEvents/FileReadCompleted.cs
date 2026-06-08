using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FileReadCompleted : SqlDenaliExtendedEvent
{
	public SqlserverFileIoMode Mode { get; set; }

	public ulong Duration { get; set; }

	public string FileHandle { get; set; }

	public ulong Offset { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public ushort FilegroupId { get; set; }

	public ulong Size { get; set; }

	public string Path { get; set; }

	public byte[] IoData { get; set; }

	public override string EventName => "sqlserver.file_read_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FileHandle = value;
			break;
		case 3:
			Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Path = value;
			break;
		case 9:
			IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
