using System;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.Audience;

internal class AudienceGlobal
{
	internal static string ACCOUNTNAME;

	internal static string ADPROPERTY_CLASSSCHEMA_GROUP;

	internal static string ADPROPERTY_CLASSSCHEMA_USER;

	internal static string ADPROPERTY_MEMBER;

	internal static string ADPROPERTY_SID;

	internal static string AUDIENCEGUID_EVERYONE;

	internal static string AUDIENCENAME_EVERYONE;

	internal const string AudienceTypeSeparator = ";;";

	internal static string Audience_Resolve;

	internal static string Audience_Search;

	internal static string Audience_SearchAudienceAndDL;

	internal static string BELONGSTODL_OPERATOR;

	internal static string CONTAINS_OPERATOR;

	internal static string DATATYPENAME_HTML;

	internal static int DEFAULT_MAXTIMEOUT_THRESHOLD;

	internal static string DL;

	internal static string DLEVERYONEUNDER_DATATYPE;

	internal const string DLSeparator = "\n";

	internal static string EVERYONEUNDER;

	internal static string EVERYONEUNDER_OPERATOR;

	internal static string GROUPOPERATOR_AND_DISPLAY;

	internal static string GROUPOPERATOR_OR_DISPLAY;

	internal const char GlobalAudienceSeparator = ',';

	internal static string MANAGER;

	internal static int MAX_AUDIENCEDESCRIPTIONLEN;

	internal static int MAX_AUDIENCENAMELEN;

	internal static int MAX_AUDIENCERULECOMPONENTS;

	internal static int MAX_AUDIENCERULENESTLEVELS;

	internal static int MAX_NVARCHAR_LENGTH;

	internal static int MAX_OWNERACCOUNTNAMELEN;

	internal static string ORGLE_AddRemoveOrgleName;

	internal static string ORGLE_GetEveryoneString;

	internal static string ORGLE_GetOrgleDetail;

	internal static string ORGLE_GetOrgleList;

	internal static string ORGLE_GetOrgleMembers;

	internal static string ORGLE_GetOrgleNamesFromIDs;

	internal static string ORGLE_GetOrgleOperatorList;

	internal static string ORGLE_GetOrgleRules;

	internal static string ORGLE_GetOverallStats;

	internal static string ORGLE_GetUserOrgleList;

	internal static string ORGLE_MemberOfAudience;

	internal static string ORGLE_MemberOfAudienceByName;

	internal static string ORGLE_RemoveOrgle;

	internal static string ORGLE_UpdateOrgleName;

	internal static string ORGLE_UpdateOrgleRules;

	internal static string PROPERTYNAME_ADGUID;

	internal static string PROPERTYNAME_DIRECTREPORTS;

	internal static string PROPERTYNAME_QUICKLINKS;

	internal static string PROPERTYNAME_SID;

	internal static string PROPERTYNAME_USERPROFILE_GUID;

	internal static DateTime SQLMaxDateTime;

	internal static DateTime SQLMinDateTime;

	internal const char SharePointGroupSeparator = ',';

	internal const string targetFieldId = "61cbb965-1e04-4273-b658-eedaa662f48d";

	internal const string targetFieldInternalName = "TargetTo";

	internal const string targetFieldType = "TargetTo";

	internal static string GetCollation(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void CanAccess(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
	}

	public static string TrimSpace(string InputString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string VerifyAudienceName(string AudienceName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string VerifyAudienceDescription(string AudienceDescription)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string VerifyOwnerAccountName(string OwnerAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
