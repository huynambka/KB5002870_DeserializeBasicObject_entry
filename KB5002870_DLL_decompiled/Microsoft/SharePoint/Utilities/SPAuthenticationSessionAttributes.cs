using System;

namespace Microsoft.SharePoint.Utilities;

[Flags]
internal enum SPAuthenticationSessionAttributes : long
{
	None = 0L,
	IsPersistent = 1L,
	IsBrowser = 2L,
	IsSmartClient = 4L,
	IsWebDavClient = 8L,
	IsFileDomainClient = 0x10L,
	IsDomainJoinedDevice = 0x20L,
	IsMultiFactorAuth = 0x40L,
	IsCompliantDevice = 0x80L,
	IsAnonymousGuest = 0x100L,
	IsDeviceStateEvaluated = 0x200L,
	IsTimeOfAccessUser = 0x400L,
	IsDirectoryGuestUser = 0x800L
}
