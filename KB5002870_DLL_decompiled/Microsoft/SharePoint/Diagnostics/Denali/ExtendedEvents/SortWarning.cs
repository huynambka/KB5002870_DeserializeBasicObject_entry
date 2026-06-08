using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SortWarning : SqlDenaliExtendedEvent
{
	public SqlserverSortWarningType SortWarningType { get; set; }

	public override string EventName => "sqlserver.sort_warning";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			SortWarningType = (SqlserverSortWarningType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
