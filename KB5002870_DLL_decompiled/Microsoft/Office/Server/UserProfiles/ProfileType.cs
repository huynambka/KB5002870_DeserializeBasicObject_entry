using System;

namespace Microsoft.Office.Server.UserProfiles;

public enum ProfileType
{
	Group = 3,
	[Obsolete("This enum value is no longer supported.")]
	Organization = 2,
	User = 1
}
