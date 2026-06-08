using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderProcessTextInfo : SqlDenaliExtendedEvent
{
	public SqlserverLogOp LogOperation { get; set; }

	public ulong RowsetId { get; set; }

	public ulong TextPointerTimestamp { get; set; }

	public ushort TextPointerFileId { get; set; }

	public uint TextPointerPageId { get; set; }

	public ushort TextPointerSlotId { get; set; }

	public int Coloffset { get; set; }

	public uint TextInfoFlags { get; set; }

	public ulong TextSize { get; set; }

	public ulong Offset { get; set; }

	public ulong OldSize { get; set; }

	public ulong NewSize { get; set; }

	public string CurrentLsn { get; set; }

	public override string EventName => "sqlserver.logreader_process_text_info";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogOperation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			TextPointerTimestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TextPointerFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TextPointerPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TextPointerSlotId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Coloffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TextInfoFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			TextSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			OldSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			NewSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			CurrentLsn = value;
			break;
		}
	}
}
