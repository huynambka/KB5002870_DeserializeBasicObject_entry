using System;

namespace Microsoft.SharePoint.Administration.AccessControl;

[Flags]
public enum SPAppUserRights : ulong
{
	None = 0uL,
	TenantAdmin = 1uL
}
