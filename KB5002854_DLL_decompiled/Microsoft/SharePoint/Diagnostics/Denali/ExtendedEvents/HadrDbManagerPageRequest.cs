using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerPageRequest : SqlDenaliExtendedEvent
{
	public SqlserverHadrMessageType MessageType { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public uint Status { get; set; }

	public uint ReadAheadCount { get; set; }

	public Guid MessageLogId { get; set; }

	public string MinimumLsn { get; set; }

	public string PageLsn { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_page_request";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ReadAheadCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			MessageLogId = Guid.Parse(value);
			break;
		case 6:
			MinimumLsn = value;
			break;
		case 7:
			PageLsn = value;
			break;
		}
	}
}
