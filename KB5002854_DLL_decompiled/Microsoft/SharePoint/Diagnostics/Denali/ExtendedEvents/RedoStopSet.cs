using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RedoStopSet : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public string StopMark { get; set; }

	public override string EventName => "sqlserver.redo_stop_set";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StopMark = value;
			break;
		}
	}
}
