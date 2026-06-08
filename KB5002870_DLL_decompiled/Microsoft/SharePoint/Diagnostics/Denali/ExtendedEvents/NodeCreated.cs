using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class NodeCreated : SqlDenaliExtendedEvent
{
	public ushort NodeId { get; set; }

	public ulong CpuMask { get; set; }

	public ulong AffinityMask { get; set; }

	public ushort CpuGroup { get; set; }

	public override string EventName => "sqlos.node_created";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CpuMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CpuGroup = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
