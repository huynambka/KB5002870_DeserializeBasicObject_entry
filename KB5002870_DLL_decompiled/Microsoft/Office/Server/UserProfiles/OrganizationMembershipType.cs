using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
[Obsolete("This enum is no longer supported.")]
public enum OrganizationMembershipType
{
	Leader = 2,
	Member = 1
}
