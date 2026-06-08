using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BadMemoryDetected : SqlDenaliExtendedEvent
{
	public ulong BadPageCount { get; set; }

	public override string EventName => "sqlserver.bad_memory_detected";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			BadPageCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
