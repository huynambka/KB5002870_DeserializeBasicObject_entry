using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class ChangeTrackingCleanup : SqlExtendedEvent
{
	public uint Dbid { get; set; }

	public int Objid { get; set; }

	public uint Status { get; set; }

	public SqlserverChangeTrackingStatusId CleanupId { get; set; }

	public string Value { get; set; }

	public override string EventName => "sqlserver.change_tracking_cleanup";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Dbid = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Objid = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CleanupId = (SqlserverChangeTrackingStatusId)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Value = value;
			break;
		}
	}
}
