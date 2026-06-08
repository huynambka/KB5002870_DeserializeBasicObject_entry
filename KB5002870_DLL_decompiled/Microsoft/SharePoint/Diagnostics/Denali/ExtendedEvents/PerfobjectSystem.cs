using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PerfobjectSystem : SqlDenaliExtendedEvent
{
	public ulong PercentRegistryQuotaInUse { get; set; }

	public ulong AlignmentFixupsPerSecond { get; set; }

	public ulong ContextSwitchesPerSecond { get; set; }

	public ulong ExceptionDispatchesPerSecond { get; set; }

	public ulong FileControlBytesPerSecond { get; set; }

	public ulong FileControlOperationsPerSecond { get; set; }

	public ulong FileDataOperationsPerSecond { get; set; }

	public ulong FileReadBytesPerSecond { get; set; }

	public ulong FileReadOperationsPerSecond { get; set; }

	public ulong FileWriteBytesPerSecond { get; set; }

	public ulong FileWriteOperationsPerSecond { get; set; }

	public ulong FloatingEmulationsPerSecond { get; set; }

	public ulong Processes { get; set; }

	public ulong ProcessorQueueLength { get; set; }

	public ulong SystemCallsPerSecond { get; set; }

	public ulong SystemUpTime { get; set; }

	public ulong Threads { get; set; }

	public override string EventName => "sqlserver.perfobject_system";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PercentRegistryQuotaInUse = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AlignmentFixupsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ContextSwitchesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ExceptionDispatchesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FileControlBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FileControlOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			FileDataOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			FileReadBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			FileReadOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			FileWriteBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			FileWriteOperationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			FloatingEmulationsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			Processes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			ProcessorQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			SystemCallsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			SystemUpTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			Threads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
