using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PerfobjectLogicaldisk : SqlDenaliExtendedEvent
{
	public ulong PercentDiskReadTime { get; set; }

	public ulong PercentDiskTime { get; set; }

	public ulong PercentDiskWriteTime { get; set; }

	public ulong PercentFreeSpace { get; set; }

	public ulong PercentIdleTime { get; set; }

	public ulong AverageDiskBytesPerRead { get; set; }

	public ulong AverageDiskBytesPerTransfer { get; set; }

	public ulong AverageDiskBytesPerWrite { get; set; }

	public ulong AverageDiskQueueLength { get; set; }

	public ulong AverageDiskReadQueueLength { get; set; }

	public ulong AverageDiskSecondsPerRead { get; set; }

	public ulong AverageDiskSecondsPerTransfer { get; set; }

	public ulong AverageDiskSecondsPerWrite { get; set; }

	public ulong AverageDiskWriteQueueLength { get; set; }

	public ulong CurrentDiskQueueLength { get; set; }

	public ulong DiskBytesPerSecond { get; set; }

	public ulong DiskReadBytesPerSecond { get; set; }

	public ulong DiskReadsPerSecond { get; set; }

	public ulong DiskTransfersPerSecond { get; set; }

	public ulong DiskWriteBytesPerSecond { get; set; }

	public ulong DiskWritesPerSecond { get; set; }

	public ulong FreeMegabytes { get; set; }

	public ulong SplitIoPerSecond { get; set; }

	public string InstanceName { get; set; }

	public override string EventName => "sqlserver.perfobject_logicaldisk";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PercentDiskReadTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PercentDiskTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PercentDiskWriteTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PercentFreeSpace = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PercentIdleTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			AverageDiskBytesPerRead = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			AverageDiskBytesPerTransfer = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			AverageDiskBytesPerWrite = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			AverageDiskQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			AverageDiskReadQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			AverageDiskSecondsPerRead = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			AverageDiskSecondsPerTransfer = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			AverageDiskSecondsPerWrite = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			AverageDiskWriteQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			CurrentDiskQueueLength = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			DiskBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			DiskReadBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			DiskReadsPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			DiskTransfersPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			DiskWriteBytesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			DiskWritesPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			FreeMegabytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 22:
			SplitIoPerSecond = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 23:
			InstanceName = value;
			break;
		}
	}
}
