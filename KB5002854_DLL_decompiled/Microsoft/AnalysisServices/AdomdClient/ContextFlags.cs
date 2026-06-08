using System;

namespace Microsoft.AnalysisServices.AdomdClient;

[Flags]
internal enum ContextFlags
{
	Delegate = 1,
	MutualAuth = 2,
	ReplayDetect = 4,
	SequenceDetect = 8,
	Confidentiality = 0x10,
	UseSuppliedCreds = 0x80,
	AllocateMemory = 0x100,
	Connection = 0x800,
	Stream = 0x8000,
	Integrity = 0x10000,
	Identify = 0x20000,
	NoIntegrity = 0x800000
}
