using System;

namespace Microsoft.Office.Server.UserProfiles;

[Flags]
internal enum MemberGroupFlag : long
{
	APP_BASIC = 0x10L,
	APP_QUERY = 0x20L,
	GLOBAL_SCOPE = 2L,
	LOCAL_SCOPE = 4L,
	SECURITY_GROUP = 0x80000000L,
	SYSTEM_CREATED = 1L,
	UNIVERSAL_SCOPE = 8L
}
