using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CheckpointEnd : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.checkpoint_end";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
