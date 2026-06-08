using System;

namespace Microsoft.SharePoint.Client;

[Flags]
public enum ResourceRight
{
	Default = 0,
	None = 1,
	SignInAnonymousUserOrDefault = 2,
	AllowCrossTenantCall = 4,
	DefaultExceptAnonymous = 8
}
