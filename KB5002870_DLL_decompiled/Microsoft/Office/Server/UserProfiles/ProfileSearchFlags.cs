using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
public enum ProfileSearchFlags
{
	MemberGroup = 4,
	[Obsolete("This enum value is no longer supported.")]
	Organization = 2,
	User = 1
}
