namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDumpOptions
{
	CriticalCloudDbDump = 4096,
	CriticalClrDump = 1024,
	ExternalDebugger = 16,
	Frames = 2,
	LocalDumpOnly = 2048,
	MiniDumpAllThreads = 128,
	Modules = 4,
	Registers = 8,
	ShortStack = 1,
	SkipOwnEC = 64,
	SkipPssDump = 512,
	UserInitiatedDump = 256,
	WatsonReporting = 32
}
