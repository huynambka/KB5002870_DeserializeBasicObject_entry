using System;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.ActivityFeed;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Administration;

[Guid("369D67FE-7817-4f05-A34B-8AF92E3BB929")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal sealed class UserProfileApplicationProxy : SPIisWebServiceApplicationProxy
{
	internal sealed class DataCache
	{
		internal ActivityManager ActivityManager
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal Microsoft.Office.Server.UserProfiles.GlobalHybridPersonalSiteSyncedListLoader GlobalHybridPersonalSiteSyncedListLoader
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal GlobalPersonalSitesListSyncedListLoader GlobalPersonalSitesListSyncedListLoader
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool HasManagedPropertyMappings
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal Microsoft.Office.Server.Administration.PartitionProperties PartitionProperties
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal Microsoft.Office.Server.UserProfiles.PersonalSiteConfiguration PersonalSiteConfiguration
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal PersonalizationLinksSyncedListLoader PersonalizationLinksSyncedListLoader
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal Microsoft.Office.Server.SocialData.PluggableSocialSecurityTrimmerSettings PluggableSocialSecurityTrimmerSettings
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal PrivacyPolicyManager PrivacyPolicyManager
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal Microsoft.Office.Server.UserProfiles.ProfileMasterCache ProfileMasterCache
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal ProfilePropertyManager ProfilePropertyManager
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal ProfileSubtypeManager ProfileSubtypeManager
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal PropertyDataTypeCollection PropertyDataTypeCollection
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal PublishedLinksSyncedListLoader PublishedLinksSyncedListLoader
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> UserAcl
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal DataCache(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
		{
		}

		internal void ClearPluggableSocialSecurityTrimmerSettingsCache()
		{
		}

		internal void SetManagedPropertyMappings(Dictionary<string, string> managedPropertyMappings)
		{
		}

		internal string GetManagedPropertyMapping(string propertyName)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal bool CheckUserAccess(Microsoft.Office.Server.Administration.UserProfileApplicationUserRights rights)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal void DemandUserAccess(Microsoft.Office.Server.Administration.UserProfileApplicationUserRights rights)
		{
		}

		internal void SetUserAcl(SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> acl)
		{
		}

		internal void SetUserAcl(SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> acl, bool enforceAccessCheck)
		{
		}

		internal void SetMySiteReaders(string readers)
		{
		}
	}

	public enum UPAConnectionMode
	{
		Auto = 0,
		CrossFarm = 2,
		CrossGeo = 3,
		Local = 1
	}

	internal Guid AppID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPObjectStatus AppStatus
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool AuthProviderTypeChangeEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Configuration ClientConfiguration
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UPAConnectionMode ConnectedUpaMode
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int DaysWorthOfEventsToKeep
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int DefaultCollationId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool DisableAddCommentWebService
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool DisableProfileCreationWebServicesForTenants
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool DisableProfilePictureMigration
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int DocumentsFollowingLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FIMWebClientTimeOut
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheLMTTTLDeltaHours
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheLookupTimeoutMs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheMaxPostLength
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheMaxPostMentions
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheMaxPostTags
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool FeedCacheRefPostsAsync
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheSPRequestsPerMention
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int FeedCacheTTLHours
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string ILMMachineName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IgnoreIsActiveFlag
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int ImportConnAsyncTimeout
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int InstalledDefaultLanguage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool? IsClaimProvider
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsCrossForestADImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsHosted
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsIlmFullyConfigured
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsInitialDataPopulated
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

	public bool IsSynchronizationRunning
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsUpscaleILMUsed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsUsersOnlyILMImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int LdapConnectionTimeout
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool MembershipSyncEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool NetBIOSDomainNamesEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool NoILMUsed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<Guid> PartitionIDs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int PeopleFollowingLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int PerfmonInstanceHandle
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string ProfileDBConnectionString
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string ProfileDatabaseSchemaVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplication.PersonalSitePagesRemoteStatus RemotePersonalSitePages
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int SearchSecurityTrimmerTimeout
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool SecTrimCacheEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimCacheMaxNumberOfDataItems
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimCacheMaxRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimCacheMaxTTLMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimCacheNonAuthoritativeAccessTTLMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimCacheThrottledTTLMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int SecTrimMaxNumberOfSocialUrls
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool SecTrimOptimizationsEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid Secret
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPServiceApplicationProxyGroup ServiceApplicationProxyGroup
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int SiteSyncMaxRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int SitesFollowingLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool SkipBDCImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SqlSession SocialDBSqlSession
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Dictionary<int, string[]> SocialSecurityTrimmers
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool SupportsParallelTenantProvisioning
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string TypeName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool UseOnlyPreferredDomainControllers
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplication UserProfileApplication
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPSchedule UserProfileChangeJobSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int WSSProfileBatchSize
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool YammerEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileApplicationProxy()
	{
	}

	internal UserProfileApplicationProxy(string name, Microsoft.Office.Server.Administration.UserProfileServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
	{
	}

	public override void Provision()
	{
	}

	public override void Unprovision(bool deleteData)
	{
	}

	internal Microsoft.Office.Server.UserProfiles.ProfilePropertyServiceClient GetProfilePropertyServiceClient()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.ProfileDBCacheServiceClient GetProfileDBCacheServiceClient()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.FeedCacheServiceClient GetFeedCacheServiceClient()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal T GetJob<T>() where T : Microsoft.Office.Server.Administration.UserProfileApplicationProxyJob
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool JobExists(Type type)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void InstallJobs()
	{
	}

	internal void InstallJob(Type type)
	{
	}

	internal Guid GetRawPartitionID(Guid subscriptionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Guid GetRawPartitionID(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal UPAConnectionMode GetConnectedUpaMode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplication GetUserProfileApplication()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool TryGetUserProfileApplication(out Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Administration.UserProfileApplicationProxy GetProxy(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Administration.UserProfileApplicationProxy GetProxy(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Administration.UserProfileApplicationProxy GetProxy(SPWebApplication webApp)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ClearPartitionCaches(Guid partitionID)
	{
	}

	internal bool DoesTenantExist(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool DoesTenantExistInUpaOrSiteMap(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Administration.PartitionProperties GetPartitionProperties(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void IncrementDataCacheVersion(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal static void ClearPluggableSocialSecurityTrimmerSettingsCache(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal void ClearDataCache(Guid partitionID)
	{
	}

	internal ProfilePropertyManager GetProfilePropertyManager(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal ProfileSubtypeManager GetProfileSubtypeManager(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal PropertyDataTypeCollection GetPropertyDataTypeCollection(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal PrivacyPolicyManager GetPrivacyPolicyManager(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.ProfileMasterCache GetProfileMasterCache(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal ActivityManager GetActivityManager(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.SocialData.PluggableSocialSecurityTrimmerSettings GetPluggableSocialSecurityTrimmerSettings(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal GlobalPersonalSitesListSyncedListLoader GetGlobalPersonalSitesListSyncedListLoader(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.GlobalHybridPersonalSiteSyncedListLoader GetGlobalHybridPersonalSiteSyncedListLoader(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal PersonalizationLinksSyncedListLoader GetPersonalizationLinksSyncedListLoader(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal PublishedLinksSyncedListLoader GetPublishedLinksSyncedListLoader(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.PersonalSiteConfiguration GetPersonalSiteConfiguration(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetSynchronizationOUFromPartitionID(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetCanonicalMySitePortalUrl(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool TryGetPartitionIDFromSynchronizationOU(string synchronizationOU, out Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetManagedPropertyMapping(Guid partitionID, string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AddTenant(SPSiteSubscription siteSubscription, SPSite siteMySiteHost, SPPrefix personalSitePrefix, SiteNameFormat siteNameFormat, string synchronizationOU)
	{
	}

	internal void ClearCachedProfileProperties()
	{
	}

	internal void UpdateTenant(SPSiteSubscription siteSubscription, SPSite siteMySiteHost, SPPrefix personalSitePrefix, SiteNameFormat siteNameFormat, string synchronizationOU)
	{
	}

	internal void RemoveTenant(SPSiteSubscription siteSubscription)
	{
	}

	internal void RemoveTenant(Guid rawPartitionID)
	{
	}

	internal void SetMySiteHost(Guid partitionID, SPSite siteMySiteHost, SPPrefix personalSitePrefix, SiteNameFormat nameFormat)
	{
	}

	internal SqlSession GetProfileDatabaseSqlSession(Guid partitionId, out string dbSchema, out bool isDefaultSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SqlSession GetProfileDatabaseSqlSessionForNewTenant(Guid partitionId, out string schemaName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SqlSession GetProfileDatabaseSqlSession(Guid partitionId, out string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SqlSession GetReadOnlyIntentProfileDatabaseSqlSession(Guid partitionId, out string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<Microsoft.Office.Server.UserProfiles.SqlSessionSchemaPair> GetProfileDatabaseSqlSessions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SqlSession GetProfileDatabaseSqlSession(out string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SqlSession GetProfileDatabaseSqlSession(out string dbSchema, out bool isDefaultSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetProfileDatabaseConnectionString(Guid partitionId, out string schemaName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetProfileDatabaseConnectionString(Guid partitionId, out string schemaName, out bool isDefaultSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.Administration.MySiteHostRecord> EnumMySiteHostBucket(int bucketNumber, int bucketSize)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsLocal(Guid partitionId, Guid tenantInstanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetMySiteHostUrl(Guid partitionId, Guid instanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetPortalUrl(Guid partitionId, Guid instanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetRootSiteUrl(Guid partitionId, Guid instanceId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Guid GetLocalTenantInstanceId(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool HasMultipleTenantInstances(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Guid GetTenantInstanceIdByDataLocation(Guid partitionId, string dataLocation)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Guid GetDefaultTenantInstanceId(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<Guid> GetTenantInstanceIds(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal TaxonomySession GetTaxonomySession(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal TaxonomySession GetTaxonomySession(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal Group GetDefaultTaxonomyGroupForProfileProperties(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ReplaceBadMetadataCharacters(string s)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckAdministrationAccess(Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights rights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckAdministrationAccess(Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights rights, bool requireAllRights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void DemandAdministrationAccess(Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights rights)
	{
	}

	public void UpdateRemotePersonalSitePages(Microsoft.Office.Server.Administration.UserProfileApplication.PersonalSitePagesRemoteStatus remoteStatus)
	{
	}

	public void UpdateYammerSwitch(bool activateYammer)
	{
	}

	internal static bool IsAvailable(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsCompatibleDatabaseSchema(Microsoft.Office.Server.UserProfiles.ProfilePropertyData propertyData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetMySitePortalUrl(SPUrlZone zone, SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetMySitePortalUrl(SPUrlZone zone, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetPreviousMySitePortalUrl(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetPreviousMySitePortalUrl(string url, Guid partitionID)
	{
	}

	internal int GetMySiteHostCompatibilityLevel(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool MySiteHostMicrofeedEnabled(Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetMySiteEmailSenderName(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetSearchCenterUrl(SPUrlZone zone, SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetSearchCenterUrl(SPUrlZone zone, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckUserAccess(SPServiceContext serviceContext, Microsoft.Office.Server.Administration.UserProfileApplicationUserRights rights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckUserAccess(Guid partitionID, Microsoft.Office.Server.Administration.UserProfileApplicationUserRights rights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void DemandUserAccess(SPServiceContext serviceContext, Microsoft.Office.Server.Administration.UserProfileApplicationUserRights rights)
	{
	}

	internal void DemandUserAccess(Guid partitionID, Microsoft.Office.Server.Administration.UserProfileApplicationUserRights rights)
	{
	}

	internal SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> GetUserAcl(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetUserAcl(Guid partitionID, SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> acl)
	{
	}

	internal void SetMySiteReaders(Guid partitionID, string readers)
	{
	}

	internal void SetSearchCenterUrl(string searchCenterUrl, Guid partitionID)
	{
	}

	internal void SetPeopleResultsScope(int peopleResultsScope, Guid partitionID)
	{
	}

	internal void SetDocumentResultsScope(int documentResultsScope, Guid partitionID)
	{
	}

	internal int GetDocumentResultsScope(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetDocumentResultsScope(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetPeopleResultsScope(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetPeopleResultsScope(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetMySitePortalUrl(string hostUrl, Guid partitionID)
	{
	}

	internal void SetMySiteEmailSenderName(string name, Guid partitionID)
	{
	}

	internal bool GetNewsFeedEnabled(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetNewsFeedEnabled(bool enable, Guid partitionID)
	{
	}

	internal bool GetMigrateO14ActivitiesEnabled(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetMigrateO14ActivitiesEnabled(bool enable, Guid partitionID)
	{
	}

	internal bool GetMySiteMicroblogEMailsEnabled(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetMySiteMicroblogEMailsEnabled(bool enable, Guid partitionID)
	{
	}

	internal bool GetMySitesPublicEnabled(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetMySitesPublicEnabled(bool enable, Guid partitionID)
	{
	}

	internal bool GetAccessDelegationOnMySiteCleanupEnabled(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetAccessDelegationOnMySiteCleanupEnabled(bool enable, Guid partitionID)
	{
	}

	internal string GetSecondaryMySiteOwner(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetSecondaryMySiteOwner(string secondaryMySiteOwner, Guid partitionID)
	{
	}

	internal bool GetSecondaryMySiteAdminEnabled(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetSecondaryMySiteAdminEnabled(bool enable, Guid partitionID)
	{
	}

	internal string GetSecondaryMySiteAdmin(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetSecondaryMySiteAdmin(string secondaryMySiteAdmin, Guid partitionID)
	{
	}

	internal void SetProfileAdminCheckCache()
	{
	}

	internal void FlushProfileAdminCheckCache()
	{
	}
}
