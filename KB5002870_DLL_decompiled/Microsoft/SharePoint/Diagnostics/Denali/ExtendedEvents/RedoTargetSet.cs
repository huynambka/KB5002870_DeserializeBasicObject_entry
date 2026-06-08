using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RedoTargetSet : SqlDenaliExtendedEvent
{
	public ulong LogBlockId { get; set; }

	public uint DatabaseId { get; set; }

	public override string EventName => "sqlserver.redo_target_set";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
