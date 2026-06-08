using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrArManagerStarting : SqlDenaliExtendedEvent
{
	public bool IsEntering { get; set; }

	public override string EventName => "sqlserver.hadr_ar_manager_starting";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			IsEntering = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
