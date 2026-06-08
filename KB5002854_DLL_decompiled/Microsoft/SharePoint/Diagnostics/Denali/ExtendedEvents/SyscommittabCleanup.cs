using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SyscommittabCleanup : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int RowsDeleted { get; set; }

	public DateTime CleanedUptoDate { get; set; }

	public override string EventName => "sqlserver.syscommittab_cleanup";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RowsDeleted = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CleanedUptoDate = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
