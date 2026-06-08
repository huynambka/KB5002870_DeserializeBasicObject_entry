using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ResourceMonitorRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public uint MemoryUtilizationPct { get; set; }

	public ulong TotalPhysicalMemoryKb { get; set; }

	public ulong AvailablePhysicalMemoryKb { get; set; }

	public ulong TotalPageFileKb { get; set; }

	public ulong AvailablePageFileKb { get; set; }

	public ulong TotalVirtualAddressSpaceKb { get; set; }

	public ulong AvailableVirtualAddressSpaceKb { get; set; }

	public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

	public int MemoryNodeId { get; set; }

	public ulong TargetKb { get; set; }

	public ulong ReservedKb { get; set; }

	public ulong CommittedKb { get; set; }

	public ulong SharedCommittedKb { get; set; }

	public ulong AweKb { get; set; }

	public ulong PagesKb { get; set; }

	public SqlosResourceMonitorNotification Notification { get; set; }

	public uint ProcessIndicators { get; set; }

	public uint SystemIndicators { get; set; }

	public uint NodeId { get; set; }

	public SqlosMemUtilizationEffectState ApplyLowPm { get; set; }

	public SqlosMemUtilizationEffectState ApplyHighPm { get; set; }

	public SqlosMemUtilizationEffectState RevertHighPm { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.resource_monitor_ring_buffer_recorded";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MemoryUtilizationPct = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TotalPhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			AvailablePhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TotalPageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			AvailablePageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TotalVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			AvailableVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			AvailableExtendedVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			MemoryNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			TargetKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ReservedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			CommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			SharedCommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			AweKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			PagesKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			Notification = (SqlosResourceMonitorNotification)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			ProcessIndicators = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			SystemIndicators = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			ApplyLowPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 22:
			ApplyHighPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 23:
			RevertHighPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 24:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
