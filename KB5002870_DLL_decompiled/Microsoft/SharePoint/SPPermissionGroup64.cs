using System;

namespace Microsoft.SharePoint;

[Flags]
public enum SPPermissionGroup64 : ulong
{
	None = 0uL,
	Guest = 0x3008011000uL,
	RestrictedReader = 0x1003008031001uL,
	Reader = 0xB008431061uL,
	Contributor = 0x1B03C4312EFuL,
	Reviewer = 0xB008435061uL,
	Editor = 0x1B03C431AEFuL,
	WebDesigner = 0x1B03C5F1BFFuL,
	Administrator = 0x7FFFFFFFFFFFFFFFuL,
	All = 0x7FFFFFFFFFFFFFFFuL,
	ValidPermissions = 0x400001E0FFFF3BFFuL
}
