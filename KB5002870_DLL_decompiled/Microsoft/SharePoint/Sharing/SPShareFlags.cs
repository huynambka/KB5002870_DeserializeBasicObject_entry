using System;

namespace Microsoft.SharePoint.Sharing;

[Flags]
internal enum SPShareFlags : ulong
{
	NoGroupLifecyleManagement = 1uL,
	LinkGrantsShareMembership = 2uL,
	AllowAnonymous = 4uL,
	AllowExternalUsers = 8uL,
	RestrictShareMembership = 0x10uL,
	RedirectToModernPreviewer = 0x400uL,
	NoACLPropagation = 0x800uL
}
