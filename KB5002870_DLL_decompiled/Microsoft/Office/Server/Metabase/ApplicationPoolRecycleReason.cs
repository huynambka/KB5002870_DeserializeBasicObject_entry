using System;

namespace Microsoft.Office.Server.Metabase;

[Flags]
internal enum ApplicationPoolRecycleReason
{
	Any = 0xFF,
	Time = 1,
	Requests = 2,
	Schedule = 4,
	Memory = 8,
	IsapiUnhealthy = 0x10,
	OnDemand = 0x20,
	ConfigChange = 0x40,
	PrivateMemory = 0x80
}
