using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ChangeTrackingCleanup : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public uint Status { get; set; }

	public SqlserverChangeTrackingStatusId CleanupId { get; set; }

	public string Value { get; set; }

	public override string EventName => "sqlserver.change_tracking_cleanup";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
