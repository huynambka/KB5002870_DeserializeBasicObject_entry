using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfile : ProfileBase
{
	internal class ChangeForUser
	{
		internal UserProfileChange Change;

		internal long UserID;

		internal ChangeForUser(UserProfileChange change, long userID)
		{
		}
	}

	internal enum PictureExchangeSyncState
	{
		False,
		True
	}

	internal enum PicturePlaceholderState
	{
		False,
		True
	}

	internal const int c_personalSiteInstantiationStateErrorCodePrefix = 8192;

	internal const int c_personalSiteInstantiationStatePermissionsCodePrefix = 4096;

	internal string m_strPersonalSiteUrl;

	public string AccountName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static int AllViewerRights
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal byte[] BinaryID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool BlockDefaultDocLibAccess
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool CanCreatePersonalSite
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool CanPersonalize
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool CanUseMicrobloggingAndFollowing
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<Microsoft.Office.Server.UserProfiles.ColleagueData> ColleagueData
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ColleagueManager Colleagues
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int EmailOptin
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string FeedIdentifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ActivitiesPrivacyOptions FeedPrivacyActivity
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string FollowPersonalSiteUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public FollowedContent FollowedContent
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool HasFullAccessRights
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool HasPlaceholderPicture
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Uri HybridRemotePersonalSiteHostUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsDefaultDocumentLibraryBlocked
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsLocalRegionPersonalSite
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsPeopleListPublic
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsPersonalSiteHybridRemote
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsPersonalSiteProvisionBlockedForTenantInstance
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsPersonalSiteRemote
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsPlaceHolder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsPrivacySettingOn
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsProfileAdmin
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsSelf
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsWindowsAccount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileValueCollection this[string strPropName]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string JobTitle
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public MembershipManager Memberships
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string[] MultiloginAccounts
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int MySiteFirstRunExperience
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string MySiteHostLayoutsFolder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string MySiteHostUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int O15FirstRunExperience
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public override ProfileBase Parent
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal sealed override Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSite PersonalSite
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PersonalSiteCapabilities PersonalSiteCapabilities
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string PersonalSiteFirstCreationError
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public DateTime PersonalSiteFirstCreationTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public PersonalSiteInstantiationState PersonalSiteInstantiationState
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public DateTime PersonalSiteLastCreationTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public int PersonalSiteNumberOfRetries
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal bool PersonalSiteProvisionBlocked
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri PersonalUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public PersonalizationLinkManager PersonalizationLinks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DateTime PictureFileLastModifiedTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool PictureImportEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string PictureTimestamp
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string PictureUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.PrivacyItemLoader PrivacyItemLoader
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileManager ProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public sealed override ProfileManagerBase ProfileManagerBase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public sealed override ProfileType ProfileType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Uri PublicUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public QuickLinkManager QuickLinks
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri RemotePersonalSiteHostUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string SipAddress
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string StatusNote
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SuggestionManager Suggestions
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid TenantInstanceId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string UrlToCreatePersonalSite
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal sealed override UserProfileManager UserProfileManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string ValidatedPictureUrlWithParameters
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static bool IsInstantiationStatePermissions(PersonalSiteInstantiationState instantiationState)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsInstantiationStateError(PersonalSiteInstantiationState instantiationState)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetOrCreateUserProfile(UserProfileManager profileManager, byte[] sid, string accountName, string preferredName, string workEmail, Guid objectGuid, string userDN, Guid aadObjectId, bool forceIsSelf, Guid tenantInstanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile MemberGroupToUserProfile(UserProfileManager profileManager, MemberGroup mg)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile(UserProfileManager objManager, SqlDataReader reader, bool shouldCloseReader = true, long[] initPropertyIDs = null)
	{
	}

	internal UserProfile(UserProfileManager objManager, string strAcct)
	{
	}

	internal UserProfile(UserProfileManager objManager, string strAcct, bool loadFullProfile)
	{
	}

	internal UserProfile(UserProfileManager objManager, string strAcct, bool doNotResolveToMasterAccount, bool forceUserIsSelf)
	{
	}

	internal UserProfile(UserProfileManager objManager, string strAcct, bool doNotResolveToMasterAccount, bool forceUserIsSelf, bool loadFullProfile, bool loadColleagueRecordIds = false, string strEmail = null, bool bPlaceHolder = false)
	{
	}

	internal UserProfile(UserProfileManager objManager, Guid guid)
	{
	}

	internal UserProfile(UserProfileManager objManager, Guid guid, bool loadFullProfile)
	{
	}

	internal UserProfile(UserProfileManager objManager, Guid guid, bool loadFullProfile, bool loadColleagueRecordIds)
	{
	}

	internal UserProfile(UserProfileManager objManager, long recordId)
	{
	}

	internal UserProfile(UserProfileManager objManager, long recordId, bool doNotResolveToMasterAccount)
	{
	}

	internal UserProfile(UserProfileManager objManager, long recordId, bool doNotResolveToMasterAccount, bool loadFullProfile)
	{
	}

	internal UserProfile(UserProfileManager objManager, byte[] bSid)
	{
	}

	internal UserProfile(UserProfileManager objManager, byte[] bSid, bool loadFullProfile)
	{
	}

	internal UserProfile(UserProfileManager objManager, byte[] bSid, bool loadFullProfile, bool loadColleagueRecordIds)
	{
	}

	internal UserProfile(UserProfileManager objManager, byte[] bSid, bool loadFullProfile, bool loadColleagueRecordIds, bool forceIsSelf)
	{
	}

	internal UserProfile(UserProfileManager objManager, string accountName, string preferredName, string email, string sipAddress, Guid guid, long recordId, int profileSubtypeId, string strPictureUrl, OrganizationProfile[] orgProfiles)
	{
	}

	internal UserProfile(UserProfileManager objManager, string strAccountName, string strPreferredName, string email, string sipAddress, Guid guid, long recordId, int profileSubtypeId, string strPictureUrl, string title, OrganizationProfile[] orgProfiles)
	{
	}

	internal UserProfile(UserProfileManager objManager, string strAccountName, string strPreferredName, string email, string sipAddress, Guid guid, long recordId, int profileSubtypeId, string strTitle, string strDepartment, string strAboutMe, string strPictureURL)
	{
	}

	internal static UserProfile GetOrCreateUserProfileForImport(UserProfileManager objManager, string accountName, Hashtable properties, bool allowCreation)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile(UserProfileManager objManager, Microsoft.Office.Server.UserProfiles.Cache.UserData userData)
	{
	}

	protected internal override int GetViewerRights()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetUserName(string strAcctName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetProviderName(string strAcctName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool IsProfileOwner(UserProfile possibleOwner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SqlCommand GetOneSqlCommandForBlobData(CoreProperty prop, PropertyDataType propDataType, UserProfileValueCollection upvcProperty, UserProfile userProfile, out SqlSession sqlSession)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool DisableSocialPreferences()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ChangeAccountNameIfDifferent(string newAccountName, bool fullMigration)
	{
	}

	internal void MigrateUser(string newAccountName, bool fullMigration)
	{
	}

	internal void SetAccountNameAndSid(string accountName)
	{
	}

	internal void CleanUpdateProfileException(bool bBypassCanary)
	{
	}

	internal void QueueForDeletion()
	{
	}

	internal bool IsAccountNameMangled()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetUnmangledAccountName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override void BulkPropertiesUpdate(long importExportId, Hashtable properties, string accountName)
	{
	}

	internal void RenameProfilePictureFiles(bool allowUnsafeUpdates = false)
	{
	}

	internal override void RemoveProfile(long importExportId)
	{
	}

	internal void RemoveProfilePictures()
	{
	}

	internal bool UpdateFeedIdentifier(SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string MakePersonalSiteUrl()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string MakePersonalSiteUrl(SPUrlZone urlZone)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string MakePersonalSiteUrl(string mySitePortalUrl, string userPersonalSitePath)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string MakeAbsolutePersonalSiteHostUrl()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string MakeAbsolutePersonalSiteHostUrl(SPUrlZone urlZone)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void CreatePersonalSite()
	{
	}

	internal void CreatePersonalSite(SPContentDatabase contentDatabase)
	{
	}

	public void CreatePersonalSite(int lcid)
	{
	}

	internal void ThrowIfNotAbleToCreatePersonalSite()
	{
	}

	internal void ThrowIfNotLocalRegionPersonalSite()
	{
	}

	internal void ThrowIfPersonalSiteProvisionBlocked()
	{
	}

	internal void ThrowIfPersonalSiteProvisionBlockedForTenantInstance()
	{
	}

	internal void CreatePersonalSite(int lcid, SPContentDatabase contentDatabase)
	{
	}

	[Obsolete("CreatePersonalSiteFromWorkItem is being deprecated: Please use CreatePersonalSiteWorkItem followed by CreatePersonalSiteFromWorkItemCollection instead", false)]
	public int CreatePersonalSiteFromWorkItem(Guid workItemType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int CreatePersonalSiteFromWorkItemCollection(SPWorkItemCollection workItemCollection)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("CreatePersonalSiteEnque with parameter isInteractive='true' is being deprecated; we will only enqueue this for non-interactive creation. Please use CreatePersonalSiteWorkItem followed by CreatePersonalSiteFromWorkItemCollection instead to create personal sites interactively.", false)]
	public void CreatePersonalSiteEnque(bool isInteractive)
	{
	}

	public void CreatePersonalSiteWorkItem(out SPWorkItemCollection workItemCollection)
	{
	}

	[Obsolete("CreatePersonalSiteSyncFromWorkItem is being deprecated: Please use CreatePersonalSiteWorkItem followed by CreatePersonalSiteFromWorkItemCollection instead", false)]
	public static int CreatePersonalSiteSyncFromWorkItem(Guid workItemType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void CreatePersonalSiteEnque(out Guid workItemType)
	{
	}

	internal static void AssociatePersonalSiteUrlAndActivateMySiteCapabilities(SPSite provisionedSite, UserProfile userprofile)
	{
	}

	internal void OnPersonalSiteDeleting()
	{
	}

	internal void DeletePersonalSite()
	{
	}

	internal static string GetMySiteDocumentLibraryFullUrl(UserProfile userProfile, bool defaultView = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetPersonalSiteOptimisticRelativeUrl(bool bCollision)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GenerateFileName(bool bCollision)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GenerateFileName(bool bCollision, string strAccountName, string strUserName, UserProfileManager upm)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public sealed override void Commit()
	{
	}

	internal void Commit(bool allowUnsafeUpdates)
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetCommonManager()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetManagers()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetManagersFromCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<long> GetManagerRecordIDsFromCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void RefreshManagers()
	{
	}

	[Obsolete("This method is no longer supported.")]
	public OrganizationProfile[] GetMyOrganizations(bool fRefresh)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is no longer supported.")]
	public OrganizationProfile[] GetMyOrganizations()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is no longer supported.")]
	public OrganizationProfile[] GetMyOrganizationChains()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is no longer supported.")]
	public OrganizationProfile[] GetMyDirectReportOrganizations()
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

	internal UserProfileChangeCollection GetChanges(UserProfileChangeQuery changeQuery, bool restrictToColleagueChanges, bool fSortDescending)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This has been replaced by GetColleagueChangesByDate", false)]
	public UserProfileChangeDictionary GetColleagueChanges()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This has been replaced by GetColleagueChangesByDate", false)]
	public UserProfileChangeDictionary GetColleagueChanges(UserProfileChangeToken changeToken)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This has been replaced by GetColleagueChangesByDate", false)]
	public UserProfileChangeDictionary GetColleagueChanges(UserProfileChangeQuery changeQuery)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void UpdateUserProfileChange(ChangeTypes changeType, ObjectTypes objectType, object oldValueData, object newValueData)
	{
	}

	internal void CreateUserProfileChangeUnValidated(ChangeTypes changeType, ObjectTypes objectType, object newValueData, Privacy itemSecurity)
	{
	}

	internal static bool IsWindowsAccountName(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AppendCanCreatePersonalSiteDiagnosticInformation(StringBuilder sb)
	{
	}

	internal void UpdatePersonalSiteCapabilities(PersonalSiteCapabilities capabilities)
	{
	}

	internal void UpdatePersonalSiteInstantiationState(PersonalSiteInstantiationState instantiationState, bool allowUnsafeUpdates)
	{
	}

	internal SPSite GetPersonalSite(Microsoft.Office.Server.UserProfiles.GetPersonalSiteOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsFollowingHybridSetting()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsFollowingHybridSetting(SPServiceContext spServiceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void UpdatePictureTimestamp(bool allowUnsafeUpdates)
	{
	}

	internal void UpdatePictureUrlAndTimestamp(string pictureUrl, bool allowUnsafeUpdates)
	{
	}

	internal void UpdatePictureUrlAndTimestamp(string pictureUrl, bool isPlaceholderPicture, bool allowUnsafeUpdates)
	{
	}

	internal void UpdatePictureUrlAndTimestamp(string pictureUrl, bool isPlaceholderPicture, bool isExchangeSyncedPicture, bool allowUnsafeUpdates)
	{
	}

	internal static bool ValidateIsPictureUrlSafe(string pictureUrlStr, Guid spSiteSubscriptionId, bool allowNonSpServerUrls = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ValidatePictureMagicNumbers(byte[] magicBytes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void ShareAllSocialData(bool shareAll)
	{
	}

	public UserProfile[] GetDirectReports()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetDirectReportsFromCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<long> GetDirectReportRecordIDsFromCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetPeers()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UserProfile[] GetPeersFromCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<long> GetPeerRecordIDsFromCache()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile GetManager()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfile[] GetExtendedReports()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void LoadOrganizationFromHierarchyCache()
	{
	}

	internal void LoadOrganizationFromHierarchyCache(bool delayLoadPeersIfUserHasDirectReports)
	{
	}

	public override ProfileValueCollectionBase GetProfileValueCollection(string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetMySiteFirstRunExperience(int value)
	{
	}
}
