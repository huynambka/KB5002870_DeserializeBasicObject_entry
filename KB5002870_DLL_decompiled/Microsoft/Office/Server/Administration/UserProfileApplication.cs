using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Administration;

[Guid("E8D3228E-3EED-4466-925B-C10D2EC25613")]
internal sealed class UserProfileApplication : SPIisWebServiceApplication, IBackupRestore
{
	internal enum ILMInstallStage
	{
		Complete = 5,
		ILM = 2,
		ILMMA = 3,
		MIISPostDatabase = 1,
		MIISPreDatabase = 0,
		MOSSMA = 4
	}

	[Guid("160105E3-499B-439c-B62A-1F8B6A77F94E")]
	internal class LanguageSynchronizationJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
	{
		public override SPSchedule DefaultSchedule
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public override string JobDescription
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public override string JobDisplayName
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public LanguageSynchronizationJob()
		{
		}

		internal LanguageSynchronizationJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
		{
		}

		public override void Execute()
		{
		}
	}

	[Flags]
	public enum PersonalSitePagesRemoteStatus
	{
		CloudStorage = 1,
		DisableHybridAppLauncher = 4,
		DisableSiteCreationOnlineTooltip = 8,
		EnableOneDriveDefaultToCloud = 0x20,
		None = 0,
		SitesPage = 2
	}

	internal const string SPDataAccess = "SPDataAccess";

	internal const string ServiceVirtualPath = "ProfileService.svc";

	internal bool SynchronizationRunStopping;

	internal const string V12ID = "84F4E554-5D34-4c29-9E7E-9D4075971819";

	internal bool isInitialDataPopulated;

	public bool ActiveDirectoryImportClearFilteredUserCreationsFromRetries
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int ActiveDirectoryImportDcTimeoutInMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int ActiveDirectoryImportDefragIncrement
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int ActiveDirectoryImportDefragThresholdInMilliseconds
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int ActiveDirectoryImportFailedRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int ActiveDirectoryImportFailedRetryThreshold
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int ActiveDirectoryImportOUFilterExpirationDays
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SPEncryptedString ActiveDirectoryImportPassPhrase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override SPNamedCentralAdministrationRights[] AdministrationAccessRights
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Guid ApplicationClassId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override Version ApplicationVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool AutoProvisionMySiteHost
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string ChangeJobSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.ConfigPropertyItems ConfigPropertyItems
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int ContinousSyncRunInterval
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public uint DaysWorthOfActivityFeedsToKeep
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
		set
		{
		}
	}

	internal long DbCachePollFrequncy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal long DbCacheRetentionPeriod
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int DefaultCollationId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override string DefaultEndpointName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool DisableAddCommentWebService
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool DisableProfileCreationWebServicesForTenants
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool DisableProfilePictureMigration
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int DocumentsFollowingLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FIMWebClientTimeOut
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheLastModifiedTimeTtlDeltaHours
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheLookupTimeoutMs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheMaxPostLength
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheMaxPostMentions
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheMaxPostTags
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheObjectCountLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool FeedCacheRefPostsAsync
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheRemoteFarmRepopulationIntervalMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheRoomForGrowth
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheSPRequestsPerMention
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int FeedCacheTTLHours
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal static Guid HybridPersonalSiteLinksListId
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
		set
		{
		}
	}

	internal SPEncryptedString ILMPassword
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string ILMUserName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IgnoreIsActiveFlag
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected override string InstallPath
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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
		set
		{
		}
	}

	internal bool IsCrossForestADImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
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

	internal bool IsSyncDBInitialized
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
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
		set
		{
		}
	}

	public bool IsUsersOnlyILMImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override SPAdministrationLink ManageLink
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int MaxSynchronizationRunRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal byte[] MiisSyncDBEncryptionKey
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal static string MySiteEmailFontStyle
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool NetBIOSDomainNamesEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool NoILMUsed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal SecurityIdentifier OldAppPoolAccount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal List<Guid> PartitionIDs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int PeopleFollowingLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int PerfmonInstanceHandle
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Guid PersonalSiteLinksListId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Guid PersonalizationLinksListId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.ProfileDatabase ProfileDatabase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int ProfileImportThreadCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal static Version ProfileServiceBackwardsCompatibleVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Version ProfileServiceVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override SPAdministrationLink PropertiesLink
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Guid PublishedLinksListId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int PurgeNonimportedObjects
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public PersonalSitePagesRemoteStatus RemotePersonalSitePages
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool SecTrimCacheEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SecTrimCacheMaxCacheTTLMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SecTrimCacheMaxNumberOfDataItems
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SecTrimCacheMaxRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SecTrimCacheNonAuthoritativeAccessTTLMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SecTrimCacheThrottledTTLMinutes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SecTrimMaxNumberOfSocialUrls
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool SecTrimOptimizationsEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Guid Secret
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int SitesFollowingLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool SkipBDCImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Microsoft.Office.Server.Administration.SocialDatabase SocialDatabase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Version SocialServiceBackwardsCompatibleVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Version SocialServiceVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int StartPostImportProcessing
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPObjectStatus Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid SyncServiceInstanceId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Microsoft.Office.Server.Administration.SynchronizationDatabase SynchronizationDatabase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.TenantManager TenantManager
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
		set
		{
		}
	}

	protected override string VirtualPath
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool WasCreated
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool YammerEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public void RegisterMicroblogUsageProvider()
	{
	}

	public void UnregisterMicroblogUsageProvider()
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

	internal SqlSession GetProfileDatabaseSqlSession(out string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<Microsoft.Office.Server.UserProfiles.SqlSessionSchemaPair> GetProfileDatabaseSqlSessions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsFlightEnabled(ExpFeatureId featureId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string GetProfileImportClientMode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ClearPartitionProperties(Guid partitionID)
	{
	}

	internal bool TryGetPartitionIDFromSynchronizationOU(string synchronizationOU, out Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void SetAccessControl(SPIisWebServiceApplicationSecurity security)
	{
	}

	public override SPIisWebServiceApplicationSecurity GetAccessControl()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void SetAdministrationAccessControl(SPCentralAdministrationSecurity security)
	{
	}

	protected override bool MigrateUserAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool MigrateGroupAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void MigrateFormsLegacyUsersToFormsClaims()
	{
	}

	public static Microsoft.Office.Server.Administration.UserProfileApplication Create(string name, Microsoft.Office.Server.Administration.UserProfileService service, SPIisWebServiceApplicationPool appPool, SPDatabaseParameters profileDatabaseParameters, SPDatabaseParameters synchronizationDatabaseParameters, SPDatabaseParameters socialDatabaseParameters, SPPartitionOptions partitionOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static Microsoft.Office.Server.Administration.UserProfileApplication Create(string name, Microsoft.Office.Server.Administration.UserProfileService service, SPIisWebServiceApplicationPool appPool, SPDatabaseParameters profileDatabaseParameters, SPDatabaseParameters synchronizationDatabaseParameters, SPDatabaseParameters socialDatabaseParameters, SPPartitionOptions partitionOptions, SPServer ilmMachine)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetPersistedV12Properties(IDictionary<string, object> properties)
	{
	}

	protected override void OnDependentProcessIdentityChanged()
	{
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
	}

	public override void Provision()
	{
	}

	public override void Unprovision(bool deleteData)
	{
	}

	public override void Delete()
	{
	}

	internal void Update(string name, SPIisWebServiceApplicationPool appPool, string syncMachineName, SPDatabaseParameters profileDatabaseParameters, SPDatabaseParameters synchronizationDatabaseParameters, SPDatabaseParameters socialDatabaseParameters)
	{
	}

	public override void Update()
	{
	}

	public void StartImport(bool fFull)
	{
	}

	public void StartImport(bool fFull, string connectionName)
	{
	}

	public void StopImport()
	{
	}

	internal void PrepareForFirstFullImport(bool cleanupDNLookup)
	{
	}

	internal SPSiteAdministration GetCentralAdminSite()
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

	internal static Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights GetPeopleCrawlAdminOverrideRights(Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights rights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CheckTenantAdminAccess(Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights rights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void DemandAdministrationAccess(Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights rights)
	{
	}

	internal static Microsoft.Office.Server.Administration.UserProfileApplicationAdminRights GetAdminOverrideRights(Microsoft.Office.Server.Administration.UserProfileApplicationUserRights userRights)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> GetUserAcl(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetUserAcl(Guid partitionID, SPAcl<Microsoft.Office.Server.Administration.UserProfileApplicationUserRights> acl)
	{
	}

	internal static TaxonomySession GetTaxonomySession(Guid partitionID, SPServiceApplicationProxyGroup proxyGroup)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetMySitePortalUrl(string url, SPServiceContext serviceContext)
	{
	}

	internal void SetMySitePortalUrl(string url, Guid partitionID)
	{
	}

	public string GetMySitePortalUrl(SPUrlZone zone)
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

	internal void SetSearchCenterUrl(string url, SPServiceContext serviceContext)
	{
	}

	internal void SetSearchCenterUrl(string url, Guid partitionID)
	{
	}

	public string GetSearchCenterUrl(SPUrlZone zone)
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

	public void SetSynchronizationMachine(string strSyncMachineAddress, Guid profileSyncInstanceId, string ilmUserNameInput, SecureString securePassword)
	{
	}

	public void SetSynchronizationMachine(string strSyncMachineAddress, Guid profileSyncInstanceId, string ilmUserNameInput, string ilmPasswordInput)
	{
	}

	internal bool RestartSynchronizationService()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void StartILMProfileSynchronizationJob()
	{
	}

	internal bool StartSynchronizationServiceSetupTimer(string strSyncMachineAddress)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void StopSynchronizationService()
	{
	}

	public void ResetSynchronizationMachine()
	{
	}

	public void ResetSynchronizationDatabase()
	{
	}

	internal bool DoesILMServiceExists()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Administration.ProfileSynchronizationServiceInstance GetILMService()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ResetILMFlags()
	{
	}

	public string RetriveValidILMMachineName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void RemoveSynchronizationService()
	{
	}

	internal string DumpSynchronizationStatusToFile()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void TriggerPostSyncOperations()
	{
	}

	internal void SetupResourceManagementDll()
	{
	}

	internal bool SynchronizationPostProcessing(bool fCompleteRun)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void MarkNonimportedObjectsForDeletion()
	{
	}

	internal T GetJob<T>() where T : Microsoft.Office.Server.Administration.UserProfileApplicationJob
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

	internal void SetMySiteHost(SPSite siteMySiteHost)
	{
	}

	internal void SetMySiteHost(SPSite siteMySiteHost, string personalSiteDefaultInclusion, SiteNameFormat nameFormat)
	{
	}

	internal void SetMySiteHost(Guid partitionID, SPSite siteMySiteHost, SPPrefix personalSitePrefix, SiteNameFormat nameFormat)
	{
	}

	internal void SetMySiteHost(SPSite siteMySiteHost, string personalSiteDefaultInclusion, Guid partitionID, SiteNameFormat nameFormat)
	{
	}

	internal static void CreatePersonalSiteQuotaTemplate()
	{
	}

	internal string NormalizeConnectionSynchronizationOU(string connectionSynchronizationOU)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string NormalizeConnectionSynchronizationOU(string connectionSynchronizationOU, bool throwIfNoOU)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool UpdateCreateSyncConnection(string connectionName, string connectionForestName, string connectionDomain, string connectionUserName, SecureString connectionPassword, string connectionServerName, int connectionPort, bool connectionUseSSL, bool connectionUseDisabledFilter, string connectionNamingContext, string connectionSynchronizationOU, string connectionClaimProviderTypeValue, string connectionClaimProviderIdValue, string adClaimIDMapAttribute, bool connectionFilterOutUnlicensed)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RemoveOUFromSyncConnection(string connectionName, string connectionDomain, string connectionUserName, SecureString connectionPassword, string connectionNamingContext, string connectionSynchronizationOU)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Guid GetObjectGuid(string server, int portNumber, string namingContext, string domain, string userName, SecureString securePassword, bool fUseSSL)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool UpdateSyncConnectionCredentials(string connectionName, string connectionUserName, SecureString connectionPassword)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void RemoveTenant(Guid rawPartitionId)
	{
	}

	internal Microsoft.Office.Server.UserProfiles.ProfilePropertyData GetProperties(bool skipPartitionIds = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static DataTable GetTvpProfileExportItems()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static DataTable GetTvpProfileFailedItems()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void EnableActiveDirectoryImportJob()
	{
	}
}
