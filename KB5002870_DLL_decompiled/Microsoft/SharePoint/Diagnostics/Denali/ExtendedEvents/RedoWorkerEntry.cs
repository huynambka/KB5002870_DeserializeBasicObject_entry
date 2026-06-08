using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RedoWorkerEntry : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.redo_worker_entry";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
