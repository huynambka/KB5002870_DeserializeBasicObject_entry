using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class NodeAffinityChanged : SqlDenaliExtendedEvent
{
	public ushort Id { get; set; }

	public ulong OldAffinityMask { get; set; }

	public ulong NewAffinityMask { get; set; }

	public override string EventName => "sqlos.node_affinity_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			OldAffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			NewAffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
