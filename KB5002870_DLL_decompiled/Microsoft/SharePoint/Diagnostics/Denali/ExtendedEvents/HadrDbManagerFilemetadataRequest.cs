using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrDbManagerFilemetadataRequest : SqlDenaliExtendedEvent
{
	public SqlserverHadrMessageType MessageType { get; set; }

	public uint FileId { get; set; }

	public SqlserverHadrFileMetadataType FileType { get; set; }

	public uint Status { get; set; }

	public uint FileCount { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_db_manager_filemetadata_request";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FileType = (SqlserverHadrFileMetadataType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FileCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
