using System;

namespace Microsoft.SharePoint.IdentityModel;

[Flags]
internal enum SPAuthenticationPolicyImplemented : long
{
	NoPolicyImplemented = 0L,
	TrustedNetworkPolicyImplemented = 1L,
	UnmanagedDevicesPolicyImplemented = 2L
}
