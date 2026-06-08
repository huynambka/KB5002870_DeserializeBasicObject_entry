using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrWsfcChangeNotifierSevereError : SqlDenaliExtendedEvent
{
	public uint ErrorNumber { get; set; }

	public override string EventName => "sqlserver.hadr_wsfc_change_notifier_severe_error";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
