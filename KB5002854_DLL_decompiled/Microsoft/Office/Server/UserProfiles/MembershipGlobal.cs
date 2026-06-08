using System.Collections;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class MembershipGlobal
{
	internal const string Default_MailNickName = "(null)";

	internal const string Default_Url = "mailto:";

	internal const int MaxLength_DataSource = 400;

	internal const int MaxLength_Description = 1500;

	internal const int MaxLength_DisplayName = 250;

	internal const int MaxLength_MailNickName = 250;

	internal const int MaxLength_NTName = 400;

	internal const int MaxLength_SourceReference = 2048;

	internal const int MaxLength_Url = 2048;

	internal const string SP_DeleteGroup = "membership_deleteGroup";

	internal const string SP_EnumerateGroups = "membership_enumerateGroups";

	internal const string SP_GetGroupById = "membership_getGroupById";

	internal const string SP_GetGroupBySourceAndSourceReference = "membership_getGroupBySourceAndSourceReference";

	internal const string SP_GetGroupCount = "membership_getGroupCount";

	internal const string SP_GetGroupImmediateMemberships = "membership_getGroupImmediateMemberships";

	internal const string SP_GetGroupMembers = "ImportExport_GetGroupMembers";

	internal const string SP_GetGroupMemberships = "membership_getGroupMemberships";

	internal const string SP_GetMembershipsPaged = "membership_getGroupMembershipsPaged";

	internal const string SP_GetRelatedGroups = "membership_getRelatedGroups";

	internal const string SP_UpdateGroup = "membership_updateGroup";

	internal static void ValidateArgument(string argument, string val)
	{
	}

	internal static string ValidatedString(string input, int maxLength, bool isRequired)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ValidateCanPersonalize(UserProfile userProfile)
	{
	}

	internal static void ValidateIsSelfOrAdmin(UserProfile userProfile)
	{
	}

	internal static void ValidateIsAdmin(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
	}

	internal static void ValidateIsSelfOrAdminForWrite(UserProfile userProfile)
	{
	}

	internal static void ValidateIsSelfOrAdminForRead(UserProfile userProfile)
	{
	}

	internal static string GetSafeStringFromImport(Hashtable properties, string propName, string defaultValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static long GetSafeInt64FromImport(Hashtable properties, string propName, long defaultValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSafeBinaryFromImport(Hashtable properties, string propName, byte[] defaultValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static object SafeGetValueFromImport(Hashtable properties, string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetDisplayNameFromSourceReference(string sourceReference)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetUrlFromMail(string mail)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
