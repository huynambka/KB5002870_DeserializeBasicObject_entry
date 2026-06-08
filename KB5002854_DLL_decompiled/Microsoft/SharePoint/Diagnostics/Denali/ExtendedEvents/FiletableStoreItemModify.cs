using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableStoreItemModify : SqlDenaliExtendedEvent
{
	public uint CorrelationProcessId { get; set; }

	public uint CorrelationThreadId { get; set; }

	public uint CorrelationHandleId { get; set; }

	public uint CorrelationIrpId { get; set; }

	public uint CorrelationRequestId { get; set; }

	public uint FileContext { get; set; }

	public ulong Duration { get; set; }

	public DateTime StartTimestamp { get; set; }

	public DateTime EndTimestamp { get; set; }

	public FilestreamFiletableStoreItemModifyType OperationType { get; set; }

	public bool DataChanged { get; set; }

	public DateTime CreationTime { get; set; }

	public DateTime LastWriteTime { get; set; }

	public DateTime LastAccessTime { get; set; }

	public DateTime ChangeTime { get; set; }

	public uint Attributes { get; set; }

	public long EndOfFile { get; set; }

	public long AllocationSize { get; set; }

	public DateTime OriginalCreationTime { get; set; }

	public DateTime OriginalLastWriteTime { get; set; }

	public DateTime OriginalLastAccessTime { get; set; }

	public DateTime OriginalChangeTime { get; set; }

	public uint OriginalAttributes { get; set; }

	public long OriginalEndOfFile { get; set; }

	public long OriginalAllocationSize { get; set; }

	public string VolumeDeviceName { get; set; }

	public string RelativePath { get; set; }

	public string OriginalVolumeDeviceName { get; set; }

	public string OriginalRelativePath { get; set; }

	public byte[] ItemContext { get; set; }

	public override string EventName => "filestream.filetable_store_item_modify";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			OperationType = (FilestreamFiletableStoreItemModifyType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			DataChanged = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			LastAccessTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			ChangeTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			Attributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			EndOfFile = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			AllocationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			OriginalCreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			OriginalLastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			OriginalLastAccessTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			OriginalChangeTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 22:
			OriginalAttributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 23:
			OriginalEndOfFile = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 24:
			OriginalAllocationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 25:
			VolumeDeviceName = value;
			break;
		case 26:
			RelativePath = value;
			break;
		case 27:
			OriginalVolumeDeviceName = value;
			break;
		case 28:
			OriginalRelativePath = value;
			break;
		case 29:
			ItemContext = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
