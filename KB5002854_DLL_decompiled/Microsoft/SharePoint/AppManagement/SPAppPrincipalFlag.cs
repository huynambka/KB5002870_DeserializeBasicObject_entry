using System;

namespace Microsoft.SharePoint.AppManagement;

[Flags]
internal enum SPAppPrincipalFlag
{
	None = 0,
	Killed = 1,
	SiteOnly = 2,
	AllowAppOnlyPolicy = 4,
	Deleted = 8,
	AutoDeployed = 0x10,
	IsInternalDirectoryOnlyApp = 0x20,
	LinkedToDevTenant = 0x40
}
