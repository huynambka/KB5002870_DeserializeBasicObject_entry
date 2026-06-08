using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableStoreItemGet : SqlDenaliExtendedEvent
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

	public FilestreamFiletableItemUsageMode UsageMode { get; set; }

	public bool CreateIfNotExists { get; set; }

	public bool IsCreatedNew { get; set; }

	public uint ItemAttributes { get; set; }

	public long FcbId { get; set; }

	public uint PathComponentCount { get; set; }

	public DateTime CreationTime { get; set; }

	public DateTime LastWriteTime { get; set; }

	public DateTime LastAccessTime { get; set; }

	public DateTime ChangeTime { get; set; }

	public uint Attributes { get; set; }

	public long EndOfFile { get; set; }

	public long AllocationSize { get; set; }

	public string VolumeDeviceName { get; set; }

	public string RelativePath { get; set; }

	public string Path { get; set; }

	public byte[] AncestorItemId { get; set; }

	public byte[] RetrievedItemId { get; set; }

	public override string EventName => "filestream.filetable_store_item_get";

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
			UsageMode = (FilestreamFiletableItemUsageMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			CreateIfNotExists = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			IsCreatedNew = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ItemAttributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			FcbId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			PathComponentCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			LastAccessTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			ChangeTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			Attributes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			EndOfFile = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			AllocationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 22:
			VolumeDeviceName = value;
			break;
		case 23:
			RelativePath = value;
			break;
		case 24:
			Path = value;
			break;
		case 25:
			AncestorItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 26:
			RetrievedItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
