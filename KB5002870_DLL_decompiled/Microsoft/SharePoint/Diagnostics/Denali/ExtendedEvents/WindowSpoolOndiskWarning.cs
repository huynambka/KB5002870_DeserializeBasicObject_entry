using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class WindowSpoolOndiskWarning : SqlDenaliExtendedEvent
{
	public int QueryOperationNodeId { get; set; }

	public override string EventName => "sqlserver.window_spool_ondisk_warning";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			QueryOperationNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
