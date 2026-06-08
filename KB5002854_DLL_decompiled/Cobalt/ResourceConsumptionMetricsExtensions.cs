using Cobalt.AllMetrics;

namespace Cobalt;

public static class ResourceConsumptionMetricsExtensions
{
	public static void SetFromMonitor(this ResourceConsumptionMetrics metrics, ResourceMonitor monitor)
	{
		metrics.WallClockTimeInNanosec = monitor.WallClockTimeInNanosec;
		metrics.CpuTimeInNanosec = monitor.CpuTimeInNanosec;
		metrics.ManagedBytes = monitor.ManagedBytes;
		metrics.ManagedLohBytes = monitor.ManagedLohBytes;
		metrics.NativeBytes = monitor.NativeBytes;
		metrics.TempBytesInMemory = monitor.TempBytesInMemory;
		metrics.TempBytesOnDisk = monitor.TempBytesOnDisk;
		metrics.TempFileCount = monitor.TempFileCount;
		metrics.SqlBlobReads = monitor.SqlBlobReads;
		metrics.SqlBlobWrites = monitor.SqlBlobWrites;
		metrics.AbsBlobReads = monitor.AbsBlobReads;
		metrics.AbsBlobWrites = monitor.AbsBlobWrites;
	}

	public static void SetFromCopy(this ResourceConsumptionMetrics metrics, ResourceConsumptionMetrics source)
	{
		metrics.WallClockTimeInNanosec = source.WallClockTimeInNanosec;
		metrics.CpuTimeInNanosec = source.CpuTimeInNanosec;
		metrics.ManagedBytes = source.ManagedBytes;
		metrics.ManagedLohBytes = source.ManagedLohBytes;
		metrics.NativeBytes = source.NativeBytes;
		metrics.TempBytesInMemory = source.TempBytesInMemory;
		metrics.TempBytesOnDisk = source.TempBytesOnDisk;
		metrics.TempFileCount = source.TempFileCount;
		metrics.SqlBlobReads = source.SqlBlobReads;
		metrics.SqlBlobWrites = source.SqlBlobWrites;
		metrics.AbsBlobReads = source.AbsBlobReads;
		metrics.AbsBlobWrites = source.AbsBlobWrites;
	}

	public static void SubtractWithOverflowProtection(this ResourceConsumptionMetrics metrics, ResourceConsumptionMetrics source)
	{
		if (source != null)
		{
			metrics.WallClockTimeInNanosec = OverflowSubtract(metrics.WallClockTimeInNanosec, source.WallClockTimeInNanosec);
			metrics.CpuTimeInNanosec = OverflowSubtract(metrics.CpuTimeInNanosec, source.CpuTimeInNanosec);
			metrics.ManagedBytes = OverflowSubtract(metrics.ManagedBytes, source.ManagedBytes);
			metrics.ManagedLohBytes = OverflowSubtract(metrics.ManagedLohBytes, source.ManagedLohBytes);
			metrics.NativeBytes = OverflowSubtract(metrics.NativeBytes, source.NativeBytes);
			metrics.TempBytesInMemory = OverflowSubtract(metrics.TempBytesInMemory, source.TempBytesInMemory);
			metrics.TempBytesOnDisk = OverflowSubtract(metrics.TempBytesOnDisk, source.TempBytesOnDisk);
			metrics.TempFileCount = OverflowSubtract(metrics.TempFileCount, source.TempFileCount);
			metrics.SqlBlobReads = OverflowSubtract(metrics.SqlBlobReads, source.SqlBlobReads);
			metrics.SqlBlobWrites = OverflowSubtract(metrics.SqlBlobWrites, source.SqlBlobWrites);
			metrics.AbsBlobReads = OverflowSubtract(metrics.AbsBlobReads, source.AbsBlobReads);
			metrics.AbsBlobWrites = OverflowSubtract(metrics.AbsBlobWrites, source.AbsBlobWrites);
		}
	}

	public static ulong OverflowSubtract(ulong a, ulong b)
	{
		if (a > b)
		{
			return checked(a - b);
		}
		return 0uL;
	}

	public static ulong WallClockTimeInMsec(this ResourceConsumptionMetrics metrics)
	{
		return metrics.WallClockTimeInNanosec / 1000000;
	}

	public static void SetWallClockTimeInMsec(this ResourceConsumptionMetrics metrics, ulong msec)
	{
		metrics.WallClockTimeInNanosec = checked(msec * 1000000);
	}

	public static ulong CpuTimeInMsec(this ResourceConsumptionMetrics metrics)
	{
		return metrics.CpuTimeInNanosec / 1000000;
	}

	public static void SetCpuTimeInMsec(this ResourceConsumptionMetrics metrics, ulong msec)
	{
		metrics.CpuTimeInNanosec = checked(msec * 1000000);
	}

	public static ulong GetResourceConsumption(this ResourceConsumptionMetrics metrics, ResourceConsumptionType resourceConsumptionType)
	{
		return resourceConsumptionType switch
		{
			ResourceConsumptionType.WallClockNanosec => metrics.WallClockTimeInNanosec, 
			ResourceConsumptionType.WallClockMsec => metrics.WallClockTimeInMsec(), 
			ResourceConsumptionType.ManagedBytes => metrics.ManagedBytes, 
			ResourceConsumptionType.ManagedLohBytes => metrics.ManagedLohBytes, 
			ResourceConsumptionType.NativeBytes => metrics.NativeBytes, 
			ResourceConsumptionType.TempBytesInMemory => metrics.TempBytesInMemory, 
			ResourceConsumptionType.TempBytesOnDisk => metrics.TempBytesOnDisk, 
			ResourceConsumptionType.TempFileCount => metrics.TempFileCount, 
			ResourceConsumptionType.SqlBlobReads => metrics.SqlBlobReads, 
			ResourceConsumptionType.SqlBlobWrites => metrics.SqlBlobWrites, 
			ResourceConsumptionType.AbsBlobReads => metrics.AbsBlobReads, 
			ResourceConsumptionType.AbsBlobWrites => metrics.AbsBlobWrites, 
			_ => throw new MissingCodeException(), 
		};
	}
}
