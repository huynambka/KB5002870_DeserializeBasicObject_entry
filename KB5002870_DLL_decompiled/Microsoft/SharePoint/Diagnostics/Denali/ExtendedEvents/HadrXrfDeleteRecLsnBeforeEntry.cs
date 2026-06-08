using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrXrfDeleteRecLsnBeforeEntry : SqlDenaliExtendedEvent
{
	public int DbId { get; set; }

	public override string EventName => "sqlserver.hadr_xrf_deleteRecLsn_beforeEntry";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DbId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
