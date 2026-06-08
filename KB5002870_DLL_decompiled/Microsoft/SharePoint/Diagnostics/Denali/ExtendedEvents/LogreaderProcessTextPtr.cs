using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderProcessTextPtr : SqlDenaliExtendedEvent
{
	public SqlserverLogOp LogOperation { get; set; }

	public ulong RowsetId { get; set; }

	public ulong TextPointerTimestamp { get; set; }

	public ushort TextPointerFileId { get; set; }

	public uint TextPointerPageId { get; set; }

	public ushort TextPointerSlotId { get; set; }

	public string CurrentLsn { get; set; }

	public override string EventName => "sqlserver.logreader_process_text_ptr";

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
			CurrentLsn = value;
			break;
		}
	}
}
