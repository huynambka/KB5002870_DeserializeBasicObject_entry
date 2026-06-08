using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CheckpointBegin : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.checkpoint_begin";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
