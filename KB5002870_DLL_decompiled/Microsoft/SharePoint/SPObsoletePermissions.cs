using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPObsoletePermissions : ulong
{
	ManageListPermissions = 0x400uL,
	CreatePersonalGroups = 0x1000000uL,
	ViewAuditLog = 0x100000000uL
}
