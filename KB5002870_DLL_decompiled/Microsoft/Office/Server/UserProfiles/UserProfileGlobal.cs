using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Globalization;
using System.Net.Mail;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

internal class UserProfileGlobal
{
	internal const string ADMIN_ListPartitionedTables = "proc_Admin_ListPartitionedTables";

	internal const string ASPXFILENAME_FollowedTags = "followedtags.aspx";

	internal const string ASPXFILENAME_MySite = "MySite.aspx";

	internal const string ASPXFILENAME_Thoughts = "thoughts.aspx";

	internal const string CS_PEOPLE_DL_IMPORT = "PEOPLE_DL_IMPORT";

	internal const string CS_PEOPLE_IMPORT = "PEOPLE_IMPORT";

	internal const char EDITOR_MULTIVALUE_SEPARATOR = ';';

	internal const string IMPORTEXPORT_GetNonimportedObjects = "ImportExport_GetNonimportedObjects";

	internal const string IMPORTEXPORT_PurgeNonimportedObjects = "ImportExport_PurgeNonimportedObjects";

	internal const string IMPORTEXPORT_PurgeNonimportedObjects_fltUserProfileUPNRenaming = "ImportExport_PurgeNonimportedObjects_fltUserProfileUPNRenaming";

	internal const string IMPORT_GetImportMembers = "Import_GetImportMembers";

	internal const string IMPORT_PostImportMembers = "Import_PostImportMembers";

	internal const string IMPORT_PostImportUserProperties = "Import_PostImportUserProperties";

	internal const string IMPORT_UpdateImportMembers = "Import_UpdateImportMembers";

	internal const string MYSITE_MYDOCUMENTS_LISTID = "c_MySiteMyDocumentsListId";

	internal const string MYSITE_PERSONALDOCUMENTS_LISTID = "c_MySitePersonalDocumentsListId";

	internal const string OWNER_GroupKey = "vti_associateownergroup";

	internal const string PRIVACY_DeletePolicy = "privacy_deletePolicy";

	internal const string PRIVACY_GetAllPolicy = "privacy_getAllPolicy";

	internal const string PRIVACY_GetFeaturePolicy = "privacy_getFeaturePolicy";

	internal const string PRIVACY_UpdatePolicy = "privacy_updatePolicy";

	internal const string PROFILEIMAGE_SUFFIX_LARGE = "_LThumb";

	internal const string PROFILEIMAGE_SUFFIX_MEDIUM = "_MThumb";

	internal const string PROFILEIMAGE_SUFFIX_SMALL = "_SThumb";

	internal const string PROFILE_ADImportAddDCConstantPropertyMapping = "profile_ADImportAddDCConstantPropertyMapping";

	internal const string PROFILE_ADImportAddDCMapping = "profile_ADImportAddDCMapping";

	internal const string PROFILE_ADImportAddDCPropertyMapping = "profile_ADImportAddDCPropertyMapping";

	internal const string PROFILE_ADImportAddFailedItems = "profile_ADImportAddFailedItems";

	internal const string PROFILE_ADImportAddFailedItemsDetails = "profile_ADImportAddFailedItemsDetails";

	internal const string PROFILE_ADImportAddProfileExportItems = "profile_ADImportAddProfileExportItems";

	internal const string PROFILE_ADImportGetConstantPropertyMappingForDC = "profile_ADImportGetConstantPropertyMappingForDC";

	internal const string PROFILE_ADImportGetCurrentRunFailedItems = "profile_ADImportGetCurrentRunFailedItems";

	internal const string PROFILE_ADImportGetDCFromPartitionID = "profile_ADImportGetDCFromPartitionID";

	internal const string PROFILE_ADImportGetDCFromPartitionID_fltUserProfileUPNRenaming = "profile_ADImportGetDCFromPartitionID_fltUserProfileUPNRenaming";

	internal const string PROFILE_ADImportGetDCMapping = "profile_ADImportGetDCMapping";

	internal const string PROFILE_ADImportGetDCMappingByStartTime = "profile_ADImportGetDCMappingByStartTime";

	internal const string PROFILE_ADImportGetFailedItems = "profile_ADImportGetFailedItems";

	internal const string PROFILE_ADImportGetProfileExportItems = "profile_ADImportGetProfileExportItems";

	internal const string PROFILE_ADImportGetProfileStatistics = "profile_ADImportGetProfileStatistics";

	internal const string PROFILE_ADImportGetPropertyMappingForDC = "profile_ADImportGetPropertyMappingForDC";

	internal const string PROFILE_ADImportRemoveAllFailedItems = "profile_ADImportRemoveAllFailedItems";

	internal const string PROFILE_ADImportRemoveConstantPropertyMapping = "profile_ADImportRemoveConstantPropertyMapping";

	internal const string PROFILE_ADImportRemoveDCMapping = "profile_ADImportRemoveDCMapping";

	internal const string PROFILE_ADImportRemoveDCMappingProperty = "profile_ADImportRemoveDCMappingProperty";

	internal const string PROFILE_ADImportRemoveFailedItems = "profile_ADImportRemoveFailedItems";

	internal const string PROFILE_ADImportRemoveProfileExportItems = "profile_ADImportRemoveProfileExportItems";

	internal const string PROFILE_ADImportRemovePropertyMapping = "profile_ADImportRemovePropertyMapping";

	internal const string PROFILE_ADImportResetDCMappingSyncCookie = "profile_ADImportResetDCMappingSyncCookie";

	internal const string PROFILE_ADImportUpdateDCMappingCredentials = "profile_ADImportUpdateDCMappingCredentials";

	internal const string PROFILE_ADImportUpdateDCMappingEndTime = "profile_ADImportUpdateDCMappingEndTime";

	internal const string PROFILE_ADImportUpdateDCMappingExtendedProperties = "profile_ADImportUpdateDCMappingExtendedProperties";

	internal const string PROFILE_ADImportUpdateDCMappingStartTime = "profile_ADImportUpdateDCMappingStartTime";

	internal const string PROFILE_ADImportUpdateDCMappingSyncCookie = "profile_ADImportUpdateDCMappingSyncCookie";

	internal const string PROFILE_AddLeader = "profile_AddLeader";

	internal const string PROFILE_AddUserProfileEvents = "profile_AddUserProfileEvent";

	internal const string PROFILE_AddUserToOrganization = "profile_AddUserToOrganization";

	internal const string PROFILE_ClaimsMigrateMemberGroup = "profile_ClaimsMigrateMemberGroup";

	internal const string PROFILE_ClaimsMigrateUserProfile = "profile_ClaimsMigrateUserProfile";

	internal const string PROFILE_CleanupDNLookupTable = "profile_CleanupDNLookupTable";

	internal const string PROFILE_DeleteMultipleSuggestions = "profile_suggestions_deletemultiple";

	internal const string PROFILE_DeleteSuggestion = "profile_suggestions_delete";

	internal const string PROFILE_DeleteUserEvents = "profile_DeleteUserEvents";

	internal const string PROFILE_DirectReports = "profile_GetUserReportToData";

	internal const string PROFILE_EnumerateDNs = "profile_EnumDNs";

	internal const string PROFILE_EnumerateProfileChanges = "profile_EnumProfileChanges";

	internal const string PROFILE_EnumerateProfiles = "profile_EnumProfiles";

	internal const string PROFILE_EnumerateUsers = "profile_EnumUsers";

	internal const string PROFILE_EnumerateUsersForBDCImport = "profile_EnumerateUsersForBDCImport";

	internal const string PROFILE_EnumerateUsers_Full = "profile_EnumUsers_Full";

	internal const string PROFILE_ExtendedReports = "profile_GetExtendedReportsForUser";

	internal const string PROFILE_GenerateAnniversaryEvents = "profile_GenerateAnniversaryEvents";

	internal const string PROFILE_GetAccountFormat = "profile_GetUserFormat";

	internal const string PROFILE_GetAudienceStatistics = "profile_Admin_GetAudienceStatistics";

	internal const string PROFILE_GetColleagueEvents = "profile_GetUserColleagueEvents";

	internal const string PROFILE_GetCommonManager = "profile_GetCommonManager";

	internal const string PROFILE_GetCurrentChangeToken = "profile_GetCurrentChangeToken";

	internal const string PROFILE_GetDNFromAccountName = "profile_GetDNFromAccountName";

	internal const string PROFILE_GetImmediateMembers = "profile_GetOrganizationMemberships";

	internal const string PROFILE_GetInterestedUsers = "profile_GetInterestedUsers";

	internal const string PROFILE_GetLeaders = "profile_GetLeaders";

	internal const string PROFILE_GetListSync = "profile_GetSharedListSync";

	internal const string PROFILE_GetMultiloginAccounts = "profile_GetMultiloginAccounts";

	internal const string PROFILE_GetMyOrganizations = "profile_GetOrganizationMembershipForUser";

	internal const string PROFILE_GetOrCreateUser = "profile_GetOrCreateUser";

	internal const string PROFILE_GetOrgProfileCount = "profile_GetOrganizationProfileCount";

	internal const string PROFILE_GetOrganizationData = "profile_GetOrganizationData";

	internal const string PROFILE_GetOrganizationEvents = "profile_GetOrganizationEvents";

	internal const string PROFILE_GetOrganizationMembersCount = "profile_OrganizationMembersCount";

	internal const string PROFILE_GetOrganizationMembershipsForUsers = "proc_GetOrganizationMembershipsForUsers";

	internal const string PROFILE_GetOrganizationalInfo = "profile_GetOrganizationalInfo";

	internal const string PROFILE_GetPersonalSiteInfo = "profile_GetPersonalSiteInfo";

	internal const string PROFILE_GetProfileCount = "profile_GetProfileCount";

	internal const string PROFILE_GetProfileStatistics = "profile_Admin_GetProfileStatistics";

	internal const string PROFILE_GetSuggestions = "profile_Suggestions_Get";

	internal const string PROFILE_GetUserData = "profile_GetUserProfileData";

	internal const string PROFILE_GetUserEvents = "profile_GetUserEvents";

	internal const string PROFILE_GetUserGuid = "profile_GetUserGUID";

	internal const string PROFILE_GetUserProfileByPropertyValue = "profile_GetUserProfileByPropertyValue";

	internal const string PROFILE_GetUsers = "profile_GetUsers";

	internal const string PROFILE_GetViewerRights = "profile_GetViewerRights";

	internal const string PROFILE_LookupUserDirectoryIds = "profile_LookupUserDirectoryIds";

	internal const string PROFILE_MarkUserForDeletion = "profile_MarkUserForDeletion";

	internal const string PROFILE_MarkUserForDeletion_fltUserProfileUPNRenaming = "profile_MarkUserForDeletion_fltUserProfileUPNRenaming";

	internal const string PROFILE_MigrateUserProfile = "profile_MigrateUserProfile";

	internal const string PROFILE_RemoveLeader = "profile_RemoveLeader";

	internal const string PROFILE_RemoveUser = "profile_RemoveUser";

	internal const string PROFILE_RemoveUserFromOrganization = "profile_RemoveUserFromOrganization";

	internal const string PROFILE_RemoveUser_fltUserProfileUPNRenaming = "profile_RemoveUser_fltUserProfileUPNRenaming";

	internal const string PROFILE_ResetDNLookupTable = "profile_ResetDNLookupTable";

	internal const string PROFILE_ResolveMemberGroup = "proc_Profile_ResolveMemberGroup";

	internal const string PROFILE_ResolveOrganization = "proc_Profile_ResolveOrganization";

	internal const string PROFILE_ResolveUser = "proc_Profile_ResolveUser";

	internal const string PROFILE_SearchMemberGroups = "proc_Profile_SearchMemberGroup";

	internal const string PROFILE_SearchOrganizationHierarchy = "proc_Profile_SearchOrganizationHierarchy";

	internal const string PROFILE_SearchOrganizations = "proc_Profile_SearchOrganization";

	internal const string PROFILE_SearchUserHierarchy = "proc_Profile_SearchUserHierarchy";

	internal const string PROFILE_SearchUserWithoutHierarchy = "proc_Profile_SearchUser";

	internal const string PROFILE_SearchUsers = "proc_Profile_SearchUser";

	internal const string PROFILE_SetListSync = "profile_UpdateSharedListSync";

	internal const string PROFILE_TABLE_PropertyListLoc = "PropertyListLoc";

	internal const string PROFILE_UpdateDNContactEntry = "profile_UpdateDNContactEntry";

	internal const string PROFILE_UpdateOrganizationProfileData = "profile_UpdateOrganizationProfileData";

	internal const string PROFILE_UpdateStagingPersonProperty = "profile_UpdateStagingPersonProperty";

	internal const string PROFILE_UpdateSuggestion = "profile_suggestions_update";

	internal const string PROFILE_UpdateUserBlobData = "profile_UpdateUserProfileBlobData";

	internal const string PROFILE_UpdateUserData = "profile_UpdateUserProfileData";

	internal const string PROFILE_sr_UserRecordID = "profile_sr_UserRecordID";

	internal const string SRCH_PRJ_PROFILE_IMPORT = "ProfileImport";

	internal const int TP_E_DOCALREADYEXISTS = -2130575257;

	internal const int TP_E_LISTITEMDELETED = -2130575338;

	internal const int TP_E_MD_VERSION_CONFLICT = -2130575305;

	internal const int TP_E_VERSIONCONFLICT = -2130575339;

	internal const string USER_PROFILE_NAME = "UserProfile";

	internal const string VISITOR_GroupKey = "vti_associatevisitorgroup";

	internal const int V_DIR_ALREADY_EXISTS = -2130245363;

	internal const int V_DOC_ALREADY_EXISTS = -2130245374;

	internal const int V_FILE_EXISTS = -2130247151;

	internal const int V_LIST_VERSION_CONFLICT = -2130246326;

	internal const string generalizedDateTimeFormat = "yyyyMMddHHmmss.0Z";

	internal static Regex regExForUnescapedOU;

	internal const string strSiteError = "SPSSITEERROR";

	internal const string utcDateTimeFormat = "yyMMddHHmmssZ";

	internal static bool IsUserAnonymous
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string PROFILEIMAGE_DEFAULT_LARGE
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string PROFILEIMAGE_DEFAULT_MEDIUM
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string PROFILEIMAGE_DEFAULT_SMALL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string ProfileDatabaseProvisioningScriptPath
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static bool UseEnhancedBrowserCachingForUserPhotos
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Guid? GetTermIdForTermString(CoreProperty prop, string termString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static string GetTermStringForTermId(CoreProperty prop, Guid termId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetOUFromDN(string distinguishedName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySiteOrCreateMySite(UserProfile userProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySiteOrCreateMySite(SPServiceContext context, UserProfile userProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetSafeUserProfile(UserProfileManager userProfileManager, SqlDataReader dataReader)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetSafeUserProfileWithStatus(UserProfileManager userProfileManager, SqlDataReader dataReader)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetSafeUserProfile(UserProfileManager userProfileManager, SqlDataReader dataReader, bool hasTitle, string alternateRecordIdField)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetSafeUserProfileCore(UserProfileManager userProfileManager, SqlDataReader dataReader, bool hasTitle, string alternateRecordIdField)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static ProfileBase[] BulkGetSafeUserProfiles(UserProfileManager userProfileManager, SqlDataReader dataReader)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetBaseMySiteUrl(UserProfile userProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SafeSqlLikeClauseLiteral(string inputSQL)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SafeSqlLikeClauseLiteral(string inputSQL, bool encodeApostrophe)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetSafeString(object objData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool GetSafeBool(object objData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static object GetSafeObject(object objData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Guid GetSafeGuid(object objData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static decimal GetSafeDecimal(object objData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ByteValueEquals(byte[] a, byte[] b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static object ValidatedValue(object value, ProfileSubtypeProperty prop, PropertyDataType propDataType, UserFormat userFormat, Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, Microsoft.Office.Server.SiteContext si)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static object ValidatedSingleValue(object value, ProfileSubtypeProperty prop, PropertyDataType propDataType, UserFormat userFormat, Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, Microsoft.Office.Server.SiteContext si)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetUserProfileURL(string strIdentifier, string strValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	internal static string GetUserProfileURL(ServerContext serverContext, string strIdentifier, string strValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetUserProfileURL(SPServiceContext serviceContext, string strIdentifier, string strValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetUserProfileURL(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, Guid partitionID, string strIdentifier, string strValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetUserProfileURL(string profileWebUrl, string strIdentifier, string strValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetProfilePage()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool SupportsPersonImmersiveView()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsUserLicensedOnlyForCloudStorage(SPContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetLargeThumbnailUrl(string profileImageUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMediumThumbnailUrl(string profileImageUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetSmallThumbnailUrl(string profileImageUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ValidatedUrl(object value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ValidateIsPictureUrlSafe(string pictureUrlStr)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Privacy ValidatedPrivacy(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ValidatedPrivacyArgument(Privacy privacyLevel)
	{
	}

	internal static Privacy GetPrivacy(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsActivityPublicByDefault(Microsoft.Office.Server.UserProfiles.ActivitiesPrivacyOptions privacyOption, PrivacyPolicyManager policyManager)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool GetDefaultValueForPeoplePrivacyProperty(PrivacyPolicyManager policyManager)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.ActivitiesPrivacyOptions GetDefaultValueForActivityPrivacyProperty(PrivacyPolicyManager policyManager)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySitePortalLayoutsUrl(UserProfile userProfile, string relativeUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySitePortalUrl(UserProfile userProfile, string relativeUrl, bool layouts)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySitePortalLayoutsUrl(SPServiceContext serviceContext, string relativeUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySitePortalLayoutsUrl(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, string relativeUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySitePortalUrl(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, string relativeUrl, bool layouts)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsUserSystemAccount(string accountName, SPWeb web, out SPUser userObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsRegionalOrLanguageProperty(string name)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetEditProfileUrl(SPServiceContext serviceContext, string sourceUrl = "", string section = "")
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetEditProfileUrl(UserProfile profile, SPUserSettingsProvider usp, string sourceUrl = "", string section = "")
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PrivacyPolicy ValidatedPrivacyPolicy(PrivacyPolicy privacyPolicy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ValidatedString(ProfileSubtypeProperty prop, object value, int iMaxLen)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMappedPropertyValue(ResultPropertyCollection propCol, PropertyMapCollection pmc, string propName, string defaultMapping)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMultiValueDelimitedStringDisplay(Property prop, UserProfileValueCollection propValue)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPrivacyLocalizedString(Privacy privacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPrivacyLocalizedString(Privacy privacy, Privacy defaultPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPublicOrPrivateLocalizedString(Privacy privacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPublicOrPrivateAsString(Privacy privacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPrivacyPolicyLocalizedStringForProperty(PrivacyPolicy policy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPrivacyPolicyLocalizedStringNonProperty(PrivacyPolicy policy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void AddFollowedCountToThreadContext(Microsoft.Office.Server.FeedCache.FeedCacheEntityType entityType, int count)
	{
	}

	internal static List<Microsoft.Office.Server.FeedCache.FeedCacheEntityTypeCountPair> GetFollowedCountsFromThreadContext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool TryCreateMailAddress(string address, out MailAddress mailAddress)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsWindowsAuth()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsClaimsAuth()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EnsureWindowsLegacyAndClaimsEquivalence(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void GetMigratedAccountNames(ref string oldAccountName, ref string newAccountName)
	{
	}

	internal static string GetAllUsersLoginName(SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetEveryoneInMyOrgLoginName(SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
	internal static string GetCurrentUserName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetCurrentUser(UserProfileManager profileManager)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSidFromAccount(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, Guid partitionID, string strAccountName, bool isWindowsAccount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSidFromNonWindowsAccount(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetNonWindowsAccountFromSid(byte[] sid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSidFromAccount(string strAccountName, int nMaxLengh)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSidFromAccount(string strAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSidFromAccount(string strAccountName, AdvApi.SID_NAME_USE[] IntendedAccountType, out AdvApi.SID_NAME_USE sidUse)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetAccountFromSid(byte[] bSid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSidBytesFromEncodedClaim(string value)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPList LoadPictureLibrary(SPWeb rootWeb, ProfileType profileType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.SafeSPFolderHandle GetOrCreatePictureFolder(string mySiteHostUrl, ProfileType profileType, bool createIfNotFound, bool forFeedAttachment = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ShouldUseEnhancedBrowserCachingForUserPhotos(SPWebApplication webApp)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetValidatedPictureUrlWithParameters(string pictureUrl, string pictureTimestamp, int picturePlaceholderState)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetCurrentTimestampQueryParameter()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsTimestampQueryParameterRecent(string timestamp)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetPhotoUploadDialogScript()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsUrlOnSameHostAndPort(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetCrossDomainUserPhotoUrl(string accountName, UserPhotoSize size, string pictureUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetImportPhotoFilename(ProfileManagerBase profileManager, long recordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetImportPhotoListUrl(ProfileType profileType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetImportPhotoFolderName(CultureInfo ci, bool forFeedAttachment = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void SaveImportedPictureToLibrary(UserProfileManager userProfileManager, long recordId, byte[] binaryPicture)
	{
	}

	internal static bool IsPictureImportEnabled(SPFile file)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ValidateAppCanRead()
	{
	}

	internal static void ValidateAppCanWrite()
	{
	}

	internal static void ValidateAppCanManage()
	{
	}

	internal static bool IsProfilePropertyException(Exception ex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsFlightEnabled(ExpFeatureId featureId, Guid partitionID = default(Guid))
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ShouldProcessFailedDeletions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static T GetDataUsingCurrentHttpContextAsCache<T>(SPIisWebServiceApplicationProxy webServiceProxy, Func<T> dataGetter, string cacheKey) where T : class
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
