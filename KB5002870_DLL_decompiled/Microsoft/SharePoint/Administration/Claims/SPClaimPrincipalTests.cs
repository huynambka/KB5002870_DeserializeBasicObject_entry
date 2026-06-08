using System;

namespace Microsoft.SharePoint.Administration.Claims;

[Flags]
public enum SPClaimPrincipalTests
{
	None = 0,
	ClaimsPrincipal = 1,
	ClaimsIdentity = 2,
	ClaimsIdentityCount = 5
}
