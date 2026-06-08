using System;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
[Flags]
internal enum WebMethodBehaviorType
{
	None = 0,
	LocksSession = 1,
	RequiresWritePermission = 2,
	ForcesOpenSession = 8,
	DoesNotCreateRequest = 0x10,
	ClosesSession = 0x20,
	DoesNotRequireInMemorySessionSite = 0x40,
	DoesNotRequireInMemorySession = 0x80,
	RequiresReadyWorkbook = 0x100
}
