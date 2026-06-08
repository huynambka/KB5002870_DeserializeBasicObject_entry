using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableStoreItemMoverename : SqlDenaliExtendedEvent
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

	public bool RenameOnly { get; set; }

	public bool ReplaceExisting { get; set; }

	public string CasePreservedName { get; set; }

	public byte[] ItemId { get; set; }

	public string OriginalPath { get; set; }

	public byte[] OriginalItemId { get; set; }

	public override string EventName => "filestream.filetable_store_item_moverename";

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
			RenameOnly = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			ReplaceExisting = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			CasePreservedName = value;
			break;
		case 12:
			ItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 13:
			OriginalPath = value;
			break;
		case 14:
			OriginalItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
