using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableStoreTableOperation : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public DateTime StartTimestamp { get; set; }

	public DateTime EndTimestamp { get; set; }

	public FilestreamFiletableStoreTableOperationType OperationType { get; set; }

	public FilestreamFiletableStorePhase OperationPhase { get; set; }

	public uint DatabaseId { get; set; }

	public uint TableId { get; set; }

	public short FiletableVersion { get; set; }

	public bool IsEnabled { get; set; }

	public uint FilenameCollation { get; set; }

	public DateTime CreationTime { get; set; }

	public DateTime LastWriteTime { get; set; }

	public string TableDirectoryName { get; set; }

	public override string EventName => "filestream.filetable_store_table_operation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			OperationType = (FilestreamFiletableStoreTableOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			OperationPhase = (FilestreamFiletableStorePhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			FiletableVersion = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			IsEnabled = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			FilenameCollation = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			TableDirectoryName = value;
			break;
		}
	}
}
