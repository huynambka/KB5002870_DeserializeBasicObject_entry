using System;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Flags]
internal enum DocumentMode : byte
{
	Initialize = 0,
	HostRestricted = 1,
	Startup = 2,
	InSubmit = 4,
	BLLoading = 8,
	VersionUpgrade = 0x10,
	OnLoadEvent = 0x20
}
