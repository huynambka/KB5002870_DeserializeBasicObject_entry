namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal enum MemberGroupFlag : long
{
	APP_BASIC = 16L,
	APP_QUERY = 32L,
	GLOBAL_SCOPE = 2L,
	LOCAL_SCOPE = 4L,
	SECURITY_GROUP = 2147483648L,
	SYSTEM_CREATED = 1L,
	UNIVERSAL_SCOPE = 8L
}
