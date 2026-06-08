using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PerfobjectProcessor : SqlDenaliExtendedEvent
{
	public ulong PercentC1Time { get; set; }

	public ulong PercentC2Time { get; set; }

	public ulong PercentC3Time { get; set; }

	public ulong PercentDpcTime { get; set; }

	public ulong PercentIdleTime { get; set; }

	public ulong PercentInterruptTime { get; set; }

	public ulong PercentMaximumFrequency { get; set; }

	public ulong PercentPriorityTime { get; set; }

	public ulong PercentPrivilegedTime { get; set; }

	public ulong PercentProcessorTime { get; set; }

	public ulong PercentUserTime { get; set; }

	public ulong C1TransitionsPerSecond { get; set; }

	public ulong C2TransitionsPerSecond { get; set; }

	public ulong C3TransitionsPerSecond { get; set; }

	public ulong DpcRate { get; set; }

	public ulong DpcsQueuedPerSecond { get; set; }

	public ulong InterruptsPerSecond { get; set; }

	public ulong ParkingStatus { get; set; }

	public ulong ProcessorFrequency { get; set; }

	public ulong ProcessorStateFlags { get; set; }

	public string InstanceName { get; set; }

	public override string EventName => "sqlserver.perfobject_processor";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PercentC1Time = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PercentC2Time = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PercentC3Time = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PercentDpcTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PercentIdleTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PercentInterruptTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PercentMaximumFrequency = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			PercentPriorityTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			PercentPrivilegedTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			PercentProcessorTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			PercentUserTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			C1TransitionsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			C2TransitionsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			C3TransitionsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			DpcRate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			DpcsQueuedPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			InterruptsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			ParkingStatus = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			ProcessorFrequency = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			ProcessorStateFlags = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			InstanceName = value;
			break;
		}
	}
}
