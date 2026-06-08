namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverKeywordMap
{
	Broker = 1,
	Server = 2,
	Database = 4,
	Cursor = 8,
	Transactions = 0x10,
	Io = 0x20,
	Lock = 0x40,
	Execution = 0x80,
	Latch = 0x100,
	Exception = 0x200,
	Clr = 0x400,
	Errors = 0x800,
	Memory = 0x1000,
	AccessMethods = 0x2000,
	ChangeTracking = 0x4000,
	DeadlockMonitor = 0x8000,
	CdcLogscan = 0x10000,
	Replication = 0x20000
}
