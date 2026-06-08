using System;

namespace Microsoft.SharePoint;

[Flags]
public enum SPPermissionGroup
{
	None = 0,
	Guest = 0x8010000,
	Reader = 0x8430001,
	Contributor = 0x3D43020F,
	Editor = 0x3D430A0F,
	WebDesigner = 0x3D5F0B0F,
	Administrator = -1,
	All = -1,
	ValidPermissions = 0x7FFF6F0F
}
