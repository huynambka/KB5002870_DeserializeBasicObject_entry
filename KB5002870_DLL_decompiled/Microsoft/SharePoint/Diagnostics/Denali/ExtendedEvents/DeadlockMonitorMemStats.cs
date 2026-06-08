using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DeadlockMonitorMemStats : SqlDenaliExtendedEvent
{
	public ulong CountCycles { get; set; }

	public uint PeakMemUtil { get; set; }

	public uint VertexPrimaryPoolCap { get; set; }

	public uint VertexSecondaryPoolCap { get; set; }

	public uint VertexAvgAllocCount { get; set; }

	public uint VertexMaxAllocCount { get; set; }

	public uint EdgePrimaryPoolCap { get; set; }

	public uint EdgeSecondaryPoolCap { get; set; }

	public uint EdgeAvgAllocCount { get; set; }

	public uint EdgeMaxAllocCount { get; set; }

	public uint SccPrimaryPoolCap { get; set; }

	public uint SccSecondaryPoolCap { get; set; }

	public uint SccAvgAllocCount { get; set; }

	public uint SccMaxAllocCount { get; set; }

	public uint VertexHashPrimaryPoolCap { get; set; }

	public uint VertexHashSecondaryPoolCap { get; set; }

	public uint VertexHashAvgAllocCount { get; set; }

	public uint VertexHashMaxAllocCount { get; set; }

	public override string EventName => "sqlserver.deadlock_monitor_mem_stats";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PeakMemUtil = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			VertexPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			VertexSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			VertexAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			VertexMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			EdgePrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			EdgeSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			EdgeAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			EdgeMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			SccPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			SccSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			SccAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			SccMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			VertexHashPrimaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			VertexHashSecondaryPoolCap = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			VertexHashAvgAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			VertexHashMaxAllocCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
