using System;

namespace Microsoft.SharePoint.IdentityModel;

[Flags]
internal enum SPSecurityTokenCacheOptions
{
	None = 0,
	EnableHttpContextCache = 1
}
