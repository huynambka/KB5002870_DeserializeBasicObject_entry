using System;

namespace Microsoft.SharePoint.Utilities;

[Flags]
public enum AuthenticationRestrictions
{
	AllUsers = 0xFFFF,
	AuthenticatedUsersOnly = 1,
	AnonymousUsersOnly = 2
}
