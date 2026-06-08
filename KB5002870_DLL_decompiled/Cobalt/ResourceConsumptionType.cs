namespace Cobalt;

public enum ResourceConsumptionType
{
	WallClockNanosec,
	WallClockMsec,
	ManagedBytes,
	ManagedLohBytes,
	NativeBytes,
	TempBytesInMemory,
	TempBytesOnDisk,
	TempFileCount,
	SqlBlobReads,
	SqlBlobWrites,
	AbsBlobReads,
	AbsBlobWrites
}
