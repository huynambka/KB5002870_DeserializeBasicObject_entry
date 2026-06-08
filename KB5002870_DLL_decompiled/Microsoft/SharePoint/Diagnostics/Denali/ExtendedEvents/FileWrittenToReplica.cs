using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FileWrittenToReplica : SqlDenaliExtendedEvent
{
	public SqlserverFileIoMode Mode { get; set; }

	public string FileHandle { get; set; }

	public ulong Offset { get; set; }

	public ushort DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public ushort FilegroupId { get; set; }

	public ulong Size { get; set; }

	public string Path { get; set; }

	public byte[] IoData { get; set; }

	public override string EventName => "sqlserver.file_written_to_replica";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileHandle = value;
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
			FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Size = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Path = value;
			break;
		case 8:
			IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
