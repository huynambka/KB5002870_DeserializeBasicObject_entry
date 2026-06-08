using System;

namespace Microsoft.SharePoint.Administration.Claims;

[Flags]
public enum SPClaimIdentityTests
{
	None = 0,
	ClaimsIdentity = 1,
	ClaimsCount = 3,
	BootstrapToken = 5,
	LocallyIssued = 0xB
}
