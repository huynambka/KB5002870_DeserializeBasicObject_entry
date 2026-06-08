using System;

namespace Microsoft.Office.Access.Services;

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
	RequiresReadyWorkbook = 0x100,
	AllowRetryFailover = 0x200
}
