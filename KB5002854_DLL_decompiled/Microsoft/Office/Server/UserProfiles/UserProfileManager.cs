using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileManager : ProfileManagerBase
{
	public override long Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public GlobalPersonalSitesListSyncedListLoader GlobalPersonalSitesList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool? IsClaimProvider
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsClaimsAuth
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsPersonalSiteMultipleLanguage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsWindowsAuth
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string MySiteEmailSenderName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MySiteHostCompatibilityLevel
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool MySiteHostMicrofeedEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string MySiteHostUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SiteNameFormat PersonalSiteFormat
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string PersonalSiteInclusion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string PersonalSiteReaders
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool PersonalSiteRegionalPlacement
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PersonalizationLinksSyncedListLoader PersonalizationLinksList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPSiteSubscription SiteSubscription
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSchedule UserProfileChangeJobSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid gCurrentAccountGuid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string strCurrentAccountName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileManager()
	{
	}

	public UserProfileManager(bool IgnoreUserPrivacy)
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public UserProfileManager(ServerContext serverContext)
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public UserProfileManager(ServerContext serverContext, bool IgnoreUserPrivacy)
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public UserProfileManager(ServerContext serverContext, bool IgnoreUserPrivacy, bool backwardCompatible)
	{
	}

	public UserProfileManager(SPServiceContext serviceContext)
	{
	}

	public UserProfileManager(SPServiceContext serviceContext, bool IgnoreUserPrivacy)
	{
	}

	public UserProfileManager(SPServiceContext serviceContext, bool IgnoreUserPrivacy, bool backwardCompatible)
	{
	}

	internal UserProfileManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal UserProfileManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool IgnoreUserPrivacy)
	{
	}

	internal UserProfileManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool IgnoreUserPrivacy, bool isWithinProfileSync)
	{
	}

	internal UserProfileManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool IgnoreUserPrivacy, bool isWithinProfileSync, bool assumeProfileAdmin)
	{
	}

	public UserProfile GetUserProfile(Guid guid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfile(Guid guid, bool loadFullProfile, bool loadColleagueRecordIds = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetUserProfile(string strAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetUserProfile(string strAccountName, bool doNotResolveToMasterAccount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfile(string strAccountName, bool doNotResolveToMasterAccount, bool loadFullProfile, bool loadColleagueRecordIds = false, bool bPlaceHolder = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfileByEmail(string strEmail, bool doNotResolveToMasterAccount, bool loadFullProfile, bool loadColleagueRecordIds = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetUserProfile(byte[] rgbySID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfile(byte[] rgbySID, bool loadFullProfile, bool loadColleagueRecordIds = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetUserProfile(long recordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetUserProfile(long recordId, bool doNotResolveToMasterAccount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfile(long recordId, bool doNotResolveToMasterAccount, bool loadFullProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override ProfileBase GetProfile(long recordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void RemoveProfile(ProfileBase profile)
	{
	}

	internal override ProfileBase GetSafeProfile(SqlDataReader dr)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal ProfileBase[] BulkGetSafeProfiles(SqlDataReader dr)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override void PopulateProfiles(SqlDataReader dr, List<ProfileBase> profiles)
	{
	}

	internal static string GetFormattedUserNameFromClaim(string strClaimIDVal, string strClaimProviderIDVal, string strClaimProviderType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfileFromClaim(string strClaimIDVal, string strClaimProviderIDVal, string strClaimProviderType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override ProfileBase CreateProfileWithBulkProperties(long importExportId, string strAccountName, Hashtable properties)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetUserProfile(bool bCreateIfNotExist)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfile(bool bCreateIfNotExist, bool loadFullProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfile(bool bCreateIfNotExist, bool loadFullProfile, bool loadColleagueRecordIds, bool bPlaceHolder = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfileByEmail(string email)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile GetUserProfileByPropertyValue(string propertyName, object propertyVal)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal long GetUserProfileRecordId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void RemoveUserProfile(string strAccountName)
	{
	}

	public void RemoveUserProfile(Guid guidDelete)
	{
	}

	internal void RemoveUserProfileBase(Guid guidDelete)
	{
	}

	internal void RemoveUserProfileBase(Guid? guidDelete, bool bBypassCanary)
	{
	}

	internal void RemoveProfilePictures(Guid guid)
	{
	}

	public UserProfile CreateUserProfile()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile CreateUserProfile(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile CreateUserProfile(string accountName, string preferredName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool UserExists(string strAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IDictionary<string, Guid?> GetUserDirectoryIds(IList<string> upns)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PrivacyPolicyManager GetPrivacyPolicy()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public MemberGroupManager GetMemberGroups()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override UserProfileChangeCollection GetChanges()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override UserProfileChangeCollection GetChanges(UserProfileChangeToken changeToken)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override UserProfileChangeCollection GetChanges(ProfileBaseChangeQuery changeQuery)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.UserProfileChangeJob GetUserProfileChangeJob()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetStringSinglePropertyValueForUser(SPServiceContext serviceContext, string propertyName, string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<Leader> GetLeaders()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddLeader(string accountName)
	{
	}

	public void RemoveLeader(string accountName)
	{
	}

	internal void MigrateTenantPhotoUrls(string originalUrl, string targetUrl)
	{
	}

	public static bool IsAvailable(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
