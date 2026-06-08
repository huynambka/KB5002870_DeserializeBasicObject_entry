using System;

namespace Microsoft.SharePoint.IdentityModel;

[Flags]
internal enum SPSecurityTokenCacheLookupOptions
{
	None = 0,
	DoNotLogExpiredItemAsMonitorable = 1
}
