using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using AbsBlobStore;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("3D4F5451-1735-48bb-B920-76C1EC240B1D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPContentDatabase : SPDatabase, IDatabaseSnapshotRestore, IMigratable, ISPWorkItemHost
{
	private class SPDependantWebApplications : SPPersistedDependencyCollection<SPWebApplication>
	{
		public SPDependantWebApplications(SPContentDatabase database)
			: base((SPPersistedObject)database)
		{
		}
	}

	private class ScopeInfoWithItems : SPSite.ScopeInfo
	{
		public Guid? ItemId;

		public Guid? ParentId;
	}

	private enum RowSetColumns
	{
		Id,
		SubscriptionId,
		HostHeader,
		FullUrl,
		BitFlags,
		Restorable,
		DeletionTime,
		AppSiteDomainPrefix,
		SubscriptionName,
		AppSiteDomainId,
		SiteUrls,
		SourceSiteId,
		RedirectUrl
	}

	private enum SiteDeletionRequestFields
	{
		Min = 0,
		DeletionId = 0,
		SubscriptionId = 1,
		FullUrl = 2,
		HostHeader = 3,
		BitFlags = 4,
		Max = 5
	}

	internal const int DefaultWarningSiteCount = 2000;

	internal const int DefaultMaxSiteCount = 5000;

	internal const int DefaultConcurrentSiteUpgradeSessionLimit = 10;

	internal const int PagingFeaturesNotUsed = -1;

	internal const int m_DatabaseCacheValidityPeriod = 60;

	internal const int m_CacheBackoffRange = 30;

	private const string c_sweepSyncChangeTokenKey = "_System_LastSweepSyncChangeToken";

	private const string c_profileSyncChangeTokenKey = "_System_LastProfileSyncChangeToken";

	private const string c_MembershipSyncChangeTokenKey = "_System_LastMembershipSyncChangeToken";

	private const string c_SkipOrphanCheckTimeKey = "_SkipOrphanCheck_Until_Time";

	private const string c_LogicalReadOnlyKey = "_LogicalReadOnly";

	private const string c_SkipDrainStreamUntilTomorrow = "_SkipDrainStreamUntilTomorrow";

	private const string c_SkipAbsLocatorValidationUntilTomorrow = "_SkipAbsLocatorValidationStreamUntilTomorrow";

	private const string c_UseNonClusterIndexForABSLocatorValidation = "_UseClusterIndexForABSLocatorDate";

	private const string c_groupSyncTimeKey = "_System_LastGroupSyncTime";

	private const string c_profileSyncTimeKey = "_System_LastProfileSyncTime";

	private const string c_languageAndRegionSyncTimeKey = "_System_LastLanguageAndRegionSyncTime";

	private const string c_AbsLocatorPopulationEnabled = "_AbsLocatorPopulationEnabled";

	private const string c_StartDrainingtoAbs = "_start_draintoabs_TimerJob";

	private const string c_EnableCompressionJob = "_EnableCompressionJob";

	private const string c_EnableDirectWriteToAbs = "_EnableDirectWriteToAbs";

	private const string c_EnableNonContentDirectWriteToAbs = "_EnableDirectNonContentWriteToAbs";

	private const string c_IncrementalBlobDeleteEnablePopulateDeadBlobs = "IncrementalBlobDelete_EnablePopulateDeadBlobs";

	private const string c_IncrementalBlobDeleteEnableTimerJob = "IncrementalBlobDelete_EnableTimerJob";

	private const string c_IncrementalBlobDeleteEnableDeadBlobDeletion = "IncrementalBlobDelete_EnableDeadBlobDeletion";

	private const string c_IncrementalBlobDeleteBatchSize = "IncrementalBlobDelete_BatchSize";

	private const string c_IncrementalBlobDeleteEval1PeriodDays = "IncrementalBlobDelete_Eval1PeriodDays";

	private const string c_IncrementalBlobDeleteKeepSkippedBlobs = "IncrementalBlobDelete_KeepSkippedBlobs";

	private const string c_IncrementalBlobDeleteIncludeSiteIds = "IncrementalBlobDelete_IncludeSiteIds";

	private const string c_IncrementalBlobDeleteExcludeSiteIds = "IncrementalBlobDelete_ExcludeSiteIds";

	private const string c_absAltCredSourceLocator = "_AbsAltCredSourceLocator";

	private const string c_ReadFromDatabaseAbsCredentialsExpiration = "_ReadFromDatabaseAbsCredentialsExpiration";

	private const char c_AbsCredUrisDelimiter = ';';

	private const string c_OdbMoveExpiration = "_OdbExp";

	private const string c_OdbMoveUris = "_OdbUri";

	private const string c_AbsAltCredUriKeyDelimiter = ";";

	private const string c_AbsAltCredUriKeyPrefix = "_AbsAltCred";

	private const string c_AbsAltCredMappingKeyPrefix = "_AbsAltMappedCred";

	private const int c_WaitCopyBlobJobFinished = 8;

	private const int AbsAlternateCredsExpiryBufferHours = 1;

	private const string c_AbsValidateBlobsFixModeKey = "_AbsLocatorValidationFixMode";

	private const string c_AbsLastCleanRunForValidateBlobs = "_AbsLastCleanRunForValidateBlobs";

	private const string c_AbsValidateBlobsDeleteModeKey = "_AbsLocatorValidationDeleteMode";

	private const string SavedCrawlTimeProperty = "_System_LastCrawlTime";

	private const string SavedChangeTokenProperty = "_System_LastChangeToken";

	private const string c_sDatabaseInformationCollectionId = "RbsCollectionId";

	private const string c_sDatabaseInformationProvider = "RbsProvider";

	private const string c_sDatabaseInformationRbsEnabled = "RbsEnabled";

	private const string sqlstrGetSites = "\r\n            IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SubscriptionId'))\r\n            BEGIN            \r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SiteGroupId'))\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SiteGroupId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, NULL, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ";

	private const string sqlstrGetSitesRB = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[AllSites]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='AppHostHeader'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam                    \r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='RedirectUrl'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SubscriptionName'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, NULL, NULL, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END                    \r\n            ";

	private const string sqlGradualDeleteSitesStr = "\r\n            DECLARE Delete_Sites_Cursor CURSOR LOCAL FAST_FORWARD READ_ONLY FOR\r\n            SELECT\r\n                GuidValue\r\n            FROM\r\n                @SiteIds\r\n            DECLARE @siteId UNIQUEIDENTIFIER\r\n            OPEN Delete_Sites_Cursor\r\n            FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId;\r\n            WHILE @@FETCH_STATUS = 0\r\n            BEGIN\r\n                EXEC proc_DeleteSiteAsync @siteId, 0, 1\r\n                FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId\r\n            END\r\n            CLOSE Delete_Sites_Cursor\r\n            DEALLOCATE Delete_Sites_Cursor";

	private const string cs_HighActivityLockName = "HighActivityLock";

	private SPReaderWriterLock m_cache_lock = new SPReaderWriterLock("SPContentDatabase DatabaseInfo Cache");

	private SPReaderWriterLock m_provision_lock = new SPReaderWriterLock("SPContentDatabase New SQL Collation Provisioning Lock");

	private DateTime m_LastCacheTime = DateTime.UtcNow.AddSeconds(new Random().Next(30) - 60);

	private bool m_CachedResult;

	private int m_nCurrentSiteCount = -1;

	private SPWebApplication m_WebApplication;

	private Guid m_DatabaseId = Guid.Empty;

	private int m_PartitionBucketId = -1;

	private string m_AlternateAccessMappingXml;

	private uint? m_ConcurrentSiteUpgradeSessionLimit;

	[Persisted(PersistedAttributeDemoteType.Demote)]
	private int m_nWarningSiteCount;

	[Persisted(PersistedAttributeDemoteType.Demote)]
	private int m_nMaximumSiteCount;

	[Persisted]
	private SPServiceInstance m_SearchServiceInstance;

	[Persisted]
	private SPTimerServiceInstance m_preferredTimerServiceInstance;

	[Persisted]
	private SPRemoteBlobStorageSettings m_rbsSettings;

	[Persisted]
	private DateTime m_restoredTimeForReplicaId;

	[Persisted]
	private DateTime m_restoredTime = DateTime.MinValue;

	[Persisted]
	private List<SPMaintenanceWindow> m_maintenanceWindows;

	[Persisted(PersistedAttributeDemoteType.Demote)]
	private SPContentDatabaseExtensionCollection m_databaseExtensions;

	[Persisted]
	private int m_PostRegisterFixupFlags;

	[Persisted]
	private bool m_InUpgradeSession;

	private bool m_IsAttachedToFarm = true;

	private bool m_ExistsInFarm = true;

	private int m_addFlags;

	private static bool? m_ShouldUseDboAccount = null;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private bool? _enableDirectWriteToAbs;

	private bool? _enableNonContentDirectWriteToAbs;

	internal static readonly Guid AbsAltCredTouchSourceKillSwitch = new Guid("b705cfa8-5f7e-42e4-bebd-7aba6c170a25");

	private DateTime? _ReadFromDatabaseAbsCredentialsExpiration;

	private ConcurrentDictionary<string, DateTime> readAbsCredentialsExpirationBySiteIdCache = new ConcurrentDictionary<string, DateTime>();

	private ConcurrentDictionary<string, List<Uri>> _absAltCredUriLocatorMap = new ConcurrentDictionary<string, List<Uri>>();

	private ConcurrentDictionary<string, string> _absAltCredSourceDestinationMap = new ConcurrentDictionary<string, string>();

	private ConcurrentDictionary<string, List<Uri>> readAbsCredentialsUrisBySiteIdCache = new ConcurrentDictionary<string, List<Uri>>();

	private string _absValidateBlobsFixModeValue;

	private DateTime? _absLastCleanRunForValidateBlobs = null;

	private string _absValidateBlobsDeleteModeValue;

	private SPSiteMasterManager m_SiteMasterManager;

	private static readonly Guid SupportsSiteDepartmentIdKillSwitch = new Guid("CFFCFBEA-4825-48A8-AC30-D68C2F041341");

	private static readonly Guid SupportsWebFlags2KillSwitch = new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B");

	private static readonly Guid SPChangeItemKillSwitch = new Guid("93d27ab1-4e50-450a-a2c8-980f15fb0bac");

	private static readonly Guid SerializeDeepChangeKillSwitch = new Guid("9CE52362-EA53-4E33-8CCF-23602F5BBEC7");

	private static Guid ThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

	private static Guid EnableEmitItemsInGroupCrawlKillSwitchId = new Guid("636c70ff-b636-4286-b4a0-fc10a61fd072");

	private static string sqlGetTenantAdminSites = "\r\n            IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]')))\r\n            BEGIN            \r\n                exec sp_executesql N'SELECT S.Id, S.BitFlags FROM Sites AS S WHERE S.BitFlags & " + 134217728u + " > 0'\r\n            END\r\n            ";

	private int g_WaitOfflineStatus = 5000;

	private static Guid shrinkHarderForSqlAzure = new Guid("8c651020-0650-40cd-b7b6-387d2fcbe24d");

	private static readonly Guid shrinkForSqlAzure = new Guid("e1a04d71-2135-42bd-be9d-f082d6d6458a");

	private Dictionary<string, string> Details => m_Details.Value;

	internal static bool ContentDBShouldUseDboAccount
	{
		get
		{
			if (!m_ShouldUseDboAccount.HasValue)
			{
				bool keyExists = false;
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					try
					{
						using (Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEFarmCredentials, writable: true))
						{
							keyExists = true;
						}
					}
					catch (SecurityException)
					{
					}
				});
				ULS.SendTraceTag(4466832u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPDatabase.ShouldUseDboAccount(): return {0}", keyExists.ToString(CultureInfo.InvariantCulture));
				m_ShouldUseDboAccount = keyExists;
			}
			return m_ShouldUseDboAccount.Value;
		}
	}

	internal override bool ShouldUseDboAccount
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("2d642334-6979-43ce-90ab-572e204c23ab"), "11/10/2017", "ShouldUseDboAccount for non-content dbs"))
			{
				return base.ShouldUseDboAccount;
			}
			return ContentDBShouldUseDboAccount;
		}
	}

	public bool CanBeProcessedByTimerJobs => m_CachedResult = SPContentDatabaseLockManager.CheckCanProcessContentDatabase(this, elevatedLogging: false);

	internal int AddFlags
	{
		get
		{
			return m_addFlags;
		}
		set
		{
			m_addFlags = value;
		}
	}

	public bool IsAttachedToFarm => m_IsAttachedToFarm;

	public bool ExistsInFarm => m_ExistsInFarm;

	public new string Server => base.ServiceInstance.NormalizedDataSource;

	public SPServiceInstance SearchServiceInstance
	{
		get
		{
			return m_SearchServiceInstance;
		}
		set
		{
			m_SearchServiceInstance = value;
		}
	}

	public SPTimerServiceInstance PreferredTimerServiceInstance
	{
		get
		{
			return m_preferredTimerServiceInstance;
		}
		set
		{
			m_preferredTimerServiceInstance = value;
		}
	}

	internal override SqlPartitionKey PartitionKey
	{
		get
		{
			SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(Guid.Empty, Guid.Parse("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF"));
			sqlPartitionKey.PartitionType = SqlPartitionType.Unspecified;
			return sqlPartitionKey;
		}
	}

	internal override bool SecurityOnOperationCheck => true;

	public override string TypeName => SPResource.GetString("ContentDatabaseTypeName");

	public int CurrentSiteCount
	{
		get
		{
			if (!m_IsAttachedToFarm)
			{
				return UnattachedSiteCount();
			}
			if (m_nCurrentSiteCount == -1)
			{
				SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
				m_nCurrentSiteCount = GetSiteCountFromDb(internalSiteMapProviderDatabase);
			}
			return m_nCurrentSiteCount;
		}
	}

	internal Guid DatabaseId
	{
		get
		{
			if (m_DatabaseId == Guid.Empty)
			{
				try
				{
					string databaseInformation = GetDatabaseInformation("Id");
					if (databaseInformation != null)
					{
						m_DatabaseId = new Guid(databaseInformation);
					}
				}
				catch (FormatException)
				{
				}
			}
			return m_DatabaseId;
		}
		set
		{
			if (value != Guid.Empty)
			{
				SetDatabaseInformation("Id", value.ToString());
			}
			m_DatabaseId = value;
		}
	}

	internal int PartitionBucketId
	{
		get
		{
			return m_PartitionBucketId;
		}
		set
		{
			m_PartitionBucketId = value;
		}
	}

	internal string AlternateAccessMappingXml
	{
		get
		{
			if (m_AlternateAccessMappingXml == null)
			{
				m_AlternateAccessMappingXml = GetDatabaseInformation("AlternateAccessMappingXml");
			}
			return m_AlternateAccessMappingXml;
		}
		set
		{
			SetDatabaseInformation("AlternateAccessMappingXml", value);
			m_AlternateAccessMappingXml = value;
		}
	}

	public uint ConcurrentSiteUpgradeSessionLimit
	{
		get
		{
			if (!m_ConcurrentSiteUpgradeSessionLimit.HasValue)
			{
				try
				{
					string databaseInformation = GetDatabaseInformation("ConcurrentSiteUpgradeSessionLimit");
					m_ConcurrentSiteUpgradeSessionLimit = uint.Parse(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
			}
			return m_ConcurrentSiteUpgradeSessionLimit.Value;
		}
		set
		{
			SetDatabaseInformation("ConcurrentSiteUpgradeSessionLimit", value.ToString(CultureInfo.InvariantCulture));
			m_ConcurrentSiteUpgradeSessionLimit = value;
		}
	}

	public string LastSweepSyncChangeToken
	{
		get
		{
			return GetDatabaseInformation("_System_LastSweepSyncChangeToken");
		}
		set
		{
			SetDatabaseInformation("_System_LastSweepSyncChangeToken", value);
		}
	}

	public string LastProfileSyncChangeToken
	{
		get
		{
			return GetDatabaseInformation("_System_LastProfileSyncChangeToken");
		}
		set
		{
			SetDatabaseInformation("_System_LastProfileSyncChangeToken", value);
		}
	}

	public string LastMembershipSyncChangeToken
	{
		get
		{
			return GetDatabaseInformation("_System_LastMembershipSyncChangeToken");
		}
		set
		{
			SetDatabaseInformation("_System_LastMembershipSyncChangeToken", value);
		}
	}

	public bool SkipOrphanCheck
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("_SkipOrphanCheck_Until_Time");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				try
				{
					DateTime dateTime = Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
					return DateTime.UtcNow <= dateTime;
				}
				catch (FormatException)
				{
				}
			}
			return false;
		}
		set
		{
			string value2 = (value ? DateTime.UtcNow.AddHours(20.0) : DateTime.MinValue).ToString(CultureInfo.InvariantCulture);
			SetDatabaseInformation("_SkipOrphanCheck_Until_Time", value2);
		}
	}

	public override bool IsReadOnly
	{
		get
		{
			if (!base.IsReadOnly)
			{
				return LogicalReadOnly;
			}
			return true;
		}
	}

	internal bool LogicalReadOnly
	{
		get
		{
			return !string.IsNullOrEmpty(GetDatabaseInformation("_LogicalReadOnly"));
		}
		set
		{
			SetDatabaseInformation("_LogicalReadOnly", value ? "1" : null);
			Update();
		}
	}

	internal bool SkipDrainInlineStreamUntilTomorrow
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("_SkipDrainStreamUntilTomorrow");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				string[] array = databaseInformation.Split(';');
				string text = array[0];
				try
				{
					DateTime dateTime = Convert.ToDateTime(text, CultureInfo.InvariantCulture);
					if (DateTime.UtcNow <= dateTime)
					{
						return true;
					}
					ULS.SendTraceTag(6416159u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining for Database {0} was skipped because it is being processed currently by another machine in the farm. Locked until {1}", Name, text);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(6416160u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining for Database {0} failed to translate the datetime {1} into a datetime format", Name, text);
				}
			}
			return false;
		}
		set
		{
			LockForDrain(value, 0L);
		}
	}

	internal DateTime SkipDrainInlineStreamExpires
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("_SkipDrainStreamUntilTomorrow");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				databaseInformation = databaseInformation.Split(';')[0];
				try
				{
					return Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
			}
			return DateTime.MinValue;
		}
	}

	internal DateTime SkipAbsLocatorValidationStreamExpires
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("_SkipAbsLocatorValidationStreamUntilTomorrow");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				databaseInformation = databaseInformation.Split(';')[0];
				try
				{
					return Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
			}
			return DateTime.MinValue;
		}
	}

	internal bool UseNonClusterIndexForABSLocatorValidation
	{
		get
		{
			if (!SupportsDefaultValueForAbsLocator)
			{
				return false;
			}
			string databaseInformation = GetDatabaseInformation("_UseClusterIndexForABSLocatorDate");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				try
				{
					return Convert.ToBoolean(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(19714703u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "We could not parse {0} into a boolean, so returning false", databaseInformation);
				}
			}
			return false;
		}
		set
		{
			string value2 = value.ToString(CultureInfo.InvariantCulture);
			SetDatabaseInformation("_UseClusterIndexForABSLocatorDate", value2);
		}
	}

	public DateTime LastGroupSyncTime
	{
		get
		{
			return GetLastSyncTime("_System_LastGroupSyncTime");
		}
		set
		{
			SetLastSyncTime("_System_LastGroupSyncTime", value);
		}
	}

	public DateTime LastProfileSyncTime
	{
		get
		{
			return GetLastSyncTime("_System_LastProfileSyncTime");
		}
		set
		{
			SetLastSyncTime("_System_LastProfileSyncTime", value);
		}
	}

	public DateTime LastLanguageAndRegionSyncTime
	{
		get
		{
			return GetLastSyncTime("_System_LastLanguageAndRegionSyncTime");
		}
		set
		{
			SetLastSyncTime("_System_LastLanguageAndRegionSyncTime", value);
		}
	}

	internal bool AbsLocatorPopulationEnabled
	{
		get
		{
			return GetBoolValue("_AbsLocatorPopulationEnabled", defaultvalue: true);
		}
		set
		{
			SetBoolValue("_AbsLocatorPopulationEnabled", value);
		}
	}

	internal bool DrainingToAbsTimerJobEnabled
	{
		get
		{
			return GetBoolValue("_start_draintoabs_TimerJob", defaultvalue: true);
		}
		set
		{
			SetBoolValue("_start_draintoabs_TimerJob", value);
		}
	}

	internal bool EnableCompressionJob
	{
		get
		{
			return GetBoolValue("_EnableCompressionJob", defaultvalue: false);
		}
		set
		{
			SetBoolValue("_EnableCompressionJob", value);
		}
	}

	internal bool EnableDirectWriteToAbs
	{
		get
		{
			if (!_enableDirectWriteToAbs.HasValue)
			{
				_enableDirectWriteToAbs = GetBoolValue("_EnableDirectWriteToAbs", defaultvalue: true);
			}
			return _enableDirectWriteToAbs.Value;
		}
		set
		{
			SetBoolValue("_EnableDirectWriteToAbs", value);
		}
	}

	internal bool EnableNonContentDirectWriteToAbs
	{
		get
		{
			if (!_enableNonContentDirectWriteToAbs.HasValue)
			{
				_enableNonContentDirectWriteToAbs = GetBoolValue("_EnableDirectNonContentWriteToAbs", defaultvalue: true);
			}
			return _enableNonContentDirectWriteToAbs.Value;
		}
		set
		{
			SetBoolValue("_EnableDirectNonContentWriteToAbs", value);
		}
	}

	internal bool IncrementalBlobDeleteEnablePopulateDeadBlobs
	{
		get
		{
			return GetBoolValue("IncrementalBlobDelete_EnablePopulateDeadBlobs", defaultvalue: false);
		}
		set
		{
			SetBoolValue("IncrementalBlobDelete_EnablePopulateDeadBlobs", value);
		}
	}

	internal bool IncrementalBlobDeleteEnableTimerJob
	{
		get
		{
			return GetBoolValue("IncrementalBlobDelete_EnableTimerJob", defaultvalue: true);
		}
		set
		{
			SetBoolValue("IncrementalBlobDelete_EnableTimerJob", value);
		}
	}

	internal bool IncrementalBlobDeleteEnableDeadBlobDeletion
	{
		get
		{
			return GetBoolValue("IncrementalBlobDelete_EnableDeadBlobDeletion", defaultvalue: false);
		}
		set
		{
			SetBoolValue("IncrementalBlobDelete_EnableDeadBlobDeletion", value);
		}
	}

	internal int IncrementalBlobDeleteBatchSize
	{
		get
		{
			return GetIntDatabaseInformation("IncrementalBlobDelete_BatchSize", 1000);
		}
		set
		{
			SetIntDatabaseInformation("IncrementalBlobDelete_BatchSize", value);
		}
	}

	internal int IncrementalBlobDeleteEval1PeriodDays
	{
		get
		{
			return GetIntDatabaseInformation("IncrementalBlobDelete_Eval1PeriodDays", 7);
		}
		set
		{
			SetIntDatabaseInformation("IncrementalBlobDelete_Eval1PeriodDays", value);
		}
	}

	internal bool IncrementalBlobDeleteKeepSkippedBlobs
	{
		get
		{
			return GetBoolValue("IncrementalBlobDelete_KeepSkippedBlobs", defaultvalue: false);
		}
		set
		{
			SetBoolValue("IncrementalBlobDelete_KeepSkippedBlobs", value);
		}
	}

	internal Guid[] IncrementalBlobDeleteIncludeSiteIds
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("IncrementalBlobDelete_IncludeSiteIds");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				return (from s in databaseInformation.Split(',')
					select Guid.Parse(s)).ToArray();
			}
			return null;
		}
		set
		{
			if (value != null && value.Any())
			{
				SetDatabaseInformation("IncrementalBlobDelete_IncludeSiteIds", string.Join(",", value.Select((Guid g) => g.ToString("D"))));
			}
			else
			{
				SetDatabaseInformation("IncrementalBlobDelete_IncludeSiteIds", null);
			}
		}
	}

	internal Guid[] IncrementalBlobDeleteExcludeSiteIds
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("IncrementalBlobDelete_ExcludeSiteIds");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				return (from s in databaseInformation.Split(',')
					select Guid.Parse(s)).ToArray();
			}
			return null;
		}
		set
		{
			if (value != null && value.Any())
			{
				SetDatabaseInformation("IncrementalBlobDelete_ExcludeSiteIds", string.Join(",", value.Select((Guid g) => g.ToString("D"))));
			}
			else
			{
				SetDatabaseInformation("IncrementalBlobDelete_ExcludeSiteIds", null);
			}
		}
	}

	internal string AbsAltCredSourceLocator
	{
		get
		{
			return GetDatabaseInformation("_AbsAltCredSourceLocator");
		}
		set
		{
			SetDatabaseInformation("_AbsAltCredSourceLocator", value);
		}
	}

	internal DateTime ReadFromDatabaseAbsCredentialsExpiration
	{
		get
		{
			if (!_ReadFromDatabaseAbsCredentialsExpiration.HasValue)
			{
				_ReadFromDatabaseAbsCredentialsExpiration = GetDateTimeValue("_ReadFromDatabaseAbsCredentialsExpiration", DateTime.MinValue);
			}
			return _ReadFromDatabaseAbsCredentialsExpiration.Value;
		}
		set
		{
			SetDateTimeValue("_ReadFromDatabaseAbsCredentialsExpiration", value);
		}
	}

	internal string AbsValidateBlobsFixMode
	{
		get
		{
			if (_absValidateBlobsFixModeValue == null)
			{
				_absValidateBlobsFixModeValue = GetDatabaseInformation("_AbsLocatorValidationFixMode");
			}
			return _absValidateBlobsFixModeValue;
		}
		set
		{
			if (Enum.TryParse<ValidateBlobsFixMode>(value, out var _))
			{
				ULS.SendTraceTag(22086173u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting [AbsValidateBlobsFixMode={0}] on [Database={1}]", value, Name);
				SetDatabaseInformation("_AbsLocatorValidationFixMode", value);
			}
		}
	}

	internal DateTime AbsLastCleanRunForValidateBlobs
	{
		get
		{
			if (!_absLastCleanRunForValidateBlobs.HasValue)
			{
				_absLastCleanRunForValidateBlobs = GetDateTimeValue("_AbsLastCleanRunForValidateBlobs", DateTime.MaxValue);
			}
			return _absLastCleanRunForValidateBlobs.Value;
		}
		set
		{
			if (value != AbsLastCleanRunForValidateBlobs && (AbsLastCleanRunForValidateBlobs == DateTime.MaxValue || value == DateTime.MaxValue))
			{
				SetDateTimeValue("_AbsLastCleanRunForValidateBlobs", value);
				_absLastCleanRunForValidateBlobs = value;
			}
		}
	}

	internal string AbsValidateBlobsDeleteMode
	{
		get
		{
			if (_absValidateBlobsDeleteModeValue == null)
			{
				_absValidateBlobsDeleteModeValue = GetDatabaseInformation("_AbsLocatorValidationDeleteMode");
			}
			return _absValidateBlobsDeleteModeValue;
		}
		set
		{
			if (Enum.TryParse<ValidateBlobsDeleteMode>(value, out var _))
			{
				ULS.SendTraceTag(36226658u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting [AbsValidateBlobsDeleteMode={0}] on [Database={1}]", value, Name);
				SetDatabaseInformation("_AbsLocatorValidationDeleteMode", value);
			}
		}
	}

	public DateTime LastSearchCrawlSyncTime
	{
		get
		{
			DateTime result = DateTime.MinValue;
			string databaseInformation = GetDatabaseInformation("_System_LastCrawlTime");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				long result2 = 0L;
				if (long.TryParse(databaseInformation, out result2))
				{
					result = new DateTime(result2, DateTimeKind.Utc);
				}
			}
			return result;
		}
		set
		{
			SetDatabaseInformation("_System_LastCrawlTime", value.ToUniversalTime().Ticks.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal int RemoteBlobStoreCollectionId
	{
		get
		{
			int result = 0;
			string databaseInformation = GetDatabaseInformation("RbsCollectionId");
			if (databaseInformation != null)
			{
				try
				{
					result = int.Parse(databaseInformation, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}
		set
		{
			string value2 = null;
			if (value != 0)
			{
				value2 = value.ToString(CultureInfo.InvariantCulture);
			}
			SetDatabaseInformation("RbsCollectionId", value2);
		}
	}

	internal string RemoteBlobStoreProviderName
	{
		get
		{
			string text = GetDatabaseInformation("RbsProvider");
			if (string.IsNullOrEmpty(text))
			{
				text = null;
			}
			return text;
		}
		set
		{
			string value2 = value;
			if (string.IsNullOrEmpty(value2))
			{
				value2 = null;
			}
			SetDatabaseInformation("RbsProvider", value2);
		}
	}

	internal bool RbsEnabled
	{
		get
		{
			string databaseInformation = GetDatabaseInformation("RbsEnabled");
			return !string.IsNullOrEmpty(databaseInformation);
		}
		set
		{
			SetDatabaseInformation("RbsEnabled", value ? "1" : null);
		}
	}

	internal DateTime LastModifiedTimeForSync
	{
		get
		{
			return m_restoredTimeForReplicaId;
		}
		set
		{
			if (value != DateTime.MinValue)
			{
				m_restoredTimeForReplicaId = value;
			}
		}
	}

	public DateTime RestoredTime
	{
		get
		{
			return m_restoredTime;
		}
		internal set
		{
			m_restoredTime = value;
		}
	}

	public List<SPMaintenanceWindow> MaintenanceWindows
	{
		get
		{
			if (m_maintenanceWindows == null)
			{
				m_maintenanceWindows = new List<SPMaintenanceWindow>();
			}
			return m_maintenanceWindows;
		}
	}

	public SPContentDatabaseExtensionCollection DatabaseExtensions
	{
		get
		{
			if (m_databaseExtensions == null)
			{
				if (IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote))
				{
					ULS.SendTraceTag(4532428u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "null database extensions - this is expected just after the register-spcontentdatabase and before the run of fix-up timer job.");
					if (PromoteProperties())
					{
						if (m_databaseExtensions == null)
						{
							ULS.SendTraceTag(4532429u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "property promotion succeeded but database extensions are still null. Assigning a new collection.");
							m_databaseExtensions = new SPContentDatabaseExtensionCollection();
						}
						else
						{
							ULS.SendTraceTag(4532430u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "property promotion succeeded and got the list of the database extensions.");
						}
						ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag.DatabaseExtensionsPromote);
					}
					else
					{
						ULS.SendTraceTag(4532431u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "property promotion failed, cannot get the list of database extensions, Assigning a new collection.");
						m_databaseExtensions = new SPContentDatabaseExtensionCollection();
					}
				}
				else
				{
					ULS.SendTraceTag(4532432u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "null database extensions, creating a new collection.");
					m_databaseExtensions = new SPContentDatabaseExtensionCollection();
				}
			}
			return m_databaseExtensions;
		}
	}

	internal int PostRegisterFixupFlags
	{
		get
		{
			return m_PostRegisterFixupFlags;
		}
		set
		{
			m_PostRegisterFixupFlags = value;
		}
	}

	private bool InUpgradeSession
	{
		get
		{
			return m_InUpgradeSession;
		}
		set
		{
			m_InUpgradeSession = value;
		}
	}

	public int WarningSiteCount
	{
		get
		{
			return m_nWarningSiteCount;
		}
		set
		{
			if (m_nWarningSiteCount != value)
			{
				m_nWarningSiteCount = value;
				Details["WarningSiteCount"] = Convert.ToString(value);
			}
		}
	}

	public int MaximumSiteCount
	{
		get
		{
			return m_nMaximumSiteCount;
		}
		set
		{
			if (m_nMaximumSiteCount != value)
			{
				m_nMaximumSiteCount = value;
				Details["MaximumSiteCount"] = Convert.ToString(value);
			}
		}
	}

	public override SPObjectStatus Status
	{
		get
		{
			return base.Status;
		}
		set
		{
			if (base.Status != value)
			{
				Details["Status"] = Convert.ToString(value);
				base.Status = value;
			}
		}
	}

	public override SPDatabaseServiceInstance FailoverServiceInstance
	{
		get
		{
			return base.FailoverServiceInstance;
		}
		set
		{
			if (base.FailoverServiceInstance != value)
			{
				if (value != null)
				{
					Details["FailoverServiceInstance"] = value.DisplayName;
				}
				else
				{
					Details["FailoverServiceInstanceSetToNull"] = "true";
				}
				base.FailoverServiceInstance = value;
			}
		}
	}

	public SPWebApplication WebApplication
	{
		get
		{
			if (m_WebApplication == null)
			{
				SPDependantWebApplications sPDependantWebApplications = new SPDependantWebApplications(this);
				int num = 0;
				foreach (SPWebApplication item in sPDependantWebApplications)
				{
					num++;
					m_WebApplication = item;
				}
			}
			if (m_WebApplication != null && m_WebApplication.ConfigurationDatabase != null)
			{
				return (SPWebApplication)m_WebApplication.ConfigurationDatabase.GetObject(m_WebApplication.Id);
			}
			if (m_WebApplication == null)
			{
				SPWebService contentService = SPWebService.ContentService;
				if (contentService != null)
				{
					foreach (SPWebApplication webApplication in contentService.WebApplications)
					{
						if (webApplication.ContentDatabases[base.Id] != null)
						{
							ULS.SendTraceTag(5863194u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database {0} with Id {1} has no dependency on any web application but in the ContentDatabases collection of web application {2}.", Name, base.Id, webApplication.Name);
							m_WebApplication = webApplication;
							break;
						}
					}
				}
			}
			return m_WebApplication;
		}
		internal set
		{
			if (m_WebApplication != value)
			{
				m_WebApplication = value;
				Details["WebApplication"] = ((m_WebApplication != null) ? m_WebApplication.DisplayName : "null");
			}
		}
	}

	public SPChangeToken CurrentChangeToken => new SPChangeToken(this, readOnlyIntent: false);

	public SPSiteCollection Sites => GetSites(SPUrlZone.Default);

	internal bool IsSiteRestoreCapable
	{
		get
		{
			Version schemaVersion = SchemaVersion;
			Version version = new Version("4.1.1.0");
			if (schemaVersion >= version)
			{
				return true;
			}
			return false;
		}
	}

	internal Version SchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("6333368D-85F0-4EF5-8241-5252B12B2E50")];
		}
	}

	internal Version Phase2SequenceSchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("1A707EF5-45B2-4235-9327-021E5F9B8BB0")];
		}
	}

	internal SPSqlSchema Schema => SPSqlSchema.GetSchemaForVersion(SchemaVersion);

	internal Version StoredProceduresSchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("980ACB89-1B99-4E1F-A039-187CAD928276")];
		}
	}

	internal bool SupportsNextBSNAllocated
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.63.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.52.0");
			}
			return false;
		}
	}

	internal bool SupportsDocVersionEvents
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.50.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.33.0");
			}
			return false;
		}
	}

	internal bool SupportsDocVersionEventsImportExport => StoredProceduresSchemaVersion >= new Version("16.0.41.0");

	internal bool SupportsComments
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.139.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.246.0");
			}
			return false;
		}
	}

	internal bool SupportsCommentsImportExport
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.150.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.274.0");
			}
			return false;
		}
	}

	internal bool SupportsDynamicClaims
	{
		get
		{
			bool flag = SchemaVersion >= new Version("16.0.45.0");
			bool result = StoredProceduresSchemaVersion >= new Version("16.0.30.0");
			if (flag)
			{
				return result;
			}
			return false;
		}
	}

	internal bool SupportsNewETagComputation => SchemaVersion >= new Version("16.0.37.0");

	internal bool SupportsDeferSiteDeleteEvent => StoredProceduresSchemaVersion >= new Version("16.0.76.0");

	internal bool SupportsPrefixSuffixForUniqueFileName => StoredProceduresSchemaVersion >= new Version("16.0.55.0");

	internal bool Supports_proc_DeleteAllSitesButV2 => StoredProceduresSchemaVersion >= new Version("16.0.34.0");

	internal bool Supports_proc_DeleteAllSitesButV3 => StoredProceduresSchemaVersion >= new Version("16.0.222.0");

	internal bool Supports_proc_GradualDeleteSites => StoredProceduresSchemaVersion >= new Version("16.0.32.0");

	internal bool SupportsItemLevelChangeLogQuery => StoredProceduresSchemaVersion >= new Version("16.0.81.0");

	internal bool SupportsChangeLogRecursiveAll => StoredProceduresSchemaVersion >= new Version("16.0.98.0");

	internal bool SupportsEventUrlUse
	{
		get
		{
			bool flag = SchemaVersion >= new Version("16.0.82.0");
			bool result = StoredProceduresSchemaVersion >= new Version("16.0.103.0");
			if (flag)
			{
				return result;
			}
			return false;
		}
	}

	internal bool Supports_proc_DelayedSiteDeletion => StoredProceduresSchemaVersion >= new Version("16.0.74.0");

	internal bool SupportsExtraETagChecks => StoredProceduresSchemaVersion >= new Version("16.0.17.0");

	internal bool SupportsRestoreSiteAsDeleted
	{
		get
		{
			bool flag = StoredProceduresSchemaVersion >= new Version("16.0.24.0");
			if (!flag)
			{
				ULS.SendTraceTag(23369563u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Unexpected, "SupportsRestoreSiteAsDeleted is false on DB {0}", base.Id);
			}
			return flag;
		}
	}

	internal bool SupportsReturnActualChangeTokenForChanges => StoredProceduresSchemaVersion >= new Version("16.0.28.0");

	internal bool SupportsReturningActualChangeNumber => StoredProceduresSchemaVersion >= new Version("16.0.107.0");

	internal bool SupportsDocProcessTimerJobStorProcs => StoredProceduresSchemaVersion >= new Version("16.0.8.0");

	internal bool SupportsDocProcessTimerJobTVFs => SchemaVersion >= new Version("16.0.21.0");

	internal bool SupportsGetRunnableWorkItemsForUser => StoredProceduresSchemaVersion >= new Version("16.0.26.0");

	internal bool SupportsGetFutureDatedRunnableWorkItems => StoredProceduresSchemaVersion >= new Version("16.0.119.0");

	internal bool SupportsGetTopLanguagesForSiteMasterCreation => StoredProceduresSchemaVersion >= new Version("16.0.124.0");

	internal bool SupportsGetWorkItemsWithPayload => StoredProceduresSchemaVersion >= new Version("16.0.72.0");

	internal bool SupportsSiteIdInWorkItemsSProc => StoredProceduresSchemaVersion >= new Version("16.0.46.0");

	internal bool SupportsMUIDataInSPWebInfo
	{
		get
		{
			bool flag = SchemaVersion >= new Version("16.0.62.0");
			bool result = StoredProceduresSchemaVersion >= new Version("16.0.51.0");
			if (flag)
			{
				return result;
			}
			return false;
		}
	}

	internal bool SupportsPagedCopySite => StoredProceduresSchemaVersion >= new Version("16.0.58.0");

	internal bool SupportsGetListWnsSubscriptions => StoredProceduresSchemaVersion >= new Version("16.0.97.0");

	internal bool SupportsDefaultValueForAbsLocator => SchemaVersion >= new Version("16.0.102.0");

	internal SPSiteMasterManager SiteMasterManager
	{
		get
		{
			if (m_SiteMasterManager == null)
			{
				m_SiteMasterManager = new SPSiteMasterManager(this);
			}
			return m_SiteMasterManager;
		}
	}

	internal bool SupportsAppRecycleBin => StoredProceduresSchemaVersion >= new Version(16, 0, 6, 0);

	internal bool SupportsRuntimeFeatureUpgrade => StoredProceduresSchemaVersion >= new Version("16.0.9.0");

	internal bool SupportsABSForDocStreams => StoredProceduresSchemaVersion >= new Version("16.0.13.0");

	internal bool SupportsBITSStubFileCleanUp => StoredProceduresSchemaVersion >= new Version("16.0.31.0");

	internal bool SupportsPermMaskGroupId => StoredProceduresSchemaVersion >= new Version("16.0.15.0");

	internal bool SupportsSubSettingsCache => SchemaVersion >= new Version("16.0.38.0");

	internal bool SupportsAllListsFlags2 => SchemaVersion >= new Version("16.0.48.0");

	internal bool SupportsSiteUpgradeRetry => StoredProceduresSchemaVersion >= new Version("16.0.13.0");

	internal bool SupportsSQLFeatureUpgrade => StoredProceduresSchemaVersion >= new Version("16.0.12.0");

	internal bool SupportsUserIdInSiteUpgradeSessions => StoredProceduresSchemaVersion >= new Version("16.0.14.0");

	internal bool SupportsFixSortBehavior => StoredProceduresSchemaVersion >= new Version("16.0.117.0");

	internal bool SupportsHostHeaderConversion => StoredProceduresSchemaVersion >= new Version("16.0.16.0");

	internal bool SupportsReadDeleteIsForMigration => StoredProceduresSchemaVersion >= new Version("16.0.20.0");

	internal bool SupportsGetTablesWithNonEmptyPartitionIdRows
	{
		get
		{
			bool flag = SchemaVersion >= new Version("16.0.42.0");
			bool result = StoredProceduresSchemaVersion >= new Version("16.0.27.0");
			if (flag)
			{
				return result;
			}
			return false;
		}
	}

	internal bool SupportsVerificationForABSDraining => StoredProceduresSchemaVersion >= new Version("16.0.22.0");

	internal bool SupportsWholeDBForABSDraining => StoredProceduresSchemaVersion >= new Version("16.0.29.0");

	internal bool SupportsAclPropagation => StoredProceduresSchemaVersion >= new Version("16.0.45.0");

	internal bool SupportsGetOwnerAsBinary => StoredProceduresSchemaVersion >= new Version("16.0.104.0");

	internal bool SupportsAuditSettings => StoredProceduresSchemaVersion >= new Version("16.0.40.0");

	internal bool SupportsRecalculateThickets => StoredProceduresSchemaVersion >= new Version("16.0.116.0");

	internal bool SupportsSiteMasterInvalidationTimerJob => StoredProceduresSchemaVersion >= new Version("16.0.53.0");

	internal bool SupportsDirectWriteToAzure => StoredProceduresSchemaVersion >= new Version("16.0.54.0");

	internal bool SupportsFastReadRootWebProperties => StoredProceduresSchemaVersion >= new Version("16.0.61.0");

	internal bool SupportsNonContentDirectWriteToAzure => SchemaVersion >= new Version("16.0.65.0");

	internal bool SupportsRootWebTemplateId => StoredProceduresSchemaVersion >= new Version("16.0.63.0");

	internal bool SupportsGetOldWorkItemAndCountInTypes => StoredProceduresSchemaVersion >= new Version("16.0.64.0");

	internal bool SupportsAllSitesFlags2 => StoredProceduresSchemaVersion >= new Version("16.0.65.0");

	internal bool SupportsComplianceAttribute => StoredProceduresSchemaVersion >= new Version("16.0.204.0");

	internal bool SupportsAadPassThroughPolicyId => StoredProceduresSchemaVersion >= new Version("16.0.70.0");

	internal bool SupportsUpdateAllSitesDateRowAdded => StoredProceduresSchemaVersion >= new Version("16.0.68.0");

	internal bool SupportsDeferredAclUpdates => StoredProceduresSchemaVersion >= new Version("16.0.69.0");

	internal bool SupportsOriginatorId
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.77.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.85.0");
			}
			return false;
		}
	}

	internal bool SupportsStorageAutomaticMode => StoredProceduresSchemaVersion >= new Version("16.0.73.0");

	internal bool SupportsSetQuotaWarningOnAuto => StoredProceduresSchemaVersion >= new Version("16.0.77.0");

	internal bool SupportsGetWnsCount => StoredProceduresSchemaVersion >= new Version("16.0.136.0");

	internal bool SupportsProcessStorageMetricsChangesV2 => StoredProceduresSchemaVersion >= new Version("16.0.80.0");

	internal bool SupportsProcessStorageMetricsChangesV3 => StoredProceduresSchemaVersion >= new Version("16.0.109.0");

	internal bool SupportsCleanupExpiredStreamsLastExpireTime => StoredProceduresSchemaVersion >= new Version("16.0.82.0");

	internal bool SupportsGetSecondaryOwnerForSites => StoredProceduresSchemaVersion >= new Version("16.0.86.0");

	internal bool SupportsAlertImportExport => StoredProceduresSchemaVersion >= new Version("16.0.88.0");

	internal bool SupportsRecycleBin3Functions => StoredProceduresSchemaVersion >= new Version("16.0.90.0");

	internal bool SupportsRecycleBin3Sprocs => StoredProceduresSchemaVersion >= new Version("16.0.92.0");

	internal bool SupportsNewStorageMetricsColumns
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.80.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.94.0");
			}
			return false;
		}
	}

	internal bool SupportsPagedGroupQueries
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.83.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.106.0");
			}
			return false;
		}
	}

	internal bool SupportsGetResourceUsageAndDeletedSites => StoredProceduresSchemaVersion >= new Version("16.0.99.0");

	internal bool SupportsMaxTimeLastWrittenCheck => StoredProceduresSchemaVersion >= new Version("16.0.101.0");

	internal bool SupportsEnumLevelsMaxTimeLastWrittenCheck => StoredProceduresSchemaVersion >= new Version("16.0.105.0");

	internal bool SupportsDeleteRecycleBinItemV2 => StoredProceduresSchemaVersion >= new Version("16.0.108.0");

	internal bool Supports2SecondWnsCoalescePeriod => StoredProceduresSchemaVersion >= new Version("16.0.110.0");

	internal bool SupportsFeaturesToActivateAsync
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.86.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.111.0");
			}
			return false;
		}
	}

	internal bool SupportsFeatureLock => SchemaVersion >= new Version("16.0.85.0");

	internal bool SupportsOnDemandFeatureActivation => SchemaVersion >= new Version("16.0.87.0");

	internal bool SupportsGetWorkItemForType => StoredProceduresSchemaVersion >= new Version("16.0.112.0");

	internal bool SupportsNoExecuteFlag => StoredProceduresSchemaVersion >= new Version("16.0.115.0");

	internal bool SupportsAppWebCloudDns => StoredProceduresSchemaVersion >= new Version("16.0.126.0");

	internal bool SupportsDatabaseAppWebDomainNames => StoredProceduresSchemaVersion >= new Version("16.0.145.0");

	internal bool SupportsMigrationClaimsTitleUpdate => StoredProceduresSchemaVersion >= new Version("16.0.140.0");

	internal bool SupportsMigrationIdentityMappingEmail => StoredProceduresSchemaVersion >= new Version("16.0.197.0");

	internal bool SupportsSiteSubscriptionItems => StoredProceduresSchemaVersion >= new Version("16.0.121.0");

	internal bool SupportsGetSiteInfoRootWebLanguageAndProvisionConfig => StoredProceduresSchemaVersion >= new Version("16.0.122.0");

	internal bool SupportsGetSiteInfoLifeCycleFlagsAndDenyPermMask => StoredProceduresSchemaVersion >= new Version("16.0.123.0");

	internal bool SupportsThemingInSPWebInfo => StoredProceduresSchemaVersion >= new Version("16.0.125.0");

	internal bool SupportsComplianceTag => SchemaVersion >= new Version("16.0.93.0");

	internal bool SupportsPrimeForComplianceTag => StoredProceduresSchemaVersion >= new Version("16.0.127.0");

	internal bool SupportsGetNumberOfChangedSites => StoredProceduresSchemaVersion >= new Version("16.0.128.0");

	internal bool SupportsAvoidTableScanOfScheduledWorkItems => StoredProceduresSchemaVersion >= new Version("16.0.131.0");

	internal bool SupportsDeleteSiteCoreAsyncTimeout => StoredProceduresSchemaVersion >= new Version("16.0.157.0");

	internal bool SupportsAllowDenyList
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.99.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.133.0");
			}
			return false;
		}
	}

	internal bool SupportsProcessingIdParamForAddAndGetRunnableWorkItems => StoredProceduresSchemaVersion >= new Version("16.0.134.0");

	internal bool SupportsLogChangeExWithLogACL => StoredProceduresSchemaVersion >= new Version("16.0.135.0");

	internal bool SupportsOutputNewActivity => StoredProceduresSchemaVersion >= new Version("16.0.172.0");

	internal bool SupportsOutputActivitiesProperties => StoredProceduresSchemaVersion >= new Version("16.0.236.0");

	internal bool SupportsAttributionForMultiAuthEditActivity
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.154.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.282.0");
			}
			return false;
		}
	}

	internal bool SupportsSiteGroupIdAndClassification => StoredProceduresSchemaVersion >= new Version("16.0.138.0");

	internal bool SupportsGetSiteInfoSiteUrls => StoredProceduresSchemaVersion >= new Version("16.0.139.0");

	internal bool SupportsSyncPermissionChanges => StoredProceduresSchemaVersion >= new Version("16.0.141.0");

	internal bool SupportsQueryingByProvisionConfigId => StoredProceduresSchemaVersion >= new Version("16.0.142.0");

	internal bool SupportsActivities => StoredProceduresSchemaVersion >= new Version("16.0.161.0");

	internal bool SupportsLogActivityWrapper => StoredProceduresSchemaVersion >= new Version("16.0.175.0");

	internal bool SupportsActivitiesUserInfoFields => StoredProceduresSchemaVersion >= new Version("16.0.180.0");

	internal bool SupportsProcessStorageMetricsChangesV4
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.103.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.143.0");
			}
			return false;
		}
	}

	internal bool SupportsManagingRecyclebinItemsSecurityTrim => StoredProceduresSchemaVersion >= new Version("16.0.144.0");

	internal bool SupportsNavNodeListTemplateTypeUpgrade => StoredProceduresSchemaVersion >= new Version("16.0.243.0");

	internal bool Supports400CharFileNames
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.112.99"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.166.0");
			}
			return false;
		}
	}

	internal bool SupportsExcludePathFilterInGetSiteInfo => StoredProceduresSchemaVersion >= new Version("16.0.146.0");

	internal bool SupportsGetNonEmptyListsWithTemplate => StoredProceduresSchemaVersion >= new Version("16.0.258.0");

	internal bool SupportsGetListsWithFlags => StoredProceduresSchemaVersion >= new Version("16.0.260.0");

	internal bool SupportsGetListItemCount => StoredProceduresSchemaVersion >= new Version("16.0.263.0");

	internal bool SupportsGetItemIdsForUniqueIds => StoredProceduresSchemaVersion >= new Version("16.0.259.0");

	internal bool SupportsGetGroupId => StoredProceduresSchemaVersion >= new Version("16.0.147.0");

	internal bool SupportsOrphanCleanup2 => StoredProceduresSchemaVersion >= new Version("16.0.252.0");

	internal bool SupportsBulkOperationDetection
	{
		get
		{
			if (StoredProceduresSchemaVersion >= new Version("16.0.266.0"))
			{
				return SchemaVersion >= new Version("16.0.147.0");
			}
			return false;
		}
	}

	internal bool SupportsLimitedPermsCleanup => StoredProceduresSchemaVersion >= new Version("16.0.183.0");

	internal bool SupportsLimitedPermsCleanup3 => StoredProceduresSchemaVersion >= new Version("16.0.200.0");

	internal bool SupportsGetRoleDefWebId => StoredProceduresSchemaVersion >= new Version("16.0.188.0");

	internal bool SupportsIsPrincipalAssignedToRole => StoredProceduresSchemaVersion >= new Version("16.0.148.0");

	internal bool SupportsSyncPermissionRoleChanges => StoredProceduresSchemaVersion >= new Version("16.0.149.0");

	internal bool SupportsUpdateDatabaseDefaultOptions => StoredProceduresSchemaVersion >= new Version("16.0.150.0");

	internal bool SupportsLastPropertiesChange => SchemaVersion >= new Version("16.0.104.0");

	internal bool SupportsAllListAuxUserModified => StoredProceduresSchemaVersion >= new Version("16.0.151.0");

	internal bool SupportsEmitListItemsInGroupCrawl => StoredProceduresSchemaVersion >= new Version("16.0.227.0");

	internal bool SupportsItemsWithParentIdsInGroupCrawl => StoredProceduresSchemaVersion >= new Version("16.0.253.0");

	internal bool SupportsSPDocumentLibraryRestore => StoredProceduresSchemaVersion >= new Version("16.0.242.0");

	internal bool SupportsCreateTvpForPreBlobDrain => SchemaVersion >= new Version("16.0.106.0");

	internal bool SupportsIsProjectEnabled => StoredProceduresSchemaVersion >= new Version("16.0.152.0");

	internal bool SupportsAlertsBulkDelete => StoredProceduresSchemaVersion >= new Version("16.0.176.0");

	internal bool SupportsNavigationIDInActivities
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.121.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.207.0");
			}
			return false;
		}
	}

	internal bool SupportsSyncOptimizedGetChanges => StoredProceduresSchemaVersion >= new Version("16.0.153.0");

	internal bool SupportsSyncFileCopy => StoredProceduresSchemaVersion >= new Version("16.0.193.0");

	internal bool SupportsSyncOptimizedGetParents => StoredProceduresSchemaVersion >= new Version("16.0.177.0");

	internal bool SupportsListSchemaVersion => StoredProceduresSchemaVersion >= new Version("16.0.170.0");

	internal bool SupportsScopeChangeFlag => StoredProceduresSchemaVersion >= new Version("16.0.192.0");

	internal bool SupportsAclCache
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.135.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.233.0");
			}
			return false;
		}
	}

	internal bool SupportsSubscriptionModificationFlags => StoredProceduresSchemaVersion >= new Version("16.0.267.0");

	internal bool SupportsExtendedPropertiesForDeletedItems => StoredProceduresSchemaVersion >= new Version("16.0.278.0");

	internal bool SupportsEventModifiedById => StoredProceduresSchemaVersion >= new Version("16.0.156.0");

	internal bool SupportsAbsSiteKeyConfig => SchemaVersion >= new Version("16.0.108.0");

	internal bool SupportsSiteAdminUpdateOnUserInfoMigration => StoredProceduresSchemaVersion >= new Version("16.0.162.0");

	internal bool SupportsGetSitePropertiesChanged => StoredProceduresSchemaVersion >= new Version("16.0.163.0");

	internal bool SupportsReplaceSiteSubscriptionId => StoredProceduresSchemaVersion >= new Version("16.0.174.0");

	internal bool SupportsUseContentDBToFetchSiteSubscription => StoredProceduresSchemaVersion >= new Version("16.0.179.0");

	internal bool SupportsUseContentDBToFetchSiteNames => StoredProceduresSchemaVersion >= new Version("16.0.181.0");

	internal bool SupportsUseContentDBToFetchSiteIdsForSiteSubscription => StoredProceduresSchemaVersion >= new Version("16.0.182.0");

	internal bool SupportsRootWebIdInGetSitesFromSIDs => StoredProceduresSchemaVersion >= new Version("16.0.167.0");

	internal bool SupportsUpdateSiteHostHeader => StoredProceduresSchemaVersion >= new Version("16.0.169.0");

	internal bool SupportsAuditRecycleBinDelete => StoredProceduresSchemaVersion >= new Version("16.0.173.0");

	internal bool SupportsWebDesignPackageId => StoredProceduresSchemaVersion >= new Version("16.0.186.0");

	internal bool SupportsSiteRedirect => StoredProceduresSchemaVersion >= new Version("16.0.191.0");

	internal bool SupportsBSNAllocatorsTable
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.126.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.206.0");
			}
			return false;
		}
	}

	internal bool SupportsSiteClassification => StoredProceduresSchemaVersion >= new Version("16.0.211.0");

	internal bool SupportsSiteOwnerEmail => StoredProceduresSchemaVersion >= new Version("16.0.214.0");

	internal bool SupportsSiteSession => StoredProceduresSchemaVersion >= new Version("16.0.215.0");

	internal bool SupportsPreviewAlloc => StoredProceduresSchemaVersion >= new Version("16.0.229.0");

	internal bool SupportsCoauthPartition => StoredProceduresSchemaVersion >= new Version("16.0.287.0");

	internal bool SupportsSiteDepartmentId
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SupportsSiteDepartmentIdKillSwitch, "6/23/2017", "SupportsSiteDepartmentId"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.224.0");
			}
			return false;
		}
	}

	internal bool SupportsWebFlags2
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SupportsWebFlags2KillSwitch, "6/23/2017", "SupportsWebFlags2"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.223.0");
			}
			return false;
		}
	}

	internal bool SupportsHighVolumeWriteSites => StoredProceduresSchemaVersion >= new Version("16.0.234.0");

	internal bool SupportsEnumLevelVirusScanKillSwitch => StoredProceduresSchemaVersion >= new Version("16.0.251.0");

	internal bool SupportsBlobRecompressionJob
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.144.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.261.0");
			}
			return false;
		}
	}

	internal bool SupportsFilteringDocsForCompressionByMinSize => StoredProceduresSchemaVersion >= new Version("16.0.291.0");

	internal bool SupportsActionTimeInAddDocUserAction => StoredProceduresSchemaVersion >= new Version("16.0.255.0");

	internal bool SupportsUpdateInDocUserAction => StoredProceduresSchemaVersion >= new Version("16.0.271.0");

	internal bool SupportsWebsToParentWebs
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.111.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.165.0");
			}
			return false;
		}
	}

	internal bool SupportsListTemplateTypeColumnInNavNodesTable
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.116.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.187.0");
			}
			return false;
		}
	}

	internal bool SupportsGetItemsWithUniquePermissionsPaged
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.119.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.195.0");
			}
			return false;
		}
	}

	internal bool SupportsScheduledWorkItemsUniquePayloadId
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.120.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.196.0");
			}
			return false;
		}
	}

	internal bool SupportsManagingRecyclebinItemsSecurityTrimV2 => StoredProceduresSchemaVersion >= new Version("16.0.199.0");

	internal bool SupportsGetSubscriptionIdInFilePostProcessing => StoredProceduresSchemaVersion >= new Version("16.0.201.0");

	internal bool SupportsDrainWithAbsLocationId => StoredProceduresSchemaVersion >= new Version("16.0.202.0");

	internal bool SupportsTenantKeyId
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.123.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.203.0");
			}
			return false;
		}
	}

	internal bool SupportsAbsDirectWriteWithAbsLocator
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.122.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.202.0");
			}
			return false;
		}
	}

	internal bool SupportsProjectServerStatsUpdate => StoredProceduresSchemaVersion >= new Version("16.0.208.0");

	internal bool SupportsAbsSiteKeyUpdate
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.125.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.205.0");
			}
			return false;
		}
	}

	internal bool SupportsBYOKLocatorSearchSproc => StoredProceduresSchemaVersion >= new Version("16.0.209.0");

	internal bool SupportsIgnoreFilePostProcessingFlag => StoredProceduresSchemaVersion >= new Version("16.0.210.0");

	internal bool SupportsManagingRecyclebinItemsSecurityTrimV3 => StoredProceduresSchemaVersion >= new Version("16.0.212.0");

	internal bool SupportsMigrationCopyJobNewSproc => StoredProceduresSchemaVersion >= new Version("16.0.213.0");

	internal bool SupportsGetSecureUrlForDocId => StoredProceduresSchemaVersion >= new Version("16.0.293.0");

	internal bool SupportsAddUrlColumnToActivities => SchemaVersion >= new Version("16.0.128.0");

	internal bool SupportsAbSValidationInDrainPut
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.130.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.216.0");
			}
			return false;
		}
	}

	internal bool SupportsQuerySelectedExportUsers => StoredProceduresSchemaVersion >= new Version("16.0.218.0");

	internal bool SupportsSiteDeleteBatchExtraCols => StoredProceduresSchemaVersion >= new Version("16.0.237.0");

	internal bool SupportsNewSiteKeyNotification => StoredProceduresSchemaVersion >= new Version("16.0.249.0");

	internal bool SupportsActivitiesPeople => StoredProceduresSchemaVersion >= new Version("16.0.221.0");

	internal bool SupportsGetListItemAndReserveIdV2Sproc => StoredProceduresSchemaVersion >= new Version("16.0.232.0");

	internal bool SupportsManagingRecyclebinItemsSecurityTrimV4 => StoredProceduresSchemaVersion >= new Version("16.0.235.0");

	internal bool SupportsSetSitesHVFlag => StoredProceduresSchemaVersion >= new Version("16.0.239.0");

	internal bool SupportsFolderComplianceTag => SchemaVersion >= new Version("16.0.138.0");

	internal bool SupportsGetListItemAndReserveIdV2WantFlags => StoredProceduresSchemaVersion >= new Version("16.0.244.0");

	internal bool SupportsExportListItemETagVersion => StoredProceduresSchemaVersion >= new Version("16.0.247.0");

	internal bool SupportsSetHVSitesStartEndTime => StoredProceduresSchemaVersion >= new Version("16.0.250.0");

	internal bool SupportsNewSiteKeyLocatorSprocs => StoredProceduresSchemaVersion >= new Version("16.0.256.0");

	internal bool SupportsPartitionInDeadAbsBlobs => StoredProceduresSchemaVersion >= new Version("16.0.257.0");

	internal bool SupportsQueryActivities => StoredProceduresSchemaVersion >= new Version("16.0.264.0");

	internal bool SupportsScanLimitActivities => StoredProceduresSchemaVersion >= new Version("16.0.285.0");

	internal bool SupportFileExtendedActivities
	{
		get
		{
			if (StoredProceduresSchemaVersion >= new Version("16.0.268.0"))
			{
				return SchemaVersion >= new Version("16.0.148.0");
			}
			return false;
		}
	}

	internal bool SupportsAddWorkItemFlags
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.149.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.269.0");
			}
			return false;
		}
	}

	internal bool SupportsAVMaxFileSize => StoredProceduresSchemaVersion >= new Version("16.0.273.0");

	internal bool SupportsAddOrphanDeletedAbsBlobs => StoredProceduresSchemaVersion >= new Version("16.0.276.0");

	internal bool SupportsActivitiesImportExport
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.151.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.277.0");
			}
			return false;
		}
	}

	internal bool SupportsDropWorkItemByItemGuid => StoredProceduresSchemaVersion >= new Version("16.0.280.0");

	internal bool SupportsStatsUpdateForContent => StoredProceduresSchemaVersion >= new Version("16.0.281.0");

	internal bool SupportsDeferDiskUsageUpdateInWorkflowCleanup => StoredProceduresSchemaVersion >= new Version("16.0.283.0");

	internal bool SupportsAVLargeFileSize => StoredProceduresSchemaVersion >= new Version("16.0.284.0");

	internal bool SupportsSiteSharingProperties
	{
		get
		{
			if (SchemaVersion >= new Version("16.0.155.0"))
			{
				return StoredProceduresSchemaVersion >= new Version("16.0.289.0");
			}
			return false;
		}
	}

	internal bool SupportsGetObjectsWithUniquePermissionsPaged => StoredProceduresSchemaVersion >= new Version("16.0.290.0");

	internal bool SupportsDontDropAllInWorkflowCleanup => StoredProceduresSchemaVersion >= new Version("16.0.294.1");

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool IsPaired { get; set; }

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual bool CanMigrate => false;

	public SPRemoteBlobStorageSettings RemoteBlobStorageSettings
	{
		get
		{
			if (m_rbsSettings == null)
			{
				m_rbsSettings = new SPRemoteBlobStorageSettings();
			}
			m_rbsSettings.SetContentDatabase(this);
			return m_rbsSettings;
		}
	}

	public SPSiteSubscriptionCollection SiteSubscriptions => new SPSiteSubscriptionCollection(this);

	public SPFollowableListCollection FollowableLists => new SPFollowableListCollection(this);

	public SPCorruptionChecker CorruptionChecker => new SPCorruptionChecker(this);

	private bool UseContentDBToFetchSiteSubscription
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteSubscription) && SupportsUseContentDBToFetchSiteSubscription)
			{
				return SPGlobal.IsSPO;
			}
			return false;
		}
	}

	private bool UseContentDBToFetchSiteNames
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteNames) && SupportsUseContentDBToFetchSiteNames)
			{
				return SPGlobal.IsSPO;
			}
			return false;
		}
	}

	private bool UseContentDBToFetchSiteIdsForSiteSubscription
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteIdsForSiteSubscription) && SupportsUseContentDBToFetchSiteIdsForSiteSubscription)
			{
				return SPGlobal.IsSPO;
			}
			return false;
		}
	}

	internal int GetSiteCountFromDb(SPDatabase db)
	{
		using SPSqlCommand sPSqlCommand = ((db is SPSiteMapDatabase) ? SPStoredProceduresSiteMap.proc_getSiteCount(base.Id) : SPStoredProceduresConfig.proc_getSiteCount(base.Id));
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		if (sqlDataReader.Read())
		{
			return sqlDataReader.GetInt32(0);
		}
		return 0;
	}

	internal void LockForDrain(bool fLock, long bytesDrained)
	{
		DateTime dateTime = (fLock ? DateTime.UtcNow.AddHours(1.0) : DateTime.UtcNow.AddYears(-1));
		string value = dateTime.ToString(CultureInfo.InvariantCulture) + ';' + Environment.MachineName + ";" + ULS.CorrelationGetVisibleID().ToString() + ";" + bytesDrained.ToString(CultureInfo.InvariantCulture);
		SetDatabaseInformation("_SkipDrainStreamUntilTomorrow", value);
	}

	internal void LockForAbsLocatorValidation(bool lockForProcessing, long blobsProcessed)
	{
		DateTime expirationTime = (lockForProcessing ? DateTime.UtcNow.AddHours(1.0) : DateTime.UtcNow.AddYears(-1));
		LockForAbsLocatorValidationUntilTime(expirationTime, blobsProcessed);
	}

	internal void LockForAbsLocatorValidationUntilTime(DateTime expirationTime, long blobsProcessed)
	{
		DateTime dateTime = expirationTime;
		string value = string.Join(";", dateTime.ToString(CultureInfo.InvariantCulture), Environment.MachineName, ULS.CorrelationGetVisibleID().ToString(), blobsProcessed.ToString(CultureInfo.InvariantCulture));
		SetDatabaseInformation("_SkipAbsLocatorValidationStreamUntilTomorrow", value);
	}

	private void SetLastSyncTime(string key, DateTime value)
	{
		if (value == DateTime.MinValue)
		{
			SetDatabaseInformation(key, string.Empty);
			return;
		}
		if (value.Kind == DateTimeKind.Local && !TimeZoneInfo.Local.IsInvalidTime(value))
		{
			value = TimeZoneInfo.ConvertTimeToUtc(value);
		}
		else if (value.Kind == DateTimeKind.Unspecified)
		{
			value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
		}
		string value2 = value.ToString("O", CultureInfo.InvariantCulture);
		SetDatabaseInformation(key, value2);
	}

	private DateTime GetLastSyncTime(string key)
	{
		string databaseInformation = GetDatabaseInformation(key);
		if (!string.IsNullOrEmpty(databaseInformation))
		{
			try
			{
				DateTime dateTime = Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
				if (dateTime.Kind == DateTimeKind.Local && !TimeZoneInfo.Local.IsInvalidTime(dateTime))
				{
					dateTime = TimeZoneInfo.ConvertTimeToUtc(dateTime, TimeZoneInfo.Local);
				}
				else if (dateTime.Kind == DateTimeKind.Unspecified)
				{
					dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				}
				return dateTime;
			}
			catch (FormatException)
			{
			}
		}
		return DateTime.MinValue;
	}

	private void SetIntDatabaseInformation(string key, int value)
	{
		SetDatabaseInformation(key, value.ToString(CultureInfo.InvariantCulture));
	}

	private int GetIntDatabaseInformation(string key, int defaultValue)
	{
		if (int.TryParse(GetDatabaseInformation(key), out var result))
		{
			return result;
		}
		return defaultValue;
	}

	private void SetBoolValue(string key, bool value)
	{
		string value2 = value.ToString(CultureInfo.InvariantCulture);
		SetDatabaseInformation(key, value2);
	}

	private bool GetBoolValue(string key, bool defaultvalue)
	{
		string databaseInformation = GetDatabaseInformation(key);
		if (!string.IsNullOrEmpty(databaseInformation))
		{
			try
			{
				return Convert.ToBoolean(databaseInformation, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
		}
		return defaultvalue;
	}

	private void SetDateTimeValue(string key, DateTime value)
	{
		string value2 = value.ToString(CultureInfo.InvariantCulture);
		SetDatabaseInformation(key, value2);
	}

	private DateTime GetDateTimeValue(string key, DateTime defaultvalue)
	{
		string databaseInformation = GetDatabaseInformation(key);
		if (!string.IsNullOrEmpty(databaseInformation))
		{
			try
			{
				return Convert.ToDateTime(databaseInformation, CultureInfo.InvariantCulture);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(18617428u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We were not able to cast the database read credentials expiration date to date value: {0} . {1}", databaseInformation, ex);
			}
		}
		return defaultvalue;
	}

	internal List<Tuple<string, List<Uri>>> GetAllAbsAlternateCredentialsUris()
	{
		return new List<Tuple<string, List<Uri>>>();
	}

	internal List<List<Uri>> GetAbsAlternateCredentialsUris(string absLocatorId)
	{
		IEnumerable<string> containerLocators = Utils.GetContainerLocators(absLocatorId);
		List<List<Uri>> list = new List<List<Uri>>();
		List<Uri> value = null;
		foreach (string item in containerLocators)
		{
			if (_absAltCredUriLocatorMap.TryGetValue(item, out value))
			{
				DateTime sasExpiration = Utils.GetSasExpiration(value[0].Query);
				if (sasExpiration > DateTime.UtcNow.AddHours(1.0))
				{
					list.Add(value);
					continue;
				}
				ULS.SendTraceTag(25188514u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Alt creds for [ContainerLocator={0}] expiring soon [Expiry={1:g}], removing from cache", item, sasExpiration);
				_absAltCredUriLocatorMap.TryRemove(item, out value);
			}
			string mappedContainerLocator = GetMappedContainerLocator(item);
			value = GetUriCollectionValue(GenerateAbsContainerAltCredKey(mappedContainerLocator), null);
			if (value != null && value.Count > 0)
			{
				_absAltCredUriLocatorMap[item] = value;
				ULS.SendTraceTag(24404764u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Caching verified alt creds for [ContainerLocator={0}] [MappedContainerLocator={1}]", item, mappedContainerLocator);
				list.Add(value);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private string GetMappedContainerLocator(string containerLocator)
	{
		string value = containerLocator;
		if (!_absAltCredSourceDestinationMap.TryGetValue(containerLocator, out value))
		{
			value = GetDatabaseInformation(GenerateAbsContainerMappingKey(containerLocator));
			if (string.IsNullOrWhiteSpace(value))
			{
				value = (_absAltCredSourceDestinationMap[containerLocator] = containerLocator);
			}
			else
			{
				ULS.SendTraceTag(24991185u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Caching mapping for [ContainerLocator={0}] [MappedContainerLocator={1}]", containerLocator, value);
				_absAltCredSourceDestinationMap[containerLocator] = value;
			}
		}
		return value;
	}

	internal void SetFarmMoveAbsAlternateCredentialMapping(List<Uri> altCredSourcePrimaryContainerUris, List<Uri> altCredSourceDRContainerUris, List<Uri> destinationPrimaryContainerUris, List<Uri> destinationDRContainerUris)
	{
		string text = Utils.GenerateContainerLocator(altCredSourceDRContainerUris);
		string text2 = Utils.GenerateContainerLocator(destinationPrimaryContainerUris);
		ULS.SendTraceTag(24991186u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting containerLocator mapping on [Database={0}], [ContainerLocatorSource={1}] [ContainerLocatorDestination={2}]", Name, text, text2);
		SetAbsAlternateCredentialsUris(altCredSourcePrimaryContainerUris);
		SetAbsAlternateCredentialsUris(altCredSourceDRContainerUris);
		SetAbsAlternateCredentialsUris(destinationPrimaryContainerUris);
		SetAbsAlternateCredentialsUris(destinationDRContainerUris);
		SetDatabaseInformation(GenerateAbsContainerMappingKey(text), text2);
		string absAltCredSourceLocator = Utils.GenerateContainerLocator(altCredSourcePrimaryContainerUris);
		if (!SPKillSwitch.IsActivated(AbsAltCredTouchSourceKillSwitch, "03/27/2017", "SNAP_Abs_UseAltCredTouchSource"))
		{
			AbsAltCredSourceLocator = absAltCredSourceLocator;
		}
	}

	private void SetAbsAlternateCredentialsUris(List<Uri> altCredUris)
	{
		string text = Utils.GenerateContainerLocator(altCredUris);
		ULS.SendTraceTag(24404766u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Setting alt creds on [Database={0}] for [ContainerLocator={1}]", Name, text);
		SetUriCollectionValue(GenerateAbsContainerAltCredKey(text), altCredUris);
		_absAltCredUriLocatorMap[text] = altCredUris;
		AbsLocatorPopulationEnabled = true;
	}

	private static string GenerateAbsContainerAltCredKey(string containerLocator)
	{
		return string.Join(";", "_AbsAltCred", containerLocator, string.Empty);
	}

	private static string GetAbsContainerLocatorFromAltCredKey(string altCredKey)
	{
		return altCredKey.Split(";"[0])[1];
	}

	private static string GenerateAbsContainerMappingKey(string containerLocator)
	{
		return string.Join(";", "_AbsAltMappedCred", containerLocator, string.Empty);
	}

	internal List<Uri> ReadAbsCredentialsUrisBySiteId(string siteId)
	{
		List<Uri> value = null;
		if (!string.IsNullOrEmpty(siteId) && !readAbsCredentialsUrisBySiteIdCache.TryGetValue(siteId, out value))
		{
			string key = siteId + "_OdbUri";
			value = GetUriCollectionValue(key, new List<Uri>());
			readAbsCredentialsUrisBySiteIdCache.TryAdd(siteId, value);
		}
		return value;
	}

	internal void SetAbsCredentialsUrisBySiteId(string siteId, List<Uri> value)
	{
		string key = siteId + "_OdbUri";
		SetUriCollectionValue(key, value);
		SetAbsAlternateCredentialsUris(value);
		AbsValidateBlobsFixMode = ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex.ToString();
	}

	private void SetUriCollectionValue(string key, List<Uri> value)
	{
		string value2 = string.Join(';'.ToString(), value.Select((Uri v) => v.AbsoluteUri));
		SetDatabaseInformation(key, value2);
	}

	private List<Uri> GetUriCollectionValue(string key, List<Uri> defaultValue)
	{
		string databaseInformation = GetDatabaseInformation(key);
		return GetUriCollectionFromValue(databaseInformation, defaultValue);
	}

	private List<Uri> GetUriCollectionFromValue(string uriCollectionString, List<Uri> defaultValue)
	{
		if (!string.IsNullOrEmpty(uriCollectionString))
		{
			try
			{
				List<Uri> list = new List<Uri>();
				foreach (string item in uriCollectionString.Split(';').OrderBy((string a) => a, StringComparer.OrdinalIgnoreCase))
				{
					list.Add(new Uri(item));
				}
				return list;
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(18617429u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We were unable to cast the database credentials to a list of Uris.");
				throw new FormatException("The Uri collection in the database is invalid");
			}
		}
		return defaultValue;
	}

	internal void PopulateReadFromDatabaseAbsCredentialsUris(DateTime expirationDate)
	{
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (currentContentAbsStore != null)
		{
			SetAbsAlternateCredentialsUris(currentContentAbsStore.GenerateListOfPrimaryReadCredentials(ref expirationDate));
			SetAbsAlternateCredentialsUris(currentContentAbsStore.GenerateListOfDRReadCredentials(ref expirationDate));
			ULS.SendTraceTag(18617430u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Set the Read Credentials in database with expiration of {0}", expirationDate);
			return;
		}
		ULS.SendTraceTag(18617431u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Cannot get the current ABS Blob Store");
		throw new InvalidOperationException("Abs is not configured on this farm.");
	}

	public List<Guid> GetSitesInUserSyncQueue(int maxRetryCount)
	{
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSitesInUserSyncQueue(maxRetryCount);
		using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			Guid item = (Guid)sqlDataReader["SiteID"];
			list.Add(item);
		}
		return list;
	}

	public void AddSitesToUserSyncQueue(bool forceSync, List<Guid> siteIds)
	{
		if (siteIds == null)
		{
			throw new ArgumentNullException("siteIds");
		}
		if (siteIds.Count == 0)
		{
			return;
		}
		SPStoredProceduresContent.tvpArrayOfGuids Sites;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddSitesToUserSyncQueue(forceSync, out Sites);
		foreach (Guid siteId in siteIds)
		{
			Sites.Add(siteId);
		}
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	public void WriteFailedSiteInUserSyncQueue(Guid siteId, int maxRetryCount, string errorMessage)
	{
		Guid? siteId2 = siteId;
		int? maxRetryCount2 = maxRetryCount;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_WriteFailedSiteInUserSyncQueue(siteId2, errorMessage, maxRetryCount2);
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	public void RemoveSiteFromUserSyncQueue(Guid siteId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RemoveSiteFromUserSyncQueue(siteId);
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal IEnumerable<SqlSchema> GetSchemasIncludingExtensions()
	{
		List<SqlSchema> list = new List<SqlSchema>();
		list.Add(Schema);
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)DatabaseExtensions)
		{
			string name;
			try
			{
				name = string.Format(CultureInfo.InvariantCulture, "Calling SchemasForVersion for {0}", new object[1] { item.GetType().ToString() });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17089566u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception thrown inside GetSchemasIncludingExtensions: {0}", ex.ToString());
				name = "Calling SchemasForVersion for unknown extension";
			}
			using (new SPMonitoredScope(name))
			{
				foreach (SqlSchema item2 in item.SchemasForVersion)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public SPMaintenanceWindow GetMaintenanceWindow(DateTime date)
	{
		if (m_maintenanceWindows != null)
		{
			foreach (SPMaintenanceWindow maintenanceWindow in m_maintenanceWindows)
			{
				if (maintenanceWindow != null && maintenanceWindow.ShouldNotify(date))
				{
					return maintenanceWindow;
				}
			}
		}
		return null;
	}

	private int UnattachedSiteCount()
	{
		int result = m_nCurrentSiteCount;
		if (m_nCurrentSiteCount == -1)
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT count(*) FROM Sites");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	internal SPChangeToken LatestChangeToken(bool readOnlyIntent)
	{
		return new SPChangeToken(this, readOnlyIntent);
	}

	public SPDeletedSite GetDeletedSite(Guid id)
	{
		return new SPDeletedSite(this, id);
	}

	internal SPSiteCollection GetSites(SPUrlZone urlZone)
	{
		return new SPSiteCollection(this, urlZone);
	}

	public SPContentDatabase()
	{
		((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade = true;
	}

	public override void Provision()
	{
		bool fromScratch = (AddFlags & 0x80) != 0;
		BaseProvision(fromScratch);
	}

	internal void BaseProvision(bool fromScratch)
	{
		if (!fromScratch && base.Exists)
		{
			ULS.SendTraceTag(3408157u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database already exists. Not restoring over it.");
			fromScratch = true;
		}
		if (!fromScratch)
		{
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			SPDatabase.Provision(this, base.ConnectionString, SqlFile.ContentDatabasePreBake, dictionary);
			Invalidate();
		}
		else
		{
			Dictionary<DatabaseOptions, bool> dictionary2 = new Dictionary<DatabaseOptions, bool>(1);
			dictionary2.Add(DatabaseOptions.AutoClose, value: false);
			SPDatabase.Provision(this, base.ConnectionString, SqlFile.ContentDatabase, dictionary2);
		}
		SqlConnection.ClearAllPools();
		IEnumerable<Type> registeredDatabaseExtensionTypes = SPWebService.ContentService.RegisteredDatabaseExtensionTypes;
		SPContentDatabaseExtensionCollection databaseExtensions = DatabaseExtensions;
		ULS.SendTraceTag(5841603u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fetched extensions from content service.");
		foreach (Type item in registeredDatabaseExtensionTypes)
		{
			ULS.SendTraceTag(5841604u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Adding extension {0} to database.", item.Name);
			SPContentDatabaseExtension extension = (SPContentDatabaseExtension)Activator.CreateInstance(item);
			databaseExtensions.Add(extension);
		}
		ULS.SendTraceTag(5841605u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database has {0} extensions.", DatabaseExtensions.Count());
		ULS.SendTraceTag(3731481u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Provisioning extensions with fromScratch = {0}.", fromScratch);
		if (fromScratch)
		{
			databaseExtensions.ProvisionAllLatestSchemas(this);
		}
		else
		{
			databaseExtensions.ProvisionAllPrebakedCompatibleSchemas(this);
		}
		Guid databaseId = DatabaseId;
		if (databaseId != Guid.Empty)
		{
			base.Id = DatabaseId;
		}
	}

	public SPChangeCollection GetChanges()
	{
		return GetChanges(new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true));
	}

	public SortedList<Guid, SortedList<int, byte[]>> GetSitesFromSids(List<byte[]> UserSids, bool includeInactiveUsers)
	{
		SortedList<Guid, SortedList<int, byte[]>> sortedList = new SortedList<Guid, SortedList<int, byte[]>>();
		SPStoredProceduresContent.tvpArrayOfBinary sidTable;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSitesFromSIDs(out sidTable, includeInactiveUsers);
		foreach (byte[] UserSid in UserSids)
		{
			sidTable.Add(UserSid);
		}
		using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			Guid key = (Guid)sqlDataReader["tp_SiteID"];
			byte[] value = (byte[])sqlDataReader["tp_SystemID"];
			int key2 = (int)sqlDataReader["tp_ID"];
			if (!sortedList.ContainsKey(key))
			{
				sortedList.Add(key, new SortedList<int, byte[]>());
			}
			sortedList[key].Add(key2, value);
		}
		return sortedList;
	}

	public IReadOnlyList<SiteIdAndUserIds> GetSitesAndUsersFromUserSIDs(IEnumerable<byte[]> userSids, bool includeInactiveUsers)
	{
		List<SiteIdAndUserIds> list = new List<SiteIdAndUserIds>();
		SPStoredProceduresContent.tvpArrayOfBinary sidTable;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSitesFromSIDs(out sidTable, includeInactiveUsers);
		foreach (byte[] userSid in userSids)
		{
			sidTable.Add(userSid);
		}
		using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
		int ordinal = sqlDataReader.GetOrdinal("tp_SiteID");
		bool supportsRootWebIdInGetSitesFromSIDs = SupportsRootWebIdInGetSitesFromSIDs;
		int ordinal2 = ((!supportsRootWebIdInGetSitesFromSIDs) ? (-1) : sqlDataReader.GetOrdinal("RootWebId"));
		int ordinal3 = sqlDataReader.GetOrdinal("tp_SystemID");
		int ordinal4 = sqlDataReader.GetOrdinal("tp_ID");
		Guid guid = Guid.Empty;
		List<UserIdAndSid> list2 = null;
		while (sqlDataReader.Read())
		{
			Guid guid2 = sqlDataReader.GetGuid(ordinal);
			Guid? rootWebId = ((!supportsRootWebIdInGetSitesFromSIDs) ? ((Guid?)null) : new Guid?(sqlDataReader.GetGuid(ordinal2)));
			if (list2 == null || guid != guid2)
			{
				list2 = new List<UserIdAndSid>();
				list.Add(new SiteIdAndUserIds(guid2, rootWebId, list2));
				guid = guid2;
			}
			byte[] value = sqlDataReader.GetSqlBinary(ordinal3).Value;
			int @int = sqlDataReader.GetInt32(ordinal4);
			list2.Add(new UserIdAndSid(@int, value));
		}
		return list;
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
	{
		return GetChanges(changeToken, changeTokenEnd, ignoreStartNotFoundError: false, 1000L, includeInternalSecurityPolicyChanges: false, readOnlyIntent: false);
	}

	internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit, bool includeInternalSecurityPolicyChanges, bool readOnlyIntent)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		sPChangeQuery.ChangeTokenEnd = changeTokenEnd;
		sPChangeQuery.IgnoreStartTokenNotFoundError = ignoreStartNotFoundError;
		sPChangeQuery.FetchLimit = fetchLimit;
		sPChangeQuery.IncludeInternalSecurityPolicyChanges = includeInternalSecurityPolicyChanges;
		sPChangeQuery.ReadOnlyIntent = readOnlyIntent;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	internal void Search_GetXml(XmlTextWriter w, bool fEnumerate, SPUrlZone urlZone, SPChangeToken changeToken)
	{
		ULS.SendTraceTag(36491419u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start Search_GetXml for database {0}.", Name);
		w.WriteStartElement("ContentDatabase");
		w.WriteStartElement("Metadata");
		w.WriteAttributeString("ChangeId", (changeToken != null) ? changeToken.ToString() : CurrentChangeToken.ToString());
		w.WriteAttributeString("ID", base.Id.ToString("B"));
		w.WriteEndElement();
		if (fEnumerate)
		{
			w.WriteStartElement("Sites");
			SPSiteQuery sPSiteQuery = new SPSiteQuery(this);
			SPSiteInfoCollection sPSiteInfoCollection = sPSiteQuery.Execute();
			if (sPSiteInfoCollection != null)
			{
				ULS.SendTraceTag(36491420u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start enumerating sites for database {0}.", Name);
				foreach (SPSiteInfo item in sPSiteInfoCollection)
				{
					try
					{
						string path = item.Path;
						string value = item.SiteId.ToString("B");
						ULS.SendTraceTag(36491421u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Discovered site {0}.", path);
						w.WriteStartElement("Site");
						w.WriteAttributeString("URL", path);
						w.WriteAttributeString("ID", value);
						w.WriteAttributeString("SiteSubscriptionId", item.SiteSubscriptionId.ToString());
						w.WriteEndElement();
						ULS.SendTraceTag(36491422u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Wrote site {0} in xml.", path);
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(18216916u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing XML in GetContentDatabaseXml for ContentDB {0}. {1}", Name, ex2);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(18216917u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No Sites returned from SiteQuery for ContentDB {0}", Name);
			}
			w.WriteEndElement();
		}
		w.WriteEndElement();
		ULS.SendTraceTag(36491423u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Finished Search_GetXml for database {0}.", Name);
	}

	private Dictionary<Tuple<Guid, Guid>, Guid> GetWebToParentWebDictionary(SPChangeCollection changes)
	{
		Dictionary<Tuple<Guid, Guid>, Guid> dictionary = new Dictionary<Tuple<Guid, Guid>, Guid>();
		for (int i = 0; i < changes.Count; i++)
		{
			SPChange sPChange = changes[i];
			if (sPChange is SPChangeWeb)
			{
				SPChangeWeb sPChangeWeb = (SPChangeWeb)sPChange;
				Tuple<Guid, Guid> key = Tuple.Create(sPChangeWeb.Id, sPChangeWeb.SiteId);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = Guid.Empty;
				}
			}
		}
		if (dictionary.Count > 0)
		{
			SPStoredProceduresContent.tvpArrayOfWebs InputList;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetParentWebList(out InputList);
			foreach (Tuple<Guid, Guid> key3 in dictionary.Keys)
			{
				InputList.Add(key3.Item1, key3.Item2);
			}
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				Guid item = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
				Guid item2 = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
				Guid value = (sqlDataReader.IsDBNull(2) ? Guid.Empty : sqlDataReader.GetGuid(2));
				Tuple<Guid, Guid> key2 = Tuple.Create(item, item2);
				dictionary[key2] = value;
			}
		}
		return dictionary;
	}

	internal void Search_GetChangesXml(XmlTextWriter w, string startChangeId, string endChangeId, int maxItemSizeInKB, long maxChangesToFetch)
	{
		bool flag = true;
		if (SPKillSwitch.IsActivated(new Guid("2026708B-C5BA-43A9-871B-E75E0EC0000C"), "2018/03/05", "CheckReadOnlyIntentForSearch"))
		{
			flag = false;
		}
		ULS.SendTraceTag(36499485u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetChanges will be called with readonlyintent ({0})", flag);
		bool flag2 = false;
		SPChangeToken sPChangeToken = new SPChangeToken(startChangeId);
		SPChangeToken sPChangeToken2 = ((endChangeId == null || endChangeId.Trim().Length == 0) ? LatestChangeToken(flag) : new SPChangeToken(endChangeId));
		SPChangeCollection changes = GetChanges(sPChangeToken, sPChangeToken2, ignoreStartNotFoundError: true, maxChangesToFetch, includeInternalSecurityPolicyChanges: false, readOnlyIntent: false);
		bool flag3 = true;
		if (flag)
		{
			if (!SPKillSwitch.IsActivated(new Guid("58F99B3A-1BEF-4639-92F2-24B479A7D6D8"), "2018/04/02", "CheckChangeTokenForSearch"))
			{
				SPChangeToken sPChangeToken3 = ((endChangeId == null || endChangeId.Trim().Length == 0) ? CurrentChangeToken : new SPChangeToken(endChangeId));
				int num = 30;
				if ((sPChangeToken3.ChangeTime - sPChangeToken2.ChangeTime).TotalMinutes > (double)num)
				{
					ULS.SendTraceTag(36762275u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Database : {0} is {1} minues behind in replay", DatabaseId, (sPChangeToken3.ChangeTime - sPChangeToken2.ChangeTime).TotalMinutes);
				}
			}
			if (changes.Count != 0)
			{
				SPChangeCollection changes2 = GetChanges(sPChangeToken, sPChangeToken2, ignoreStartNotFoundError: true, maxChangesToFetch, includeInternalSecurityPolicyChanges: false, readOnlyIntent: true);
				flag3 = CheckConsistencyWithRODB(changes, changes2);
				if (!flag3)
				{
					sPChangeToken2 = sPChangeToken;
				}
			}
		}
		w.WriteStartElement("GetChangesResult");
		if (changes.Count != 0 && flag3)
		{
			Dictionary<Tuple<Guid, Guid>, Guid> dictionary = null;
			if (SupportsWebsToParentWebs)
			{
				dictionary = GetWebToParentWebDictionary(changes);
			}
			for (int i = 0; i < changes.Count; i++)
			{
				SPChange sPChange = changes[i];
				sPChangeToken = sPChange.ChangeToken;
				SPChangeType sPChangeType = sPChange.ChangeType;
				int internalModifiedById = sPChange.InternalModifiedById;
				SPSiteLookupInfo sPSiteLookupInfo = null;
				Guid guid = Guid.Empty;
				sPSiteLookupInfo = SPSiteCache.LookupById(sPChange.SiteId, WebApplication.Farm);
				if (sPSiteLookupInfo != null)
				{
					guid = sPSiteLookupInfo.SiteSubscriptionId;
				}
				if (sPChange is SPChangeSite)
				{
					SPChangeSite sPChangeSite = (SPChangeSite)sPChange;
					w.WriteStartElement("Site");
					w.WriteAttributeString("ObjectId", sPChangeSite.SiteId.ToString("B"));
					w.WriteAttributeString("ParentId", DatabaseId.ToString("B"));
					if (sPChangeType == SPChangeType.Delete && sPChangeSite.IsDeletedForMigration.HasValue)
					{
						w.WriteAttributeString("IsDeletedForMigration", sPChangeSite.IsDeletedForMigration.ToString());
					}
				}
				else if (sPChange is SPChangeWeb)
				{
					SPChangeWeb sPChangeWeb = (SPChangeWeb)sPChange;
					w.WriteStartElement("Web");
					w.WriteAttributeString("ObjectId", sPChangeWeb.Id.ToString("B"));
					if (SupportsWebsToParentWebs && dictionary != null)
					{
						Tuple<Guid, Guid> key = Tuple.Create(sPChangeWeb.Id, sPChangeWeb.SiteId);
						Guid guid2 = dictionary[key];
						if (guid2 == Guid.Empty)
						{
							w.WriteAttributeString("ParentId", sPChangeWeb.SiteId.ToString("B"));
						}
						else
						{
							w.WriteAttributeString("ParentId", guid2.ToString("B"));
						}
					}
				}
				else if (sPChange is SPChangeList)
				{
					SPChangeList sPChangeList = (SPChangeList)sPChange;
					w.WriteStartElement("List");
					w.WriteAttributeString("ObjectId", sPChangeList.Id.ToString("B"));
					w.WriteAttributeString("ParentId", sPChangeList.WebId.ToString("B"));
				}
				else if (sPChange is SPChangeView)
				{
					SPChangeView sPChangeView = (SPChangeView)sPChange;
					w.WriteStartElement("View");
					w.WriteAttributeString("ObjectId", sPChangeView.Id.ToString("B"));
					w.WriteAttributeString("ParentId", sPChangeView.ListId.ToString("B"));
					w.WriteAttributeString("WebId", sPChangeView.WebId.ToString("B"));
				}
				else if (sPChange is SPChangeItem)
				{
					if (!SPKillSwitch.IsActivated(SPChangeItemKillSwitch, "7/17/2017", "SPChangeItemKillSwitch"))
					{
						SPChangeItem sPChangeItem = (SPChangeItem)sPChange;
						_ = sPChangeItem.UniqueId;
						if (sPChangeItem.DocsType == SPFileSystemObjectType.Folder)
						{
							w.WriteStartElement("Folder");
						}
						else
						{
							w.WriteStartElement("Item");
						}
						w.WriteAttributeString("ObjectId", sPChangeItem.UniqueId.ToString("B"));
						w.WriteAttributeString("ParentId", (sPChangeItem.ParentDocId.HasValue ? sPChangeItem.ParentDocId.Value : Guid.Empty).ToString("B"));
						w.WriteAttributeString("WebId", sPChangeItem.WebId.ToString("B"));
						w.WriteAttributeString("ListId", sPChangeItem.ListId.ToString("B"));
						if (sPChangeItem.DeepChange && !SPKillSwitch.IsActivated(SerializeDeepChangeKillSwitch, "11/13/2017", "SPChangeItemKillSwitch"))
						{
							w.WriteAttributeString("IsDeepChange", sPChangeItem.DeepChange.ToString().ToLowerInvariant());
						}
					}
					else
					{
						SPChangeItem sPChangeItem2 = (SPChangeItem)sPChange;
						_ = sPChangeItem2.UniqueId;
						w.WriteStartElement("Item");
						w.WriteAttributeString("ObjectId", sPChangeItem2.UniqueId.ToString("B"));
						w.WriteAttributeString("ParentId", sPChangeItem2.ListId.ToString("B"));
						w.WriteAttributeString("WebId", sPChangeItem2.WebId.ToString("B"));
						if (sPChangeItem2.DeepChange && !SPKillSwitch.IsActivated(SerializeDeepChangeKillSwitch, "11/13/2017", "SPChangeItemKillSwitch"))
						{
							w.WriteAttributeString("IsDeepChange", sPChangeItem2.DeepChange.ToString().ToLowerInvariant());
						}
					}
				}
				else if (sPChange is SPChangeUser)
				{
					SPChangeUser sPChangeUser = (SPChangeUser)sPChange;
					if ((sPChangeType != SPChangeType.Update || !sPChangeUser.IsSiteAdminChange) && (sPChangeType != SPChangeType.Delete || !sPChangeUser.RequiresSiteLevelSecurityUpdate))
					{
						continue;
					}
					sPChangeType = SPChangeType.AssignmentDelete;
					w.WriteStartElement("Site");
					w.WriteAttributeString("ObjectId", sPChangeUser.SiteId.ToString("B"));
					w.WriteAttributeString("ParentId", DatabaseId.ToString("B"));
				}
				else
				{
					if (!(sPChange is SPChangeGroup))
					{
						continue;
					}
					SPChangeGroup sPChangeGroup = (SPChangeGroup)sPChange;
					if (sPChangeType == SPChangeType.Delete && sPChangeGroup.RequiresSiteLevelSecurityUpdate)
					{
						sPChangeType = SPChangeType.AssignmentDelete;
						w.WriteStartElement("Site");
						w.WriteAttributeString("ObjectId", sPChangeGroup.SiteId.ToString("B"));
						w.WriteAttributeString("ParentId", DatabaseId.ToString("B"));
					}
					else
					{
						if (sPChangeType != SPChangeType.MemberAdd && sPChangeType != SPChangeType.MemberDelete)
						{
							continue;
						}
						w.WriteStartElement("Group");
						w.WriteAttributeString("ObjectId", sPChangeGroup.Id.ToString());
					}
				}
				w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
				w.WriteAttributeString("SiteId", sPChange.SiteId.ToString("B"));
				w.WriteAttributeString("ChangeTime", (sPChange.ChangeToken != null) ? sPChange.ChangeToken.ChangeTime.ToString("u") : sPChange.Time.ToString("u"));
				w.WriteAttributeString("ChangeType", sPChangeType.ToString());
				w.WriteAttributeString("EventId", sPChange.ChangeNumber.ToString());
				w.WriteAttributeString("IsUserChange", (internalModifiedById != 1073741823 && internalModifiedById != 1073741822).ToString().ToLowerInvariant());
				w.WriteEndElement();
			}
		}
		else
		{
			sPChangeToken = sPChangeToken2;
		}
		flag2 = sPChangeToken != sPChangeToken2;
		w.WriteStartElement("MoreChanges");
		w.WriteString(flag2.ToString());
		w.WriteEndElement();
		w.WriteStartElement("StartChangeId");
		w.WriteString(sPChangeToken.ToString());
		w.WriteEndElement();
		w.WriteStartElement("EndChangeId");
		w.WriteString(sPChangeToken2.ToString());
		w.WriteEndElement();
		w.WriteEndElement();
	}

	private bool CheckConsistencyWithRODB(SPChangeCollection spChangeCollection, SPChangeCollection spChangeCollectionRO)
	{
		bool flag = true;
		if (spChangeCollection.Count > spChangeCollectionRO.Count)
		{
			ULS.SendTraceTag(36499486u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ChangeCount : {0}  > ChangeCountRO : {1} in database : {2}, returning no changes", spChangeCollection.Count, spChangeCollectionRO.Count, DatabaseId);
			flag = false;
		}
		int i = 0;
		if (flag)
		{
			for (i = 0; i < spChangeCollection.Count; i++)
			{
				if (spChangeCollection[i].ChangeNumber != spChangeCollectionRO[i].ChangeNumber)
				{
					ULS.SendTraceTag(36499487u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ChangeNumber : {0}  != ChangeNumberRO : {1} in database : {2}, returning no changes", spChangeCollection[i].ChangeNumber, spChangeCollectionRO[i].ChangeNumber, DatabaseId);
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			int num = 30;
			if ((DateTime.UtcNow - spChangeCollection[i].ChangeTime).TotalMinutes > (double)num)
			{
				ULS.SendTraceTag(36499488u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Database : {0} is {1} minues behind in replay", DatabaseId, (DateTime.UtcNow - spChangeCollection[i].ChangeTime).TotalMinutes);
			}
			return false;
		}
		return true;
	}

	private bool EnableEmitItemsInGroupCrawl()
	{
		if (SupportsItemsWithParentIdsInGroupCrawl)
		{
			return !SPKillSwitch.IsActivated(EnableEmitItemsInGroupCrawlKillSwitchId, "10/03/2017", "EnableEmitItemsInGroupCrawl");
		}
		return false;
	}

	private List<ScopeInfoWithItems> GetScopeInfoForPrincipal(Guid siteId, int groupId, long maxToReturn, ref bool hasRoleAssignmentAtRootWeb)
	{
		List<ScopeInfoWithItems> list = new List<ScopeInfoWithItems>();
		using (SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_SecGetWebListAndItemIdsForPrincipal(siteId, groupId, maxToReturn))
		{
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				hasRoleAssignmentAtRootWeb = sqlDataReader.GetBoolean(0);
			}
			if (!hasRoleAssignmentAtRootWeb && sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					ScopeInfoWithItems scopeInfoWithItems = new ScopeInfoWithItems();
					scopeInfoWithItems.WebId = sqlDataReader.GetGuid(0);
					if (sqlDataReader[1] != DBNull.Value)
					{
						scopeInfoWithItems.ListId = sqlDataReader.GetGuid(1);
					}
					if (sqlDataReader[2] != DBNull.Value)
					{
						scopeInfoWithItems.ItemId = sqlDataReader.GetGuid(2);
					}
					if (sqlDataReader[3] != DBNull.Value)
					{
						scopeInfoWithItems.ParentId = sqlDataReader.GetGuid(3);
					}
					list.Add(scopeInfoWithItems);
				}
			}
		}
		return list;
	}

	internal void Search_GetChangesFromPartialChangeXml(XmlTextWriter w, Guid guidSiteId, string strGroupId)
	{
		int num = int.Parse(strGroupId);
		SPSiteLookupInfo sPSiteLookupInfo = null;
		Guid guid = Guid.Empty;
		sPSiteLookupInfo = SPSiteCache.LookupById(guidSiteId, WebApplication.Farm);
		if (sPSiteLookupInfo != null)
		{
			guid = sPSiteLookupInfo.SiteSubscriptionId;
		}
		if (EnableEmitItemsInGroupCrawl())
		{
			List<ScopeInfoWithItems> list = null;
			bool hasRoleAssignmentAtRootWeb = false;
			list = GetScopeInfoForPrincipal(guidSiteId, num, 50L, ref hasRoleAssignmentAtRootWeb);
			w.WriteStartElement("GetChangesFromPartialChangeResult");
			if (hasRoleAssignmentAtRootWeb || (long)list.Count >= 50L)
			{
				ULS.SendTraceTag(25003016u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Too many items: {0} returned. Max is {1}. Recrawling the Site {2}.", list.Count.ToString(), 50u.ToString(), guidSiteId.ToString("B"));
				w.WriteStartElement("Site");
				w.WriteAttributeString("ObjectId", guidSiteId.ToString("B"));
				w.WriteAttributeString("ParentId", DatabaseId.ToString("B"));
				w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
				w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
				w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
				w.WriteEndElement();
			}
			else
			{
				using SPSite sPSite = new SPSite(guidSiteId);
				if (!SPKillSwitch.IsActivated(ThrowForNoIndexableContent, "9/25/2017", "CPS - ignore non-indexable content in Search_GetChangesFromPartialChangeXml") && sPSite.IsSiteMaster)
				{
					ULS.SendTraceTag(25003017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Ingoring site ID {0} which is a sitemaster.", sPSite.ID.ToString("B"));
					w.WriteEndElement();
					return;
				}
				foreach (ScopeInfoWithItems item in list)
				{
					using SPWeb sPWeb = sPSite.OpenWeb(item.WebId);
					if (sPWeb.NoCrawl)
					{
						continue;
					}
					if (!item.ListId.HasValue)
					{
						w.WriteStartElement("Web");
						w.WriteAttributeString("ObjectId", item.WebId.ToString("B"));
						w.WriteAttributeString("ParentId", guidSiteId.ToString("B"));
						w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
						goto IL_03d2;
					}
					SPList sPList = null;
					sPList = sPWeb.Lists.GetList(new Guid(item.ListId.Value.ToString("B")), fetchMetadata: true, fetchSecurityData: false);
					if (sPList == null || sPList.NoCrawl || sPList.Hidden)
					{
						continue;
					}
					if (item.ItemId.HasValue && item.ParentId.HasValue)
					{
						w.WriteStartElement("Item");
						w.WriteAttributeString("ObjectId", item.ItemId.Value.ToString("B"));
						w.WriteAttributeString("ParentId", item.ParentId.Value.ToString("B"));
						w.WriteAttributeString("WebId", item.WebId.ToString("B"));
						w.WriteAttributeString("ListId", item.ListId.Value.ToString("B"));
						w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
					}
					else
					{
						w.WriteStartElement("List");
						w.WriteAttributeString("ObjectId", item.ListId.Value.ToString("B"));
						w.WriteAttributeString("ParentId", item.WebId.ToString("B"));
						w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
					}
					goto IL_03d2;
					IL_03d2:
					w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
					w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
					w.WriteEndElement();
				}
			}
		}
		else
		{
			bool hasRoleAssignmentAtRootWeb2 = false;
			List<SPSite.ScopeInfo> webAndListIdsForPrincipal = SPSite.GetWebAndListIdsForPrincipal(guidSiteId, num, base.SqlSession, ref hasRoleAssignmentAtRootWeb2);
			w.WriteStartElement("GetChangesFromPartialChangeResult");
			if (hasRoleAssignmentAtRootWeb2 || (long)webAndListIdsForPrincipal.Count >= 50L)
			{
				ULS.SendTraceTag(25003018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Too many items: {0} returned. Max is {1}. Recrawling the Site {2}.", webAndListIdsForPrincipal.Count.ToString(), 50u.ToString(), guidSiteId.ToString("B"));
				w.WriteStartElement("Site");
				w.WriteAttributeString("ObjectId", guidSiteId.ToString("B"));
				w.WriteAttributeString("ParentId", DatabaseId.ToString("B"));
				w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
				w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
				w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
				w.WriteEndElement();
			}
			else
			{
				using SPSite sPSite2 = new SPSite(guidSiteId);
				if (!SPKillSwitch.IsActivated(ThrowForNoIndexableContent, "9/25/2017", "CPS - ignore non-indexable content in Search_GetChangesFromPartialChangeXml") && sPSite2.IsSiteMaster)
				{
					ULS.SendTraceTag(25003019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Search_GetChangesFromPartialChangeXml: Ingoring site ID {0} which is a sitemaster.", sPSite2.ID.ToString("B"));
					w.WriteEndElement();
					return;
				}
				foreach (SPSite.ScopeInfo item2 in webAndListIdsForPrincipal)
				{
					using SPWeb sPWeb2 = sPSite2.OpenWeb(item2.WebId);
					if (!sPWeb2.NoCrawl)
					{
						if (!item2.ListId.HasValue)
						{
							w.WriteStartElement("Web");
							w.WriteAttributeString("ObjectId", item2.WebId.ToString("B"));
							w.WriteAttributeString("ParentId", guidSiteId.ToString("B"));
							w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
							goto IL_0710;
						}
						SPList sPList2 = null;
						sPList2 = sPWeb2.Lists.GetList(new Guid(item2.ListId.Value.ToString("B")), fetchMetadata: true, fetchSecurityData: false);
						if (sPList2 != null && !sPList2.NoCrawl && !sPList2.Hidden)
						{
							w.WriteStartElement("List");
							w.WriteAttributeString("ObjectId", item2.ListId.Value.ToString("B"));
							w.WriteAttributeString("ParentId", item2.WebId.ToString("B"));
							w.WriteAttributeString("ChangeType", SPChangeType.MemberAdd.ToString());
							goto IL_0710;
						}
					}
					goto end_IL_05ea;
					IL_0710:
					w.WriteAttributeString("SiteSubscriptionId", guid.ToString("B"));
					w.WriteAttributeString("SiteId", guidSiteId.ToString("B"));
					w.WriteEndElement();
					end_IL_05ea:;
				}
			}
		}
		w.WriteEndElement();
	}

	public SPChangeCollection GetChanges(SPChangeQuery query)
	{
		return new SPChangeCollection(this, query);
	}

	public bool IsSiteScheduledForDeletion(Guid siteId)
	{
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_IsSiteScheduledForDeletion(siteId))
		{
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue > 0)
			{
				return true;
			}
		}
		return false;
	}

	public string Repair(bool DeleteCorruption)
	{
		uint orphanCount;
		return RepairCore(DeleteCorruption, collectResults: true, out orphanCount);
	}

	internal string RepairCore(bool DeleteCorruption, bool collectResults, out uint orphanCount)
	{
		StringBuilder stringBuilder = new StringBuilder();
		uint pcSites = 0u;
		uint pcWebs = 0u;
		object pvarSubwebs = null;
		uint pcSubwebs = 0u;
		object pvarRootDocs = null;
		uint pcRootDocs = 0u;
		object pvarLists = null;
		uint pcLists = 0u;
		object pvarResults = null;
		bool[] array = null;
		List<SPMissingSecurityScope> list = null;
		object pvarSites;
		object pvarWebs;
		if (!DeleteCorruption)
		{
			SPFarm.Request.DetectOrphans(base.Id, out pvarSites, out pcSites, out pvarWebs, out pcWebs, out pvarSubwebs, out pcSubwebs, out pvarRootDocs, out pcRootDocs, out pvarLists, out pcLists);
		}
		else
		{
			SPFarm.Request.RepairOrphans(base.Id, out pvarSites, out pcSites, out pvarWebs, out pcWebs, out pvarSubwebs, out pcSubwebs, out pvarRootDocs, out pcRootDocs, out pvarLists, out pcLists, out pvarResults);
			if (pvarResults != null)
			{
				array = (bool[])pvarResults;
			}
		}
		list = CorruptionChecker.CheckForMissingSecurityScopesCore(DeleteCorruption);
		orphanCount = pcSites + pcWebs + pcSubwebs + pcRootDocs + pcLists + (uint)list.Count;
		if (!collectResults)
		{
			return string.Empty;
		}
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement("OrphanedObjects");
		xmlTextWriter.WriteAttributeString("Count", orphanCount.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.Formatting = Formatting.Indented;
		SPConfigurationDatabase configurationDatabase = SPFarm.Local.ConfigurationDatabase;
		object[,] array2 = (object[,])pvarSites;
		for (uint num = 0u; num < pcSites; num++)
		{
			Guid siteId = new Guid((byte[])array2[0u, num]);
			xmlTextWriter.WriteStartElement("Orphan");
			xmlTextWriter.WriteAttributeString("Type", "SPSite");
			xmlTextWriter.WriteAttributeString("Id", siteId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			if (pvarResults != null)
			{
				xmlTextWriter.WriteAttributeString("Deleted", array[num] ? "Yes" : "No");
				if (array[num])
				{
					configurationDatabase.RemoveSite(siteId, base.Id);
				}
			}
			xmlTextWriter.WriteEndElement();
		}
		array2 = (object[,])pvarWebs;
		for (uint num = 0u; num < pcWebs; num++)
		{
			xmlTextWriter.WriteStartElement("Orphan");
			xmlTextWriter.WriteAttributeString("Type", "SPWeb");
			xmlTextWriter.WriteAttributeString("Name", (string)array2[1u, num]);
			xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[0u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
			if (pvarResults != null)
			{
				xmlTextWriter.WriteAttributeString("Deleted", array[num + pcSites] ? "Yes" : "No");
			}
			xmlTextWriter.WriteEndElement();
		}
		array2 = (object[,])pvarSubwebs;
		for (uint num = 0u; num < pcSubwebs; num++)
		{
			xmlTextWriter.WriteStartElement("Orphan");
			xmlTextWriter.WriteAttributeString("Type", "SPWeb");
			xmlTextWriter.WriteAttributeString("Name", (string)array2[1u, num]);
			xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[0u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
			if (pvarResults != null)
			{
				xmlTextWriter.WriteAttributeString("Deleted", array[num + pcSites + pcWebs] ? "Yes" : "No");
			}
			xmlTextWriter.WriteEndElement();
		}
		if (pvarRootDocs != null)
		{
			array2 = (object[,])pvarRootDocs;
			for (uint num = 0u; num < pcRootDocs; num++)
			{
				xmlTextWriter.WriteStartElement("Orphan");
				xmlTextWriter.WriteAttributeString("Type", "SPWeb");
				xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[0u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("SiteId", new Guid((byte[])array2[1u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
				if (pvarResults != null)
				{
					xmlTextWriter.WriteAttributeString("Deleted", array[num + pcSites + pcWebs + pcSubwebs] ? "Yes" : "No");
				}
				xmlTextWriter.WriteEndElement();
			}
		}
		array2 = (object[,])pvarLists;
		for (uint num = 0u; num < pcLists; num++)
		{
			xmlTextWriter.WriteStartElement("Orphan");
			xmlTextWriter.WriteAttributeString("Type", "SPList");
			if (array2[1u, num] != null)
			{
				xmlTextWriter.WriteAttributeString("Name", (string)array2[1u, num]);
			}
			xmlTextWriter.WriteAttributeString("Id", new Guid((byte[])array2[0u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
			if (array2[3u, num] != null)
			{
				xmlTextWriter.WriteAttributeString("SiteId", new Guid((byte[])array2[3u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
			}
			if (array2[2u, num] != null)
			{
				xmlTextWriter.WriteAttributeString("WebId", new Guid((byte[])array2[2u, num]).ToString("B").ToUpper(CultureInfo.InvariantCulture));
			}
			if (pvarResults != null)
			{
				xmlTextWriter.WriteAttributeString("Deleted", array[num + pcSites + pcWebs + pcSubwebs + pcRootDocs] ? "Yes" : "No");
			}
			xmlTextWriter.WriteEndElement();
		}
		foreach (SPMissingSecurityScope item in list)
		{
			xmlTextWriter.WriteStartElement("Orphan");
			xmlTextWriter.WriteAttributeString("Type", "SecurityScope");
			xmlTextWriter.WriteAttributeString("SiteId", item.SiteId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			xmlTextWriter.WriteAttributeString("Name", item.ScopeUrl);
			xmlTextWriter.WriteAttributeString("InRecycleBin", item.InRecycleBin ? "Yes" : "No");
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Close();
		return stringBuilder.ToString();
	}

	public string RepairSiteOrphans(bool repair, bool force, bool noRetention = false)
	{
		SPContentDatabaseIntegrity sPContentDatabaseIntegrity = new SPContentDatabaseIntegrity(WebApplication, this, standalone: true, SPManager.Instance.Log);
		sPContentDatabaseIntegrity.CheckSiteOrphans();
		if (repair)
		{
			sPContentDatabaseIntegrity.RepairSiteOrphans(force, noRetention);
		}
		if (sPContentDatabaseIntegrity.TestResults.Count > 0)
		{
			return sPContentDatabaseIntegrity.GetResult();
		}
		return string.Empty;
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual void Migrate()
	{
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public virtual void Migrate(bool includeChildren)
	{
	}

	public override void Upgrade(bool recursively)
	{
		SPWebApplication sPWebApplication = (SPWebApplication)UpgradeContext[typeof(SPWebApplication)];
		try
		{
			SPDatabase.GetSqlVersion(base.SqlSession, out var _, out var _, out var _, out var _, out var _);
		}
		catch (SqlException)
		{
			base.UpgradeManager.Log.ErrorTag(2461980u, string.Format(CultureInfo.InvariantCulture, "Database [{0}] isn't responding. Skip upgrading", new object[1] { this }));
			return;
		}
		if (sPWebApplication == null)
		{
			sPWebApplication = WebApplication;
		}
		if (sPWebApplication == null)
		{
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Fail to find the parent SPWebApplication when upgrading Content Database {0}", new object[1] { this }));
		}
		bool flag = SPFarm.Local.CurrentUserIsAdministrator();
		try
		{
			RunWithConcurrencyRetries(delegate
			{
				InUpgradeSession = true;
				Update();
			});
			if (flag)
			{
				SPSecurity.RunAsUser(SPUserToken.SystemAccount, delegate
				{
					base.Upgrade(recursively);
				});
			}
			else
			{
				base.Upgrade(recursively);
			}
		}
		finally
		{
			RunWithConcurrencyRetries(delegate
			{
				InUpgradeSession = false;
				Update();
			});
			Invalidate();
			base.UpgradeManager.UpgradeContext[typeof(SPWebApplication)] = null;
		}
	}

	public void Move(SPContentDatabase destinationDb, List<SPSite> sitesToMove, out Dictionary<SPSite, string> failedSites)
	{
		Move(destinationDb, sitesToMove, null, out failedSites);
	}

	public void Move(SPContentDatabase destinationDb, List<SPSite> sitesToMove, Dictionary<string, string> rbsProviderMap, out Dictionary<SPSite, string> failedSites)
	{
		Dictionary<SPDeletedSite, string> failedDeletedSites = null;
		Move(destinationDb, sitesToMove, null, rbsProviderMap, out failedSites, out failedDeletedSites);
	}

	internal void Move(SPContentDatabase destinationDb, List<SPSite> sitesToMove, List<SPDeletedSite> deletedSitesToMove, Dictionary<string, string> rbsProviderMap, out Dictionary<SPSite, string> failedSites, out Dictionary<SPDeletedSite, string> failedDeletedSites, bool copyEvents = false)
	{
		using (new SPMonitoredScope("SPContentDatabase Move SPSites", TraceSeverity.Medium))
		{
			Dictionary<int, int> dictionary = null;
			if (destinationDb == null)
			{
				throw new ArgumentNullException("destinationDb");
			}
			if (WebApplication == null || destinationDb.WebApplication == null || WebApplication.Id != destinationDb.WebApplication.Id)
			{
				throw new SPException(SPResource.GetString("DBMergeDifferentWebApplication"));
			}
			if (destinationDb.MaximumSiteCount == destinationDb.CurrentSiteCount)
			{
				throw new SPException(SPResource.GetString("ContentDatabaseMaxQuota", destinationDb.Name));
			}
			if (rbsProviderMap != null)
			{
				SPRemoteBlobStorageSettings remoteBlobStorageSettings = RemoteBlobStorageSettings;
				SPRemoteBlobStorageSettings remoteBlobStorageSettings2 = destinationDb.RemoteBlobStorageSettings;
				if (!remoteBlobStorageSettings.Enabled)
				{
					ULS.SendTraceTag(1832347761u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Source database is not RBS-enabled.");
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
				}
				if (!remoteBlobStorageSettings2.Enabled)
				{
					ULS.SendTraceTag(1832347762u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Target database is not RBS-enabled.");
					throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
				}
				SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(base.SqlSession);
				Dictionary<string, int> dictionary2 = sqlRemoteBlobSession.ListProvidersWithIds();
				SqlRemoteBlobSession sqlRemoteBlobSession2 = new SqlRemoteBlobSession(destinationDb.SqlSession);
				Dictionary<string, int> dictionary3 = sqlRemoteBlobSession2.ListProvidersWithIds();
				dictionary = new Dictionary<int, int>(rbsProviderMap.Count);
				foreach (KeyValuePair<string, string> item in rbsProviderMap)
				{
					if (!dictionary2.TryGetValue(item.Key, out var value))
					{
						ULS.SendTraceTag(1832347763u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Provider {0} not registered in source database {1}.", item.Key, Name);
						throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
					}
					if (!dictionary3.TryGetValue(item.Value, out var value2))
					{
						ULS.SendTraceTag(1832347764u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Shallow site move: Provider {0} not registered in target database {1}.", item.Value, destinationDb.Name);
						throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("rbsProviderMap");
					}
					dictionary.Add(value, value2);
				}
			}
			SPSiteCollectionCopier sPSiteCollectionCopier = new SPSiteCollectionCopier(this, destinationDb, sitesToMove, deletedSitesToMove);
			sPSiteCollectionCopier.MoveInternal(SiteLockModifier.NoChange, dictionary, out failedSites, out failedDeletedSites, copyEvents);
		}
	}

	public bool DoesSiteMasterExist(string templateName, uint language, int compatibilityLevel)
	{
		return SiteMasterManager.DoesSiteMasterExist(templateName, language, compatibilityLevel);
	}

	public bool DoesSiteMasterExist(string templateName, uint language, int compatibilityLevel, bool honorSoftLock)
	{
		return SiteMasterManager.DoesSiteMasterExist(templateName, language, compatibilityLevel, honorSoftLock);
	}

	public void EnsureSiteMasterExists(string templateName, uint language, int compatibilityLevel)
	{
		SiteMasterManager.EnsureSiteMaster(templateName, language, compatibilityLevel);
	}

	public SPWorkItemCollection GetActiveWorkItems(Guid workItemType)
	{
		return new SPWorkItemCollection(this, workItemType);
	}

	public void GetWorkItems(SPWorkItemCollection workItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		GetWorkItems(workItems, null, null, out dwColCount, out dwRowCount, out varWorkItems);
	}

	private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		GetWorkItems(workItems, siteId, userId, null, null, getFutureWorkitems: false, out dwColCount, out dwRowCount, out varWorkItems);
	}

	private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, bool getFutureWorkitems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		GetWorkItems(workItems, siteId, userId, null, null, getFutureWorkitems, out dwColCount, out dwRowCount, out varWorkItems);
	}

	private SPSqlCommand GetRunnableWorkItemsSproc(bool getFutureWorkitems, SPWorkItemCollection workItems, Guid? siteId, int? userId, Guid? subType, string textPayload)
	{
		if (userId.HasValue && !siteId.HasValue)
		{
			throw new ArgumentException(null, "siteId");
		}
		Guid workItemType = workItems.WorkItemType;
		if (SupportsGetFutureDatedRunnableWorkItems && getFutureWorkitems)
		{
			Guid? processingId = workItems.ProcessingId;
			Guid? siteId2 = siteId;
			Guid? workItemType2 = workItemType;
			int? maxFetchSize = workItems.ProcessingBatchSize;
			int? throttleThreshold = workItems.ProcessingThrottle;
			int? userId2 = userId;
			return SPStoredProceduresContent.proc_GetRunnableWorkItems(processingId, siteId2, workItemType2, null, maxFetchSize, throttleThreshold, userId2, subType, textPayload ?? null, getFutureWorkitems);
		}
		Guid? processingId2 = workItems.ProcessingId;
		Guid? siteId3 = siteId;
		Guid? workItemType3 = workItemType;
		int? maxFetchSize2 = workItems.ProcessingBatchSize;
		int? throttleThreshold2 = workItems.ProcessingThrottle;
		int? userId3 = userId;
		return SPStoredProceduresContent.proc_GetRunnableWorkItems(processingId2, siteId3, workItemType3, null, maxFetchSize2, throttleThreshold2, userId3, subType, textPayload ?? null, null);
	}

	private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, Guid? subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		GetWorkItems(workItems, siteId, userId, subType, textPayload, getFutureWorkitems: false, out dwColCount, out dwRowCount, out varWorkItems);
	}

	private void GetWorkItems(SPWorkItemCollection workItems, Guid? siteId, int? userId, Guid? subType, string textPayload, bool getFutureWorkitems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (userId.HasValue && !siteId.HasValue)
		{
			throw new ArgumentException(null, "siteId");
		}
		dwColCount = 0u;
		dwRowCount = 0u;
		varWorkItems = null;
		try
		{
			uint num = 0u;
			int num2 = 16;
			object[,] array = null;
			Guid workItemType = workItems.WorkItemType;
			using SPSqlCommand sPSqlCommand = GetRunnableWorkItemsSproc(getFutureWorkitems, workItems, siteId, userId, subType, textPayload);
			if (!SupportsGetRunnableWorkItemsForUser && userId.HasValue)
			{
				sPSqlCommand.Parameters.RemoveAt("@UserId");
			}
			sPSqlCommand.CommandTimeout = 300;
			SqlSession sqlSession = base.SqlSession;
			if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > sPSqlCommand.CommandTimeout)
			{
				sqlSession = new SqlSession(sqlSession);
				sqlSession.MinimumCommandTimeout = sPSqlCommand.CommandTimeout;
			}
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				int num3 = 0;
				ArrayList arrayList = new ArrayList();
				num = 0u;
				while (sqlDataReader.Read())
				{
					object[] array2 = new object[num2];
					sqlDataReader.GetValues(array2);
					arrayList.Add(array2);
					num++;
				}
				array = new object[num2, num];
				IEnumerator enumerator = arrayList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object[] array3 = (object[])enumerator.Current;
					for (int i = 0; i < num2; i++)
					{
						array[i, num3] = array3[i];
					}
					num3++;
				}
			}
			varWorkItems = array;
			dwColCount = (uint)num2;
			dwRowCount = num;
			if (dwRowCount != 0)
			{
				try
				{
					ULS.SendTraceTag(959657571u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "WorkItems: Type {0}: Dequeued {1} work items by database work item host", workItemType.ToString(), dwRowCount);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943208564u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex.ToString());
			throw;
		}
	}

	void ISPWorkItemHost.GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		throw new NotSupportedException();
	}

	internal void GetWorkItemsForUser(SPWorkItemCollection workItems, Guid siteId, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException(null, "siteId");
		}
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		dwColCount = 0u;
		dwRowCount = 0u;
		varWorkItems = null;
		if (SupportsGetRunnableWorkItemsForUser)
		{
			GetWorkItems(workItems, siteId, userId, out dwColCount, out dwRowCount, out varWorkItems);
		}
	}

	internal void GetWorkItemsForUser(SPWorkItemCollection workItems, Guid siteId, int userId, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException(null, "siteId");
		}
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		dwColCount = 0u;
		dwRowCount = 0u;
		varWorkItems = null;
		if (SupportsGetRunnableWorkItemsForUser)
		{
			if (getFutureWorkItems)
			{
				GetWorkItems(workItems, siteId, userId, getFutureWorkItems, out dwColCount, out dwRowCount, out varWorkItems);
			}
			else
			{
				GetWorkItems(workItems, siteId, userId, out dwColCount, out dwRowCount, out varWorkItems);
			}
		}
	}

	void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		throw new NotSupportedException();
	}

	void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		throw new NotSupportedException();
	}

	internal void GetWorkItemsWithPayload(SPWorkItemCollection workItems, Guid siteId, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException(null, "siteId");
		}
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		if (string.IsNullOrEmpty(textPayload))
		{
			throw new ArgumentNullException("textPayload");
		}
		dwColCount = 0u;
		dwRowCount = 0u;
		varWorkItems = null;
		if (SupportsGetWorkItemsWithPayload)
		{
			GetWorkItems(workItems, siteId, userId, subType, textPayload, out dwColCount, out dwRowCount, out varWorkItems);
		}
	}

	internal void GetWorkItemsWithPayload(SPWorkItemCollection workItems, Guid siteId, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException(null, "siteId");
		}
		if (userId < 0)
		{
			throw new ArgumentException(null, "userId");
		}
		if (string.IsNullOrEmpty(textPayload))
		{
			throw new ArgumentNullException("textPayload");
		}
		dwColCount = 0u;
		dwRowCount = 0u;
		varWorkItems = null;
		if (SupportsGetWorkItemsWithPayload)
		{
			GetWorkItems(workItems, siteId, userId, subType, textPayload, getFutureWorkItems, out dwColCount, out dwRowCount, out varWorkItems);
		}
	}

	internal SPWorkItem GetWorkItem(Guid siteId, Guid workItemId)
	{
		SPWorkItem result = null;
		try
		{
			object[,] array = null;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWorkItems(siteId, null, null, null, workItemId))
			{
				using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
				while (sqlDataReader.Read())
				{
					if (array != null)
					{
						ULS.SendTraceTag(35787484u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Unexpected data retrieved for work item ID '{0}'", workItemId);
						break;
					}
					int num = 16;
					int num2 = Math.Min(num, sqlDataReader.FieldCount);
					array = new object[num, 1];
					int i;
					for (i = 0; i < num2; i++)
					{
						array[i, 0] = sqlDataReader.GetValue(i);
					}
					for (; i < num; i++)
					{
						array[i, 0] = null;
					}
				}
			}
			if (array != null)
			{
				SPWorkItemCollection workItems = new SPWorkItemCollection(this, Guid.Empty);
				result = new SPWorkItem(workItems, array, 0u);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35787485u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception from query to get work item '{0}': {1}", workItemId, ex);
		}
		return result;
	}

	internal SPContentDatabase(SPDatabaseServiceInstance serviceInstance, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, int nWarningSiteCount, int nMaximumSiteCount, SPObjectStatus status)
		: base(strDatabaseName, serviceInstance)
	{
		base.Username = strDatabaseUsername;
		Details["Username"] = strDatabaseUsername;
		base.Password = strDatabasePassword;
		Status = status;
		WarningSiteCount = nWarningSiteCount;
		MaximumSiteCount = nMaximumSiteCount;
		((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade = true;
		Details["SupportsSnapshotUpgrade"] = "true";
	}

	internal SPContentDatabase(SPDatabaseServiceInstance serviceInstance, string strDatabaseName, string strDatabaseUsername, string strDatabasePassword, string strDatabaseFailOverServer, int nWarningSiteCount, int nMaximumSiteCount, SPObjectStatus status, bool bIsSqlAzure)
		: base(strDatabaseName, serviceInstance)
	{
		SetIsSqlAzure(bIsSqlAzure);
		if (!string.IsNullOrEmpty(strDatabaseUsername))
		{
			base.Username = strDatabaseUsername;
			Details["Username"] = strDatabaseUsername;
			base.Password = strDatabasePassword;
		}
		Status = status;
		WarningSiteCount = nWarningSiteCount;
		MaximumSiteCount = nMaximumSiteCount;
		((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade = true;
		Details["SupportsSnapshotUpgrade"] = "true";
		if (!string.IsNullOrEmpty(strDatabaseFailOverServer))
		{
			AddFailoverServiceInstance(strDatabaseFailOverServer);
			Details["FailoverServiceInstance"] = strDatabaseFailOverServer;
		}
		m_IsUpdate = false;
	}

	protected override void Validate()
	{
		base.Validate();
		if (m_nWarningSiteCount < 0 || m_nMaximumSiteCount < 0 || m_nMaximumSiteCount <= m_nWarningSiteCount || m_nMaximumSiteCount < m_nCurrentSiteCount)
		{
			throw new SPException(SPResource.GetString("CapacitySettingsOutOfRange"));
		}
	}

	public static bool AreContentDatabasesCompatibleForCopy(SPContentDatabase sourceContentDatabase, SPContentDatabase targetContentDatabase)
	{
		if (sourceContentDatabase == null)
		{
			throw new ArgumentNullException("sourceContentDatabase");
		}
		if (targetContentDatabase == null)
		{
			throw new ArgumentNullException("targetContentDatabase");
		}
		if (!targetContentDatabase.IsValidSchemaForRestore(sourceContentDatabase.SchemaVersion))
		{
			ULS.SendTraceTag(5018322u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Schema version of source database {0} is not compatible with the target DB version {1}", sourceContentDatabase.SchemaVersion, targetContentDatabase.SchemaVersion);
			return false;
		}
		try
		{
			Dictionary<Type, Version> dictionary = new Dictionary<Type, Version>();
			foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)sourceContentDatabase.DatabaseExtensions)
			{
				dictionary.Add(item.GetType(), item.Version);
			}
			SPSqlPartitionManager sPSqlPartitionManager = new SPSqlPartitionManager(targetContentDatabase.GetSchemasIncludingExtensions(), new SPLog("BACKUP"));
			sPSqlPartitionManager.VerifyExtensionVersions(targetContentDatabase, dictionary);
			return true;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(5018323u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception while checking extension versions: {0}", ex);
			return false;
		}
	}

	internal bool IsValidSchemaForRestore(Version restoreVer)
	{
		if (restoreVer > SchemaVersion)
		{
			return false;
		}
		foreach (SPContentDatabaseAction item in Microsoft.SharePoint.Upgrade.SPUtility.GetActionsBySequence<SPContentDatabaseSequence, SPContentDatabaseAction>())
		{
			TargetSchemaVersionAttribute versionAttribute = item.VersionAttribute;
			if (restoreVer < versionAttribute.TargetSchemaVersion && versionAttribute.TargetSchemaVersion <= SchemaVersion && versionAttribute.BreaksSerialization)
			{
				ULS.SendTraceTag(4468953u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Content Database Upgrade Action {0} is unsafe because it breaks serialization.", versionAttribute.TargetSchemaVersion);
				return false;
			}
		}
		return true;
	}

	internal void RenameHostHeaderSite(Guid siteId, string newHostHeader)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RenameHostHeaderSite(siteId, newHostHeader);
		try
		{
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", "http://" + newHostHeader), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	internal void RenameHostHeaderSites(Uri currentHostHeader, Uri newHostHeader, Guid subscriptionID, bool skipSiteMapUpdate)
	{
		RenameHostHeaderSites(currentHostHeader, newHostHeader, subscriptionID, skipSiteMapUpdate, skipFailures: false);
	}

	internal void RenameHostHeaderSites(Uri currentHostHeader, Uri newHostHeader, Guid subscriptionID, bool skipSiteMapUpdate, bool skipFailures)
	{
		if (currentHostHeader == null)
		{
			throw new ArgumentNullException("currentHostHeader");
		}
		if (newHostHeader == null)
		{
			throw new ArgumentNullException("newHostHeader");
		}
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RenameSiteHostHeaderBulk(currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri, subscriptionID))
		{
			ULS.SendTraceTag(25264970u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Start bulk updating host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'.", Name, subscriptionID, currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri);
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				if (!skipFailures)
				{
					ULS.SendTraceTag(36262538u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "FAILED renaming host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'. Error code - {4}", Name, subscriptionID, currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri, (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand.ReturnValue));
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Failed renaming host header site {0}", new object[1] { currentHostHeader.AbsoluteUri }), (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand.ReturnValue));
				}
				ULS.SendTraceTag(36262537u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "IGNORING failure during renaming of host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'. Error code - {4}. Continuing with other DB renames...", Name, subscriptionID, currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri, (int)SPWin32ErrorHelper.HresultFromWin32((uint)sPSqlCommand.ReturnValue));
			}
			else
			{
				ULS.SendTraceTag(20755091u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Successfully updated host headers in database {0} for site subscription {1}, old value '{2}', new value '{3}'.", Name, subscriptionID, currentHostHeader.AbsoluteUri, newHostHeader.AbsoluteUri);
			}
		}
		if (!skipSiteMapUpdate)
		{
			Guid id = new Guid("a1239ac7-f414-40e5-a291-5a41044d8ae2");
			if (!SPKillSwitch.IsActivated(id, "1/6/2017", "SkipContentDBUpdateDuringHostHeaderRename"))
			{
				RefreshSitesInConfigurationDatabase(null, updateSubscriptionSettings: false, updateWithoutConcurrencyException: true);
			}
			else
			{
				RefreshSitesInConfigurationDatabase();
			}
		}
	}

	internal void SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone)
	{
		string authority = hostHeaderSiteUri.Authority;
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetZoneForUrl(siteId, authority, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme), (byte)zone);
		try
		{
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", "http://" + authority), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	internal void AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, bool overwrite)
	{
		string authority = hostHeaderSiteUri.Authority;
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddUrlToSite(siteId, authority, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme), (byte)zone, appSiteDomainId, overwrite);
		try
		{
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", "http://" + authority), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	internal void RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri)
	{
		string authority = hostHeaderSiteUri.Authority;
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RemoveUrlFromSite(siteId, authority, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme));
		try
		{
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", "http://" + authority), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	private void RestoreInclusions(SPWebApplication application)
	{
		if (!m_IsAttachedToFarm)
		{
			throw new NotSupportedException();
		}
		ULS.SendTraceTag(1920625525u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring inclusions to web application {0} based on the sites in the content database {1}.", application.Name, Name);
		try
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
			Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
			ULS.SendTraceTag(1920625526u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking the database for typical and host header sites.");
			using (SqlCommand sqlCommand = new SqlCommand("SELECT Webs.FullUrl, Sites.HostHeader FROM Webs INNER JOIN Sites ON Webs.SiteId = Sites.Id WHERE ParentWebId IS NULL"))
			{
				sqlCommand.CommandType = CommandType.Text;
				using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				while (sqlDataReader.Read())
				{
					string text = sqlDataReader.GetString(0);
					bool flag = !sqlDataReader.IsDBNull(1);
					int num = text.LastIndexOf('/');
					if (num != -1)
					{
						string key = text.Substring(0, num);
						int value = 0;
						if (flag)
						{
							dictionary3.TryGetValue(key, out value);
							value = (dictionary3[key] = value + 1);
						}
						else
						{
							dictionary.TryGetValue(key, out value);
							value = (dictionary[key] = value + 1);
						}
					}
					if (flag)
					{
						dictionary4[text] = 1;
					}
					else
					{
						dictionary2[text] = 1;
					}
				}
			}
			ULS.SendTraceTag(1920625527u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring inclusions to the web applcation {0}, based on the sites in the content database {1}.", application.Name, Name);
			RestoreInclusions(application.Prefixes, dictionary, dictionary2);
			ULS.SendTraceTag(1920625528u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring global host header inclusions, based on the sites in the content database {0}.", application.Name, Name);
			RestoreInclusions(application.WebService.HostHeaderPrefixes, dictionary3, dictionary4);
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS5765.Send(SPResource.GetString("UnableToRestoreInclusions", application.Name, Name));
			ULS.SendTraceTag(929445430u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Inclusion restoration failed with the following error: {0}", ex.ToString());
		}
	}

	private void RestoreInclusions(SPPrefixCollection prefixes, Dictionary<string, int> possibleWildcards, Dictionary<string, int> siteNames)
	{
		ULS.SendTraceTag(929445428u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Restoring wildcard inclusions.");
		bool flag = false;
		foreach (KeyValuePair<string, int> possibleWildcard in possibleWildcards)
		{
			if (possibleWildcard.Value > 1)
			{
				string key = possibleWildcard.Key;
				if (!prefixes.Contains(key) && !siteNames.ContainsKey(key))
				{
					prefixes.AddInternal(key, SPPrefixType.WildcardInclusion);
					flag = true;
				}
			}
		}
		ULS.SendTraceTag(929445429u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Restoring explicit inclusions.");
		foreach (KeyValuePair<string, int> siteName in siteNames)
		{
			string key2 = siteName.Key;
			int num = key2.LastIndexOf('/');
			if (num != -1)
			{
				string text = key2.Substring(0, num);
				if (prefixes.Contains(text) && prefixes.GetPrefixType(text) == SPPrefixType.WildcardInclusion)
				{
					continue;
				}
			}
			if (!prefixes.Contains(key2) && (!prefixes.Contains(string.Empty) || prefixes.GetPrefixType(string.Empty) != SPPrefixType.WildcardInclusion))
			{
				prefixes.AddInternal(key2, SPPrefixType.ExplicitInclusion);
				flag = true;
			}
		}
		if (flag)
		{
			prefixes.UpdateParent();
		}
	}

	public void RefreshSitesInConfigurationDatabase()
	{
		RefreshSitesInConfigurationDatabase(null);
	}

	internal void RefreshSitesInConfigurationDatabase(SPDatabase sitemapProviderDb, bool updateSubscriptionSettings = true, bool updateWithoutConcurrencyException = false)
	{
		ULS.SendTraceTag(25264971u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Refreshing sites in sitemap");
		if (SkipOrphanCheck)
		{
			return;
		}
		if (WebApplication != null && m_IsAttachedToFarm)
		{
			RegisterDatabaseToSiteMapDatabase(SPFarm.Local.Id, WebApplication.Id, sitemapProviderDb);
		}
		CleanupSiteMap(sitemapProviderDb);
		RestoreSiteMap(WebApplication, resyncMode: true, Guid.Empty, sitemapProviderDb, updateSubscriptionSettings, updateWithoutConcurrencyException);
		if (PromoteProperties())
		{
			if (updateWithoutConcurrencyException)
			{
				UpdateWithoutConcurrencyException();
			}
			else
			{
				Update();
			}
		}
		ULS.SendTraceTag(25264972u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully refreshed sites in sitemap");
	}

	internal void RestoreSiteMap(SPWebApplication application)
	{
		RestoreSiteMap(application, resyncMode: false);
	}

	internal void RestoreSiteMap(SPWebApplication application, bool resyncMode)
	{
		RestoreSiteMap(application, resyncMode, Guid.Empty);
	}

	public void RestoreSiteMap(SPWebApplication application, bool resyncMode, Guid restoreSiteId)
	{
		if (application.IsAdministrationWebApplication)
		{
			SPConfigurationDatabase configurationDatabase = SPWebService.ContentService.ConfigurationDatabase;
			RestoreSiteMap(application, resyncMode, restoreSiteId, configurationDatabase, updateSubscriptionSettings: true);
		}
		else
		{
			RestoreSiteMap(application, resyncMode, restoreSiteId, null, updateSubscriptionSettings: true);
		}
	}

	internal void RestoreSiteMap(SPWebApplication application, bool resyncMode, Guid restoreSiteId, SPDatabase sitemapProviderDb, bool updateSubscriptionSettings, bool updateWithoutConcurrencyException = false)
	{
		if (!m_IsAttachedToFarm)
		{
			throw new NotSupportedException();
		}
		string text = null;
		new List<AppSiteInfo>();
		ULS.SendTraceTag(929445431u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Restoring the site map from the content database {0}.", Name);
		if (restoreSiteId == Guid.Empty)
		{
			RestoreInclusions(application);
		}
		bool isSiteRestoreCapable = IsSiteRestoreCapable;
		string cmdText = ((!isSiteRestoreCapable) ? "\r\n            IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SubscriptionId'))\r\n            BEGIN            \r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE IF (EXISTS (SELECT id FROM syscolumns\r\n                WHERE id = object_id(N'[dbo].[Sites]') AND\r\n                    name='SiteGroupId'))\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SiteGroupId, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, NULL, S.HostHeader, W.FullUrl, S.BitFlags FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END\r\n            " : "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[AllSites]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='AppHostHeader'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, S.AppHostHeader, NULL, NULL, NULL, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam                    \r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='RedirectUrl'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, S.RedirectUrl FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                    END\r\n                END\r\n                ELSE IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SubscriptionName'))\r\n                BEGIN\r\n                    IF @SiteIdParam is NULL\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'                    \r\n                        END\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        IF (EXISTS (SELECT id FROM syscolumns WHERE id = object_id(N'[dbo].[AllSites]') AND name='SiteUrls'))\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, S.SiteUrls, S.SourceSiteId, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                        ELSE\r\n                        BEGIN\r\n                            exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, S.SubscriptionName, S.AppSiteDomainId, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL AND S.Id = @SiteId', N'@SiteId uniqueidentifier', @SiteId = @SiteIdParam\r\n                        END\r\n                    END\r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, SD.Restorable, SD.DeletionTime, NULL, NULL, NULL, NULL, NULL, NULL FROM AllSites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId LEFT OUTER JOIN SiteDeletion AS SD ON S.Id = SD.SiteId WHERE W.ParentWebId IS NULL'\r\n                END\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                exec sp_executesql N'SELECT S.Id, S.SubscriptionId, S.HostHeader, W.FullUrl, S.BitFlags, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL FROM Sites AS S INNER JOIN Webs AS W ON S.Id = W.SiteId WHERE W.ParentWebId IS NULL'\r\n            END                    \r\n            ");
		List<SPSqlRowset> list = null;
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			if (restoreSiteId != Guid.Empty)
			{
				sqlCommand.Parameters.Add("@SiteIdParam", SqlDbType.UniqueIdentifier).Value = restoreSiteId;
			}
			else
			{
				sqlCommand.Parameters.Add("@SiteIdParam", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			sqlCommand.CommandType = CommandType.Text;
			list = base.SqlSession.ExecuteReaderWithValues(sqlCommand);
		}
		int num = 0;
		int maximumSiteCount = MaximumSiteCount;
		int warningSiteCount = WarningSiteCount;
		bool flag = false;
		int num2 = 0;
		int num3 = 100;
		for (int i = 0; i < list[0].RowCount; i++)
		{
			text = null;
			object[] row = list[0].GetRow(i);
			Guid guid = (Guid)row[0];
			if (restoreSiteId != Guid.Empty && restoreSiteId != guid)
			{
				continue;
			}
			Guid siteSubscriptionId;
			if (!(row[1] is DBNull))
			{
				byte[] b = (byte[])row[1];
				siteSubscriptionId = new Guid(b);
			}
			else
			{
				siteSubscriptionId = Guid.Empty;
			}
			bool useHostHeaderAsSiteName;
			string text2;
			if (!(row[2] is DBNull))
			{
				useHostHeaderAsSiteName = true;
				uint siteFlags = 0u;
				if (!(row[4] is DBNull))
				{
					siteFlags = (uint)(int)row[4];
				}
				SPHostHeaderSiteUriScheme inputScheme = SPHostHeaderSiteUri.SchemeFromSiteFlags(siteFlags);
				string schemeString = SPHostHeaderSiteUri.GetSchemeString(inputScheme);
				text2 = schemeString + Uri.SchemeDelimiter + (string)row[2] + '/' + (string)row[3];
			}
			else
			{
				useHostHeaderAsSiteName = false;
				text2 = '/' + (string)row[3];
			}
			bool flag2 = false;
			bool flag3 = false;
			DateTime deletionTime = DateTime.MinValue;
			if (isSiteRestoreCapable && !(row[5] is DBNull))
			{
				flag2 = true;
				flag3 = (bool)row[5];
				deletionTime = (DateTime)row[6];
				if (!flag3)
				{
					continue;
				}
			}
			string text3 = null;
			string subscriptionName = null;
			string appSiteDomainId = null;
			bool flag4 = false;
			bool flag5 = false;
			if (isSiteRestoreCapable && !(row[7] is DBNull))
			{
				text3 = (string)row[7];
				if (!string.IsNullOrEmpty(text3))
				{
					flag5 = true;
					if (!Microsoft.SharePoint.Utilities.SPUtility.SplitAppSiteDomainPrefix(text3, ref subscriptionName, ref appSiteDomainId))
					{
						ULS.SendTraceTag(1628126u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Splitting the AppSiteDomainPrefix using {0} failed.", text3);
						Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1628127u, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", "AppSiteDomainPrefix");
					}
				}
			}
			if (isSiteRestoreCapable && !(row[8] is DBNull))
			{
				if (flag5)
				{
					ULS.SendTraceTag(1628128u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The AppSiteDomainPrefix column and the SubscriptionName column exist at the same time. This content db schema is unexpected");
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1628129u, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", "SubscriptionName");
				}
				subscriptionName = (string)row[8];
			}
			if (isSiteRestoreCapable && !(row[9] is DBNull))
			{
				if (flag5)
				{
					ULS.SendTraceTag(1628130u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The AppSiteDomainPrefix column and the AppSiteDomainId column exist at the same time. This content db schema is unexpected");
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1628131u, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", "AppSiteDomainId");
				}
				appSiteDomainId = (string)row[9];
			}
			List<SPSiteUrl> siteUrls = null;
			if (isSiteRestoreCapable && !(row[10] is DBNull))
			{
				siteUrls = SiteUrlsStr2Lst((string)row[10], (string)row[3]);
			}
			Guid? guid2 = null;
			string redirectUrl = null;
			if (isSiteRestoreCapable)
			{
				if (!(row[11] is DBNull))
				{
					guid2 = (Guid)row[11];
				}
				if (!(row[12] is DBNull))
				{
					redirectUrl = (string)row[12];
				}
			}
			if (!flag2)
			{
				num++;
			}
			if (MaximumSiteCount <= num || WarningSiteCount <= num)
			{
				flag = true;
				MaximumSiteCount = Math.Max(MaximumSiteCount, num + 1000);
				WarningSiteCount = Math.Max(WarningSiteCount, num + 500);
				if (updateWithoutConcurrencyException)
				{
					UpdateWithoutConcurrencyException();
				}
				else
				{
					Update();
				}
			}
			try
			{
				if (flag2 && ((WebApplication != null) ? (base.ConfigurationDatabase.GetDeletedSite(this, guid, sitemapProviderDb) != null) : (base.ConfigurationDatabase.GetDeletedSite(this, guid, sitemapProviderDb, application) != null)))
				{
					continue;
				}
				if (!SPKillSwitch.IsActivated(new Guid("9209e5d4-9245-47f3-87db-a59c61153410"), "10/30/2017", "Remove site in sitemap before adding for single site restore.") && restoreSiteId != Guid.Empty)
				{
					ULS.SendTraceTag(25260097u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Trying to remove site [{0}] from sitemap.", guid);
					base.ConfigurationDatabase.RemoveSite(guid, base.Id);
				}
				base.ConfigurationDatabase.CreateSite(application, this, text2, guid, siteSubscriptionId, useHostHeaderAsSiteName, flag2, deletionTime, subscriptionName, appSiteDomainId, siteUrls, redirectUrl, resyncMode, sitemapProviderDb, out text);
				if (guid2.HasValue)
				{
					base.ConfigurationDatabase.SetSourceSiteId(guid, guid2.Value, sitemapProviderDb);
				}
				goto IL_05c0;
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS5435.Send(SPResource.GetString(CultureInfo.InvariantCulture, "UnableToRestoreSiteDuringReattach", text2, guid, Name, base.ServiceInstance.NormalizedDataSource, ex.Message));
				if (restoreSiteId != Guid.Empty)
				{
					throw;
				}
				goto IL_05c0;
			}
			IL_05c0:
			num2++;
			if (num2 % num3 == 0 || num2 == list[0].RowCount)
			{
				ULS.SendTraceTag(25264973u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Restoring sitemap from content DB {0}, total sites: {1}, finished sites: {2}, batch size {3}", Name, list[0].RowCount, num2, num3);
			}
		}
		if (flag)
		{
			MaximumSiteCount = maximumSiteCount;
			WarningSiteCount = warningSiteCount;
			if (updateWithoutConcurrencyException)
			{
				UpdateWithoutConcurrencyException();
			}
			else
			{
				Update();
			}
		}
		if (updateSubscriptionSettings)
		{
			UpdateSiteSubscriptionSettings();
		}
	}

	private void UpdateWithoutConcurrencyException()
	{
		try
		{
			Update();
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			ULS.SendTraceTag(21599184u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPUpdatedConcurrencyException happened when trying to Update content database. exception details: {0}", ex.ToString());
		}
	}

	private void UpdateSiteSubscriptionSettings()
	{
		if (SPSiteSubscriptionSettingsManager.Local == null)
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(sqlGetTenantAdminSites);
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				if (guid != Guid.Empty)
				{
					list.Add(guid);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2402134u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error querying content db (id:{0}) to get tenant admin sites. Exception details: {1}", DatabaseId, ex.ToString());
			throw ex;
		}
		foreach (Guid item in list)
		{
			try
			{
				using SPSite sPSite = new SPSite(item);
				SPTenantAdmin.SetTenantAdministrationSiteId(sPSite.SiteSubscription, item);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2402135u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot update the site subscription property 'TenantAdministrationSiteId for tenant admin site (id:{0}), Exception details: {1}.", item, ex2.ToString());
				if (Microsoft.SharePoint.Utilities.SPUtility.FIsFatalException(ex2))
				{
					throw ex2;
				}
			}
		}
	}

	internal static List<SPSiteUrl> SiteUrlsStr2Lst(string siteUrls, string path)
	{
		if (string.IsNullOrWhiteSpace(siteUrls))
		{
			return null;
		}
		List<SPSiteUrl> list = new List<SPSiteUrl>();
		string[] array = siteUrls.Split(';');
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			string[] array2 = text.Split(',');
			if (array2.Length == 4)
			{
				byte zone = byte.Parse(array2[0].Trim());
				string text2 = array2[1].Trim();
				if (!text2.Equals(Uri.UriSchemeHttp) && !text2.Equals(Uri.UriSchemeHttps))
				{
					throw new ArgumentException("Invalid Uri scheme in SiteUrls column");
				}
				string text3 = array2[2].Trim();
				string appSiteDomainId = array2[3].Trim();
				SPSiteUrl sPSiteUrl = new SPSiteUrl();
				sPSiteUrl.Url = new Uri(text2 + Uri.SchemeDelimiter + text3 + '/' + path);
				sPSiteUrl.Zone = SPSiteUrl.GetZoneFromByte(zone);
				sPSiteUrl.AppSiteDomainId = appSiteDomainId;
				list.Add(sPSiteUrl);
			}
		}
		return list;
	}

	internal void CleanupSiteMap()
	{
		CleanupSiteMap(null);
	}

	internal void CleanupSiteMap(SPDatabase sitemapProviderDb)
	{
		if (!m_IsAttachedToFarm)
		{
			throw new NotSupportedException();
		}
		ULS.SendTraceTag(862400873u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting sites from the site maps table that are not in content database {0}.", Name);
		Guid id = WebApplication.Id;
		_ = base.Id;
		SPDatabase sPDatabase = null;
		sPDatabase = ((!(sitemapProviderDb != null)) ? SPWebService.ContentService.InternalSiteMapProviderDatabase : sitemapProviderDb);
		string cmdText = "\r\nSELECT \r\n    SM.Id, SM.Path, SM.DeleteTransactionId\r\nFROM \r\n    dbo.DatabaseRegistration AS DR WITH (FORCESEEK,INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId)\r\nINNER JOIN \r\n    dbo.SiteMap AS SM WITH (FORCESEEK,INDEX=IX_SiteMap_DatabaseId_DeletionTime)\r\nON \r\n    SM.DatabaseId = DR.DatabaseId\r\nWHERE \r\n    DR.DatabaseId=@DatabaseId AND DR.FarmId=@FarmId AND DR.ApplicationId=@ApplicationId\r\nOPTION (FORCE ORDER)\r\n";
		string cmdText2 = "\r\nSELECT \r\n    SiteMap.Id, SiteMap.Path, SiteMap.DeleteTransactionId \r\nFROM \r\n    SiteMap \r\nWHERE \r\n    SiteMap.ApplicationId=@ApplicationId AND SiteMap.DatabaseId=@DatabaseId AND @FarmId=@FarmId\r\n";
		SPSqlRowset sPSqlRowset = null;
		using (SqlCommand sqlCommand = ((sPDatabase is SPSiteMapDatabase) ? new SqlCommand(cmdText) : new SqlCommand(cmdText2)))
		{
			sqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = id;
			sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = SPFarm.Local.Id;
			sqlCommand.CommandType = CommandType.Text;
			sPSqlRowset = sPDatabase.SqlSession.ExecuteReaderWithValues(sqlCommand)[0];
			ULS.SendTraceTag(25264974u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CleanupSiteMap: SiteMap has {0} sites in DB {1}", sPSqlRowset.RowCount, Name);
		}
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		for (int i = 0; i < sPSqlRowset.RowCount; i++)
		{
			object[] row = sPSqlRowset.GetRow(i);
			Guid guid = (Guid)row[0];
			string text = (string)row[1];
			byte[] array = (byte[])row[2];
			long num = 0L;
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				num = (num << 8) | b;
			}
			if (!SiteExists(guid, num != 0))
			{
				ULS.SendTraceTag(862400877u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, SPResource.GetString("SyncDeleteSite", text));
				if (!dictionary.ContainsKey(guid))
				{
					dictionary.Add(guid, text);
				}
			}
		}
		ULS.SendTraceTag(25264975u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "CleanupSiteMap: Removing {0} sites from SiteMap", dictionary.Count);
		foreach (Guid key in dictionary.Keys)
		{
			try
			{
				base.ConfigurationDatabase.RemoveSite(key, base.Id, sitemapProviderDb);
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS8055.Send(SPResource.GetString("UnableToDeleteSiteDuringResync", dictionary[key], key, Name, base.ServiceInstance.NormalizedDataSource, ex.Message));
			}
		}
		ULS.SendTraceTag(25264976u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully delete sites from the site maps table that are not in content database {0}.", Name);
	}

	public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable)
	{
		ForceDeleteSite(siteId, gradualDelete, restorable, updateSiteMap: true, deleteIsForMigration: false);
	}

	public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable, bool updateSiteMap)
	{
		ForceDeleteSite(siteId, gradualDelete, restorable, updateSiteMap, deleteIsForMigration: false);
	}

	public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable, bool updateSiteMap, bool deleteIsForMigration)
	{
		ForceDeleteSite(siteId, gradualDelete, restorable, updateSiteMap, deleteIsForMigration, executeImmediately: false);
	}

	public void ForceDeleteSite(Guid siteId, bool gradualDelete, bool restorable, bool updateSiteMap, bool deleteIsForMigration, bool executeImmediately)
	{
		if (restorable && (!IsSiteRestoreCapable || !gradualDelete))
		{
			throw new NotSupportedException();
		}
		if (executeImmediately && (!gradualDelete || restorable || !SupportsSiteDeleteBatchExtraCols))
		{
			throw new NotSupportedException();
		}
		if (WebApplication != null)
		{
			DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PreSiteDelete(siteId, base.Id, WebApplication.Id, gradualDelete, deleteIsForMigration);
			});
		}
		ULS.SendTraceTag(18643024u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Trying to Deleting of the app site (ID = {0}) without check compliance settings .", siteId.ToString());
		if (gradualDelete)
		{
			Guid? siteId2 = siteId;
			bool? restorable2 = restorable;
			bool? deleteIsForMigration2 = deleteIsForMigration;
			int? dateOffset = null;
			bool? deferSiteDeleteEvent = false;
			SPStoredProceduresContent.tvpArrayOfStrings ExtensionDeleteSprocs;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteSiteAsync(siteId2, restorable2, deleteIsForMigration2, out ExtensionDeleteSprocs, null, dateOffset, deferSiteDeleteEvent);
			if (!SupportsDeferSiteDeleteEvent)
			{
				sPSqlCommand.Parameters.RemoveAt("@DeferSiteDeleteEvent");
			}
			if (!SupportsComplianceTag && sPSqlCommand.Parameters.Contains("@CheckComplianceFlags"))
			{
				sPSqlCommand.Parameters.RemoveAt("@CheckComplianceFlags");
			}
			foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)DatabaseExtensions)
			{
				if (!string.IsNullOrEmpty(item.SiteDeletionStoredProcedureName))
				{
					ExtensionDeleteSprocs.Add(item.SiteDeletionStoredProcedureName);
				}
			}
			sPSqlCommand.CommandTimeout = 0;
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		else
		{
			SPStoredProceduresContent.tvpArrayOfStrings ExtensionDeleteSprocs2;
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_DeleteSite(siteId, 0, deleteIsForMigration, out ExtensionDeleteSprocs2, null);
			if (!SupportsComplianceTag && sPSqlCommand2.Parameters.Contains("@CheckComplianceFlags"))
			{
				sPSqlCommand2.Parameters.RemoveAt("@CheckComplianceFlags");
			}
			foreach (SPContentDatabaseExtension item2 in (IEnumerable<SPContentDatabaseExtension>)DatabaseExtensions)
			{
				if (!string.IsNullOrEmpty(item2.SiteDeletionStoredProcedureName))
				{
					ExtensionDeleteSprocs2.Add(item2.SiteDeletionStoredProcedureName);
				}
			}
			sPSqlCommand2.CommandTimeout = 0;
			base.SqlSession.ExecuteNonQuery(sPSqlCommand2);
		}
		if (IsAttachedToFarm && updateSiteMap)
		{
			if (restorable)
			{
				base.ConfigurationDatabase.RecycleSite(siteId, base.Id);
			}
			else
			{
				base.ConfigurationDatabase.RemoveSite(siteId, base.Id);
			}
		}
		if (executeImmediately)
		{
			ProcessSiteDeleteRequestImmediately(siteId, restorable, deleteIsForMigration);
		}
	}

	private void ProcessSiteDeleteRequestImmediately(Guid siteId, bool restorable, bool deleteIsForMigration)
	{
		if (!SupportsSiteDeleteBatchExtraCols || restorable)
		{
			return;
		}
		long num = -1L;
		Guid subscriptionId = Guid.Empty;
		string strWebsFullUrl = null;
		string strHostHeader = null;
		uint siteFlags = 0u;
		ULS.SendTraceTag(24143383u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ProcessSiteDeleteRequestImmediately processing Database = {0} SiteId = {1} restorable: {2} deleteIsForMigration: {3}.", base.Id.ToString(), siteId.ToString(), restorable, deleteIsForMigration);
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteDeletionRequest(siteId, restorable, deleteIsForMigration))
		{
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				num = sqlDataReader.GetInt64(0);
				if (!sqlDataReader.IsDBNull(1))
				{
					subscriptionId = sqlDataReader.GetGuid(1);
				}
				if (!sqlDataReader.IsDBNull(2))
				{
					strWebsFullUrl = sqlDataReader.GetString(2);
				}
				if (!sqlDataReader.IsDBNull(3))
				{
					strHostHeader = sqlDataReader.GetString(3);
				}
				if (!sqlDataReader.IsDBNull(4))
				{
					siteFlags = (uint)sqlDataReader.GetInt32(4);
				}
			}
		}
		if (num != -1)
		{
			ProcessDeleteSiteAsyncRequest(this, null, num, siteId, subscriptionId, strHostHeader, strWebsFullUrl, siteFlags, deleteIsForMigration, 86400);
		}
		if (!IsSiteScheduledForDeletion(siteId))
		{
			return;
		}
		ULS.SendTraceTag(24412507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ProcessSiteDeleteRequestImmediately failed to completely remove the site from the database. Database = {0} SiteId = {1} restorable: {2} deleteIsForMigration: {3}.", base.Id.ToString(), siteId.ToString(), restorable, deleteIsForMigration);
		throw new SPException(SPResource.GetString("ErrorSiteStillInDeletionQueue"), -2130575128);
	}

	internal void ForceGradualDeleteAllSitesExcept(Guid[] siteIds, int daysToRetain = 0)
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		int siteDeletionDateOffset = GetSiteDeletionDateOffset(daysToRetain);
		SPStoredProceduresContent.tvpArrayOfGuids SiteIds;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteAllSitesBut(out SiteIds, siteDeletionDateOffset);
		foreach (Guid guidValue in siteIds)
		{
			SiteIds.Add(guidValue);
		}
		bool bindRequestGuid = base.SqlSession.BindRequestGuid;
		try
		{
			if (!Supports_proc_DeleteAllSitesButV2)
			{
				base.SqlSession.BindRequestGuid = false;
			}
			if (!Supports_proc_DeleteAllSitesButV3)
			{
				sPSqlCommand.Parameters.RemoveAt("@DateOffset");
			}
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		finally
		{
			base.SqlSession.BindRequestGuid = bindRequestGuid;
		}
	}

	public void ForceGradualDeleteSites(Guid[] siteIds)
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPStoredProceduresContent.tvpArrayOfGuids SiteIds;
		SPStoredProceduresContent.tvpArrayOfStrings ExtensionDeleteSprocs;
		if (Supports_proc_GradualDeleteSites)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GradualDeleteSites(out SiteIds, out ExtensionDeleteSprocs, null))
			{
				foreach (Guid guidValue in siteIds)
				{
					SiteIds.Add(guidValue);
				}
				base.SqlSession.ExecuteNonQuery(sPSqlCommand);
				return;
			}
		}
		using SPSqlCommand sPSqlCommand2 = new SPSqlCommand();
		sPSqlCommand2.SetQuery("\r\n            DECLARE Delete_Sites_Cursor CURSOR LOCAL FAST_FORWARD READ_ONLY FOR\r\n            SELECT\r\n                GuidValue\r\n            FROM\r\n                @SiteIds\r\n            DECLARE @siteId UNIQUEIDENTIFIER\r\n            OPEN Delete_Sites_Cursor\r\n            FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId;\r\n            WHILE @@FETCH_STATUS = 0\r\n            BEGIN\r\n                EXEC proc_DeleteSiteAsync @siteId, 0, 1\r\n                FETCH NEXT FROM Delete_Sites_Cursor INTO @siteId\r\n            END\r\n            CLOSE Delete_Sites_Cursor\r\n            DEALLOCATE Delete_Sites_Cursor");
		SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids = new SPStoredProceduresContent.tvpArrayOfGuids(sPSqlCommand2, "@SiteIds");
		foreach (Guid guidValue2 in siteIds)
		{
			tvpArrayOfGuids.Add(guidValue2);
		}
		base.SqlSession.ExecuteNonQuery(sPSqlCommand2);
	}

	public void ForceGradualDeleteSites(Guid[] siteIds, int daysToRetain)
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (Supports_proc_DelayedSiteDeletion)
		{
			int siteDeletionDateOffset = GetSiteDeletionDateOffset(daysToRetain);
			SPStoredProceduresContent.tvpArrayOfGuids SiteIds;
			SPStoredProceduresContent.tvpArrayOfStrings ExtensionDeleteSprocs;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GradualDeleteSites(out SiteIds, out ExtensionDeleteSprocs, siteDeletionDateOffset);
			foreach (Guid guidValue in siteIds)
			{
				SiteIds.Add(guidValue);
			}
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
			return;
		}
		ForceGradualDeleteSites(siteIds);
	}

	private int GetSiteDeletionDateOffset(int daysToRetain)
	{
		int num = WebApplication.RecycleBinRetentionPeriod - daysToRetain;
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	internal bool SiteExists(Guid id, bool? bDeleted)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SiteCollectionExists(id, bDeleted);
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		int returnValue = sPSqlCommand.ReturnValue;
		if (returnValue == 1)
		{
			return true;
		}
		return false;
	}

	internal static bool ProcessDeleteSiteAsyncRequest(SPContentDatabase db, SPJobState js, long deletionId, Guid siteId, Guid subscriptionId, string strHostHeader, string strWebsFullUrl, uint siteFlags, bool deleteIsForMigration, int secDeleteSiteCoreAsyncTimeOut)
	{
		int num = 0;
		bool flag = false;
		while (!ShouldStop(js) && !flag)
		{
			num++;
			flag = CallAsyncDeleteSiteSproc(db, siteId, deletionId, deleteIsForMigration, secDeleteSiteCoreAsyncTimeOut);
		}
		if (num > 240)
		{
			ULS.SendTraceTag(24143384u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 240 batches.", siteId.ToString());
		}
		else if (num > 120)
		{
			ULS.SendTraceTag(24143385u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 120 batches.", siteId.ToString());
		}
		else if (num > 60)
		{
			ULS.SendTraceTag(24143386u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 60 batches.", siteId.ToString());
		}
		else if (num > 30)
		{
			ULS.SendTraceTag(24143387u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 30 batches.", siteId.ToString());
		}
		else if (num > 1)
		{
			ULS.SendTraceTag(24143388u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required more than 1 batch.", siteId.ToString());
		}
		ULS.SendTraceTag(24143389u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteSite processing SiteId = {0} required {1} batch(es).", siteId.ToString(), num.ToString(CultureInfo.InvariantCulture));
		if (ShouldStop(js))
		{
			if (!flag)
			{
				ULS.SendTraceTag(24143391u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Should stop set on SiteId = {0}. Delete Not Finished. Exit now.", siteId.ToString());
				return true;
			}
			ULS.SendTraceTag(24143390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Should stop set on SiteId = {0}. Delete Finished.", siteId.ToString());
		}
		SPApp.SuperuserUninstallEntireSite(siteId, db.SqlSession, db.Id);
		if (ShouldStop(js))
		{
			return true;
		}
		return false;
	}

	private static bool ShouldStop(SPJobState js)
	{
		return js?.ShouldStop ?? false;
	}

	private static bool CallAsyncDeleteSiteSproc(SPContentDatabase db, Guid siteId, long deletionId, bool deleteIsForMigration, int secDeleteSiteCoreAsyncTimeOut)
	{
		ULS.SendTraceTag(24143395u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Currently deleting the site (ID = {0}) that was scheduled for deletion.", siteId.ToString());
		if (db.WebApplication != null)
		{
			db.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PreSiteDelete(siteId, db.Id, db.WebApplication.Id, gradualDelete: true, deleteIsForMigration);
			});
		}
		SPStoredProceduresContent.tvpArrayOfStrings ExtensionDeleteSprocs;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteSiteCoreAsync(siteId, deletionId, out ExtensionDeleteSprocs, secDeleteSiteCoreAsyncTimeOut))
		{
			SqlParameterCollection parameters = sPSqlCommand.Parameters;
			foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)db.DatabaseExtensions)
			{
				if (!string.IsNullOrEmpty(item.SiteDeletionStoredProcedureName))
				{
					ExtensionDeleteSprocs.Add(item.SiteDeletionStoredProcedureName);
				}
			}
			if (!db.SupportsDeleteSiteCoreAsyncTimeout && parameters.Contains("@TimeoutSeconds"))
			{
				parameters.RemoveAt("@TimeoutSeconds");
			}
			bool bindRequestGuid = db.SqlSession.BindRequestGuid;
			try
			{
				db.SqlSession.BindRequestGuid = db.SupportsDeferSiteDeleteEvent;
				db.SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			finally
			{
				db.SqlSession.BindRequestGuid = bindRequestGuid;
			}
			switch (sPSqlCommand.ReturnValue)
			{
			case 2:
				return true;
			case 212:
				return true;
			case 1237:
				return false;
			}
		}
		db.ConfigurationDatabase.RemoveSite(siteId, db.Id);
		return true;
	}

	internal void LogChange(Guid siteId, SPChangeCollection.SPChangeTypeSQL type, SPChangeCollection.SPChangeObjectType o, int? Int0 = null)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_LogChange(siteId, null, null, null, null, null, Int0, null, (int)type, (int)o, null, null, null, null, null, SPSecurity.GetCurrentThreadUserLoginFallbackToEnvironment(), false);
		if (!SupportsActivities && sPSqlCommand.Parameters.Contains("@bLogActivity"))
		{
			sPSqlCommand.Parameters.RemoveAt("@bLogActivity");
		}
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal void LogRestoreEvent()
	{
		if (!m_IsAttachedToFarm)
		{
			throw new NotSupportedException();
		}
		try
		{
			LogChange(Guid.Empty, SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.Site);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(3543266u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fail to log a restore event in database {0} with error {1}", this, ex.Number);
			if (ex != null && (ex.Number == 3906 || ex.Number == 40682))
			{
				ULS.SendTraceTag(1667445862u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fail to log a restore event in a read-only database {0}", this);
				return;
			}
			throw;
		}
	}

	internal void FlushChangeLog()
	{
		if (!base.Exists)
		{
			return;
		}
		string cmdText = null;
		Version version = new Version(15, 0, 55, 0);
		if (SchemaVersion < version)
		{
			cmdText = "\r\n                        DECLARE @ChangesDeleted int\r\n                        SET @ChangesDeleted = -1\r\n\r\n                        WHILE (@ChangesDeleted <> 0)\r\n                        BEGIN\r\n                            EXEC dbo.proc_DeleteChanges -1, NULL, @ChangesDeleted OUTPUT\r\n                        END\r\n                    \r\n                        DELETE FROM [TimerLock]";
		}
		using SqlCommand command = ((SchemaVersion < version) ? new SqlCommand(cmdText) : ((SqlCommand)SPStoredProceduresContent.proc_FlushChangeLog()));
		try
		{
			base.SqlSession.ExecuteNonQuery(command);
		}
		catch (SqlException ex)
		{
			if (ex != null && ex.Number == 3906)
			{
				ULS.SendTraceTag(1667445863u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Fail to flush change logs in a read-only database {0} on {1}", Name, Server);
				return;
			}
			throw;
		}
	}

	internal void DemoteProperties()
	{
		XmlDocument stateXml = GetStateXml(isDemote: true);
		if (stateXml.DocumentElement.ChildNodes.Count > 0)
		{
			SetDatabaseInformation("SPObject", stateXml.DocumentElement.OuterXml);
		}
	}

	internal bool PromoteProperties()
	{
		string databaseInformation = GetDatabaseInformation("SPObject");
		if (!string.IsNullOrEmpty(databaseInformation))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(databaseInformation)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			SetStateXml(xmlDocument);
			return true;
		}
		return false;
	}

	internal void SetDatabaseInformation(string name, string value)
	{
		EnsureAttachedToFarm();
		try
		{
			_ = base.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetDatabaseInformation(name, value);
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(22582405u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to set database information {0} for database {1}. Exception : {2}", name, base.Id, ex.ToString());
		}
	}

	internal string GetDatabaseInformation(string name)
	{
		string text = null;
		int num = 6;
		do
		{
			try
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDatabaseInformation(name);
				using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
				if (sqlDataReader.Read())
				{
					if (sqlDataReader.FieldCount == 1 && !sqlDataReader.IsDBNull(0))
					{
						text = sqlDataReader.GetString(0);
					}
					else if (sqlDataReader.FieldCount == 2 && !sqlDataReader.IsDBNull(0))
					{
						string strB = sqlDataReader.GetString(0);
						text = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
						if (string.Compare(name, strB, StringComparison.OrdinalIgnoreCase) != 0)
						{
							while (sqlDataReader.Read())
							{
								string text2 = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
								text = ((text == null) ? text2 : (text + text2));
							}
						}
					}
				}
				num = 0;
			}
			catch (SqlException ex)
			{
				if (num == 0)
				{
					ULS.SendTraceTag(4302977u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to retrieve the database information {0} for database {1} after retries.  The last exception is: {2}", name, base.Id, ex.ToString());
				}
				else
				{
					Thread.Sleep(10000);
				}
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(6959305u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to retrieve the database information {0} for database {1}. Exception is: {2}", name, base.Id, ex2.ToString());
				break;
			}
		}
		while (num-- > 0);
		return text;
	}

	internal void UpdateSiteCount(int newValue)
	{
		m_nCurrentSiteCount = newValue;
	}

	internal void RegisterDatabaseToSiteMapDatabase(Guid farmId, Guid applicationId)
	{
		RegisterDatabaseToSiteMapDatabase(farmId, applicationId, null);
	}

	internal void RegisterDatabaseToSiteMapDatabase(Guid farmId, Guid applicationId, SPDatabase sitemapProviderDb)
	{
		SPSiteLookupProvider sPSiteLookupProvider = base.ConfigurationDatabase.SiteLookupProvider;
		if (sitemapProviderDb != null)
		{
			if (sitemapProviderDb is SPSiteMapDatabase)
			{
				sPSiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapProviderDb as SPSiteMapDatabase);
			}
			else if (sitemapProviderDb is SPConfigurationDatabase)
			{
				sPSiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(sitemapProviderDb as SPConfigurationDatabase);
			}
		}
		if (sPSiteLookupProvider is ISPSiteLookupProviderSiteMapDatabase iSPSiteLookupProviderSiteMapDatabase)
		{
			ULS.SendTraceTag(4071621u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Registering database {0} of web apllication {1} in farm {2} to sitemap db", base.Id, applicationId, farmId);
			iSPSiteLookupProviderSiteMapDatabase.RegisterContentDatabase(base.Id, farmId, applicationId);
			ULS.SendTraceTag(4071622u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Registered database {0} successfully", base.Id);
		}
	}

	internal void UnregisterDatabaseFromSiteMapDatabase(Guid farmId, Guid applicationId)
	{
		UnregisterDatabaseFromSiteMapDatabase(farmId, applicationId, null);
	}

	internal void UnregisterDatabaseFromSiteMapDatabase(Guid farmId, Guid applicationId, SPDatabase sitemapProviderDb)
	{
		SPSiteLookupProvider sPSiteLookupProvider = base.ConfigurationDatabase.SiteLookupProvider;
		if (sitemapProviderDb != null)
		{
			if (sitemapProviderDb is SPSiteMapDatabase)
			{
				sPSiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapProviderDb as SPSiteMapDatabase);
			}
			else if (sitemapProviderDb is SPConfigurationDatabase)
			{
				sPSiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(sitemapProviderDb as SPConfigurationDatabase);
			}
		}
		if (sPSiteLookupProvider is ISPSiteLookupProviderSiteMapDatabase iSPSiteLookupProviderSiteMapDatabase)
		{
			ULS.SendTraceTag(4071623u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Unregistering database {0} of web apllication {1} in farm {2} from sitemap db", base.Id, applicationId, farmId);
			iSPSiteLookupProviderSiteMapDatabase.UnregisterContentDatabase(base.Id, farmId, applicationId);
			ULS.SendTraceTag(4071624u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Unregistering database {0} successfully", base.Id);
		}
	}

	internal bool NeedsRefreshSiteMapOnAttach(Guid farmId, Guid applicationId)
	{
		bool result = true;
		if (base.Farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteMapDatabase iSPSiteLookupProviderSiteMapDatabase)
		{
			Guid foreignFarmId = Guid.Empty;
			Guid foreignApplicationId = Guid.Empty;
			if (!iSPSiteLookupProviderSiteMapDatabase.IsContentDatabaseRegistered(base.Id, farmId, applicationId, out foreignFarmId, out foreignApplicationId))
			{
				ULS.SendTraceTag(4301144u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database {0} is not registered to SiteMap database during mount.  Register it first ...", base.Id);
				RegisterDatabaseToSiteMapDatabase(farmId, applicationId);
			}
			if (foreignFarmId != Guid.Empty)
			{
				ULS.SendTraceTag(4301145u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is registered to the local farm and also another farm {1} and web application {2}", base.Id, foreignFarmId, foreignApplicationId);
				result = false;
			}
		}
		return result;
	}

	private bool NeedsCleanupSiteMapOnDelete(Guid farmId, Guid applicationId)
	{
		bool result = false;
		if (SPConfigurationDatabase.Local.SiteLookupProvider is ISPSiteLookupProviderSiteMapDatabase iSPSiteLookupProviderSiteMapDatabase)
		{
			Guid foreignFarmId = Guid.Empty;
			Guid foreignApplicationId = Guid.Empty;
			if (!iSPSiteLookupProviderSiteMapDatabase.IsContentDatabaseRegistered(base.Id, farmId, applicationId, out foreignFarmId, out foreignApplicationId))
			{
				ULS.SendTraceTag(4301146u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database {0} is not registered to SiteMap database.  No need to clean up site map data", base.Id);
				result = false;
			}
			else if (foreignFarmId != Guid.Empty)
			{
				ULS.SendTraceTag(4301147u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is registered to the local farm and also another farm {1} and web application {2}.  No need to clean up site map data", base.Id, foreignFarmId, foreignApplicationId);
				result = false;
			}
			else
			{
				ULS.SendTraceTag(4301148u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is only registered to the local farm.  Need to clean up site map data on DB delete", base.Id);
				result = true;
			}
		}
		return result;
	}

	private void CleanupExtensionMapOnDelete(SPDatabase sitemapProviderDatabase)
	{
		ULS.SendTraceTag(6571349u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "CleanupExtensionMapOnDelete called on database [{0}]", ToString());
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "proc_DeleteExtensionMap";
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
		sitemapProviderDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal virtual void RestoreExtensionMap()
	{
		ULS.SendTraceTag(6571350u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "RestoreExtensionMap called on database [{0}]", ToString());
		ISPSiteLookupProviderExtensionMap iSPSiteLookupProviderExtensionMap = base.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		List<Guid> list = new List<Guid>();
		int countRootSiteCollection = 0;
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		int extensionMapFromGlobalSchema = SPServiceDataMap.GetExtensionMapFromGlobalSchema(base.SqlSession, dictionary);
		if (dictionary.Count <= 0)
		{
			return;
		}
		using (SqlCommand sqlCommand = new SqlCommand(SPServiceDsnSqlstr.QuerySites))
		{
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
			sqlDataReader.NextResult();
			if (sqlDataReader.Read())
			{
				countRootSiteCollection = sqlDataReader.GetInt32(0);
			}
		}
		iSPSiteLookupProviderExtensionMap.RestoreExtensionMap(dictionary, base.Id, extensionMapFromGlobalSchema, countRootSiteCollection);
	}

	private void CleanupSiteMapDataOnDelete(SPDatabase sitemapProviderDatabase)
	{
		if (sitemapProviderDatabase is SPSiteMapDatabase)
		{
			using (SqlCommand sqlCommand = new SqlCommand("\r\n                    BEGIN TRANSACTION\r\n                    DELETE FROM dbo.SiteMap WHERE DatabaseId=@DatabaseId\r\n                    DELETE FROM dbo.SiteCounts WHERE DatabaseId=@DatabaseId\r\n                    COMMIT TRANSACTION"))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
				sitemapProviderDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				return;
			}
		}
		using SqlCommand sqlCommand2 = new SqlCommand("DELETE FROM dbo.SiteCounts WHERE DatabaseId=@DatabaseId");
		sqlCommand2.CommandType = CommandType.Text;
		sqlCommand2.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = base.Id;
		sitemapProviderDatabase.SqlSession.ExecuteNonQuery(sqlCommand2);
	}

	internal bool ContainsSite(Guid siteId)
	{
		string text = "IF EXISTS(SELECT * FROM AllSites WHERE Id = @SiteId) BEGIN SET @ReturnValue = 1; RETURN; END;";
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = text + "SET @ReturnValue = 0;";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
		base.SqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlParameter.Value switch
		{
			0 => false, 
			1 => true, 
			_ => false, 
		};
	}

	internal bool ContainsSiteOrWeb(Guid siteId, Guid webId)
	{
		string text;
		string text2;
		if (IsSiteRestoreCapable)
		{
			text = "IF EXISTS(SELECT * FROM AllSites WHERE Id = @SiteId) BEGIN SET @ReturnValue = 1; RETURN; END;";
			text2 = "IF EXISTS(SELECT * FROM AllWebs WHERE Id = @WebId) BEGIN SET @ReturnValue = 2; RETURN; END;";
		}
		else
		{
			text = "IF EXISTS(SELECT * FROM Sites WHERE Id = @SiteId) BEGIN SET @ReturnValue = 1; RETURN; END;";
			text2 = "IF EXISTS(SELECT * FROM Webs WHERE Id = @WebId) BEGIN SET @ReturnValue = 2; RETURN; END;";
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = text + text2 + "SET @ReturnValue = 0;";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
		sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = webId;
		base.SqlSession.ExecuteNonQuery(sqlCommand);
		return (int)sqlParameter.Value switch
		{
			0 => false, 
			1 => true, 
			2 => true, 
			_ => false, 
		};
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("ContentDatabaseDescription"));
		sPBackupRestoreObject.AddSPPersistedChildren();
	}

	public override bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		bool result = base.OnPrepareBackup(sender, info);
		SPWebApplication sPWebApplication = null;
		if (info.Parent != null)
		{
			sPWebApplication = info.Parent.IBackupRestore as SPWebApplication;
		}
		if (sPWebApplication != null)
		{
			info.SetParameter("Url", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
		}
		if (sPWebApplication != null && sPWebApplication is SPAdministrationWebApplication)
		{
			info.SetParameter("IsAdministrationContentDatabase", "true");
			CanSelectForRestore = false;
		}
		return result;
	}

	private bool RestoreConfigDbOnly(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		bool flag = true;
		SPRestore sPRestore = (SPRestore)info.BackupRestore;
		SPRestoreSettings restoreSettings = sPRestore.RestoreSettings;
		string parameter = info.GetParameter("ServerId");
		string parameter2 = info.GetParameter("InstanceId");
		if (!restoreSettings.RestoreConfigurationDatabaseOnly || string.IsNullOrEmpty(parameter) || string.IsNullOrEmpty(parameter2))
		{
			throw new SPException(SPResource.GetString("RestoreConfigurationDatabaseValidationFailed"));
		}
		string name = Name;
		SPSqlConnectionString.SplitServerAndInstance(base.SqlBackupRestoreHelper.Server, out var _, out var _);
		SqlConnection.ClearAllPools();
		flag = base.SqlBackupRestoreHelper.Run(info);
		if (!VerifyRestoreStatus(info))
		{
			SPSqlRestoreHelper sPSqlRestoreHelper = base.SqlBackupRestoreHelper as SPSqlRestoreHelper;
			sPSqlRestoreHelper.RemoveSingleUserMode();
		}
		VerifyRestoreStatus(info);
		string serverAndInstance = base.SqlBackupRestoreHelper.Server;
		if (base.SqlBackupRestoreHelper.HasNewServer)
		{
			serverAndInstance = base.SqlBackupRestoreHelper.NewServer;
		}
		if (info.RestoreMethod == SPRestoreMethodType.New)
		{
			info.Rename();
		}
		SPSqlConnectionString.SplitServerAndInstance(serverAndInstance, out var server2, out var instance2);
		SPBackupRestoreObject sPBackupRestoreObject = null;
		foreach (SPBackupRestoreObject child in info.BackupRestoreRoot.Children)
		{
			if (child.IBackupRestore is SPConfigurationDatabase)
			{
				sPBackupRestoreObject = child;
				break;
			}
		}
		if (sPBackupRestoreObject == null)
		{
			throw new SPException("Cannot find ConfigDb");
		}
		SPRestore sPRestore2 = info.BackupRestore as SPRestore;
		string normalizedDataSource = SPSqlConnectionString.GetNormalizedDataSource(sPRestore2.ConnectionConfigDatabase.Server, sPRestore2.ConnectionConfigDatabase.Instance);
		sPRestore2.ConnectionAdminDatabase = new SPSqlConnectionString(server2, instance2, Name, base.Username, base.Password);
		SPConfigurationDatabase sPConfigurationDatabase = (SPConfigurationDatabase)sPBackupRestoreObject.IBackupRestore;
		SPSqlBackupRestoreConnection sPSqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(normalizedDataSource, sPConfigurationDatabase.Name, sPConfigurationDatabase.Username, sPConfigurationDatabase.Password);
		sPSqlBackupRestoreConnection.ConnectDatabase();
		using SqlCommand sqlCommand = SPSqlHelper.RenameAdminDatabase(name, Name);
		info.Log(sqlCommand);
		sqlCommand.Connection = sPSqlBackupRestoreConnection.Connection;
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
			if (!sqlDataReader.HasRows || !sqlDataReader.Read())
			{
				throw new SPException("Read failed");
			}
			int @int = sqlDataReader.GetInt32(0);
			if (@int != 1)
			{
				throw new SPException("Rename failed");
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		return flag;
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (info.BackupRestore == null)
		{
			throw new ArgumentNullException("info.BackupRestore");
		}
		SPPersistedObject sPPersistedObject = SPFarm.Local.GetObject(base.Id);
		if ((sPPersistedObject != null && info.RestoreMethod != SPRestoreMethodType.Overwrite) || (sPPersistedObject == null && info.RestoreMethod == SPRestoreMethodType.Overwrite))
		{
			if (sPPersistedObject != null)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreContentDatabaseIdExist"));
			}
			info.SetParameter("ChangeDatabaseInformation", "true");
		}
		else
		{
			info.ChangeIdOnRename = false;
		}
		SPRestoreSettings sPRestoreSettings = (SPRestoreSettings)info.BackupRestore.Settings;
		string parameter = info.GetParameter("IsAdministrationContentDatabase");
		if (!string.IsNullOrEmpty(parameter) && parameter == "true")
		{
			SqlConnection.ClearAllPools();
			if (sPRestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				return RestoreConfigDbOnly(sender, info);
			}
			return base.OnRestore(sender, info);
		}
		return base.OnRestore(sender, info);
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.BackupRestore == null)
		{
			throw new ArgumentNullException("args.BackupRestore");
		}
		bool result = base.OnPostRestore(sender, args);
		SPWebApplication sPWebApplication = m_WebApplication;
		if (!VerifyRestoreStatus(args))
		{
			args.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreCannotAttachDatabase"));
			SPSqlRestoreHelper sPSqlRestoreHelper = base.SqlBackupRestoreHelper as SPSqlRestoreHelper;
			sPSqlRestoreHelper.RemoveSingleUserMode();
		}
		if (args.GetParameterAsBool("ChangeDatabaseInformation", defaultValue: false))
		{
			try
			{
				DatabaseId = base.Id;
			}
			catch
			{
			}
		}
		SPRestoreSettings sPRestoreSettings = (SPRestoreSettings)args.BackupRestore.Settings;
		string parameter = args.GetParameter("IsAdministrationContentDatabase");
		bool flag = !string.IsNullOrEmpty(parameter) && parameter == "true";
		if (flag && sPRestoreSettings.RestoreConfigurationDatabaseOnly)
		{
			return true;
		}
		if (args.Parent != null && !args.Parent.CanRestore && args.RestoreMethod == SPRestoreMethodType.New)
		{
			try
			{
				Delete();
			}
			catch
			{
			}
			throw new SPException(SPResource.GetString("RestoreCannotAttachDatabase"));
		}
		if (sPWebApplication == null)
		{
			SPDependantWebApplications sPDependantWebApplications = new SPDependantWebApplications(this);
			using IEnumerator<SPWebApplication> enumerator = sPDependantWebApplications.GetEnumerator();
			if (enumerator.MoveNext())
			{
				SPWebApplication current = enumerator.Current;
				sPWebApplication = current;
			}
		}
		if (sPWebApplication == null)
		{
			string parameter2 = args.GetParameter("Url");
			Uri requestUri = new Uri(parameter2);
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFindingWebApplication", parameter2));
			SPWebApplication sPWebApplication2 = SPWebApplication.Lookup(requestUri);
			sPWebApplication = sPWebApplication2;
		}
		if (sPWebApplication != null)
		{
			args.SetParameter("Url", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString());
			if (sPWebApplication.ContentDatabases[base.Id] != null)
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DeletingContentDatabase"));
				sPWebApplication.ContentDatabases.Delete(base.Id);
				InvalidateRowVersion();
				Update(ensure: true);
			}
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("AttachContentDatabase"));
			if (flag && !(sPWebApplication is SPAdministrationWebApplication))
			{
				throw new SPException(SPResource.GetString("RestoreCentralAdminMisMatch"));
			}
			try
			{
				int addFlags = 2;
				sPWebApplication.ContentDatabases.Add(this, provision: true, Guid.Empty, addFlags);
				return result;
			}
			catch
			{
				args.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("ContentDatabaseAttachFailed"));
				throw;
			}
		}
		throw new SPException(SPResource.GetString("RestoreCannotAttachDatabase"));
	}

	public void OnPreRestore(SPDatabaseSnapshotRestoreEvent args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		try
		{
			Status = SPObjectStatus.Offline;
			Update();
		}
		catch
		{
			Status = SPObjectStatus.Offline;
			Update();
		}
		Thread.Sleep(g_WaitOfflineStatus);
	}

	public void OnPostRestore(SPDatabaseSnapshotRestoreEvent args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPWebApplication sPWebApplication = WebApplication;
		if (sPWebApplication == null)
		{
			SPDependantWebApplications sPDependantWebApplications = new SPDependantWebApplications(this);
			using IEnumerator<SPWebApplication> enumerator = sPDependantWebApplications.GetEnumerator();
			if (enumerator.MoveNext())
			{
				SPWebApplication current = enumerator.Current;
				sPWebApplication = current;
			}
		}
		if (sPWebApplication == null)
		{
			throw new SPException(SPResource.GetString("RestoreCannotAttachDatabase"));
		}
		RefreshSitesInConfigurationDatabase();
		Status = SPObjectStatus.Online;
		LastModifiedTimeForSync = DateTime.Now;
		RestoredTime = DateTime.UtcNow;
		Update(ensure: true);
	}

	public override void Update()
	{
		if (Status == SPObjectStatus.Online)
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
			ULS.SendTraceTag(6348992u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPContentDatabase object will cause brief perf degradation. Callstack: {0}", text);
			ULSEvent.eventSPContentDatabaseUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
		}
		EnsureAttachedToFarm();
		_ = m_SkipObjectCallbackCheck;
		base.Update();
		if (!m_SkipObjectCallbackCheck)
		{
			DemoteProperties();
		}
		if (m_IsUpdate)
		{
			if (Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.Set", DisplayName, Details);
			}
		}
		else
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.New", DisplayName, Details);
			m_IsUpdate = true;
		}
	}

	public override void Delete()
	{
		try
		{
			DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PreDatabaseDelete(this);
			}, noThrow: true);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(4584034u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed to execute PreDatabaseDelete on database extensions with exception: {1}", ex.ToString());
		}
		Details.Clear();
		if (WebApplication != null)
		{
			Details["WebApplication"] = WebApplication.DisplayName;
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.Remove", DisplayName, Details);
		if (base.ConfigurationDatabase.SiteLookupProvider is SPSiteMapDatabaseSiteLookupProvider)
		{
			try
			{
				if (NeedsCleanupSiteMapOnDelete(SPFarm.Local.Id, (WebApplication == null) ? Guid.Empty : WebApplication.Id))
				{
					CleanupSiteMapDataOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
					CleanupExtensionMapOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
				}
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(4301149u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to clean up sitemap data for Database {0} with exception: {1}", base.Id, ex2.ToString());
			}
		}
		else
		{
			CleanupSiteMapDataOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
			CleanupExtensionMapOnDelete(SPWebService.ContentService.InternalSiteMapProviderDatabase);
		}
		UnregisterDatabaseFromSiteMapDatabase(SPFarm.Local.Id, (WebApplication == null) ? Guid.Empty : WebApplication.Id);
		base.Delete();
		SPSiteCache.ClearAllLookupCaches();
		SPTimerStore.DeleteTargetInstance(base.Id);
	}

	private SPFeatureScope GetFeatureScope(Guid featureId)
	{
		SPFeatureDefinition sPFeatureDefinition = WebApplication.Farm.FeatureDefinitions[featureId];
		if (null == sPFeatureDefinition)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("FeatureNotFound", featureId.ToString()));
		}
		SPFeatureScope scope = sPFeatureDefinition.Scope;
		if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
		{
			throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported"));
		}
		return scope;
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId)
	{
		return QueryFeatures(featureId, -1L);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, Version featureVersion)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, featureVersion);
		IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(state, this, -1L);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, bool needsUpgrade)
	{
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(state, this, -1L);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(SPFeatureScope scope, bool needsUpgrade)
	{
		if (SPFeatureScope.Web != scope && SPFeatureScope.Site != scope)
		{
			throw new SPException(SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported"));
		}
		GetFeaturesState state = new GetFeaturesState(scope, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(state, this, -1L);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	public SPFeatureQueryResultCollection QueryFeatures(Guid featureId, long pageNumber)
	{
		if (pageNumber != -1)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.QueryFeaturesPagingSupport))
			{
				ULS.SendTraceTag(7455169u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "QueryFeatures Paging Support is not flighted. PageNumber {0} -> {1}.", pageNumber, -1);
				pageNumber = -1L;
			}
			else
			{
				ULS.SendTraceTag(7455170u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "QueryFeatures Paging Support active with PageNumber {0}", pageNumber);
			}
		}
		SPFeatureScope featureScope = GetFeatureScope(featureId);
		GetFeaturesState state = new GetFeaturesState(featureScope, featureId, SPSolutionLevel.Active);
		IEnumerator<SPFeature> enumerator = new SPContentDatabaseFeatureEnumerator(state, this, pageNumber);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	private void FixPreconfiguredDatabasePermissions()
	{
		string initialCatalog = base.ConnectionString.InitialCatalog;
		StringBuilder stringBuilder = new StringBuilder();
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		string name = current.Name;
		ULS.SendTraceTag(3518557u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Changing dbo of {0} to {1}", initialCatalog, name);
		stringBuilder.AppendFormat("\nALTER AUTHORIZATION ON DATABASE::{0} TO {1}\n", SqlSession.QuoteIdentifier(initialCatalog), SqlSession.QuoteIdentifier(name));
		ULS.SendTraceTag(3437336u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Locking down access to database {0}", initialCatalog);
		stringBuilder.Append("\nEXEC sp_droprolemember N'db_owner', N'guest'\n");
		using (SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString()))
		{
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.Text;
			base.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(3224840u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Giving database {0} to the farm account", initialCatalog);
		SPDatabase.FarmAccountTakeOwnership(this);
		ValidateLockedDownPreconfiguredDatabase();
		ValidateRoleMemberships();
	}

	private void ValidateLockedDownPreconfiguredDatabase()
	{
		ULS.SendTraceTag(3437337u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Look up list of DB owners");
		string cmdText = "SELECT m.name FROM sys.database_role_members AS i \r\nJOIN sys.database_principals AS n ON i.role_principal_id = n.principal_id\r\nJOIN sys.database_principals AS m ON i.member_principal_id = m.principal_id\r\nWHERE n.name = 'db_owner'";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(0);
			ULS.SendTraceTag(3437338u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found owner {0}", text);
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "guest"))
			{
				ULS.SendTraceTag(3437339u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0} is not a valid owner", text);
				throw new InvalidOperationException(SPResource.GetString("AccessDenied"));
			}
		}
	}

	private void ValidateRoleMemberships()
	{
		SecurityIdentifier adminAppPoolSID = SPDatabase.GetAdminAppPoolSID(this);
		string text = adminAppPoolSID.ToString();
		ULS.SendTraceTag(3518558u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found admin SID {0}", text);
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		string text2 = current.User.ToString();
		ULS.SendTraceTag(3518559u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Current user SID {0}", text2);
		ULS.SendTraceTag(3518560u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Look up role memberships");
		string cmdText = "SELECT n.name, m.sid FROM sys.database_role_members AS i \r\nJOIN sys.database_principals AS n ON i.role_principal_id = n.principal_id\r\nJOIN sys.database_principals AS m ON i.member_principal_id = m.principal_id";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			string text3 = sqlDataReader.GetString(0);
			SqlBinary sqlBinary = sqlDataReader.GetSqlBinary(1);
			string text4 = SqlBinaryToSidString(sqlBinary);
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings("1", text4))
			{
				ULS.SendTraceTag(3518561u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "sa {0} allowed in role {1}", text4, text3);
			}
			else if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, text4))
			{
				ULS.SendTraceTag(3518562u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Admin {0} allowed in role {1}", text4, text3);
			}
			else if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text2, text4))
			{
				ULS.SendTraceTag(3518563u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Current user {0} allowed in role {1}", text4, text3);
			}
			else
			{
				ULS.SendTraceTag(3518592u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Unexpected member {0} found in role {1}. Review this with your SQL and Group Policy admins.", text4, text3);
			}
		}
	}

	private string SqlBinaryToSidString(SqlBinary sqlBin)
	{
		byte[] value = sqlBin.Value;
		string text = "";
		try
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(value, 0);
			text = securityIdentifier.ToString();
		}
		catch (ArgumentOutOfRangeException)
		{
			for (int i = 0; i < sqlBin.Length; i++)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += " ";
				}
				text += sqlBin[i];
			}
			ULS.SendTraceTag(3518593u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found non-standard SQL SID. Translated to raw data {0}", text);
		}
		return text;
	}

	public static void CreateFromPreconfiguredDatabase(SqlConnectionStringBuilder connBuilder, string strDatabaseName)
	{
		string strPrebakedPath = Microsoft.SharePoint.Utilities.SPUtility.GetTemplatesSetupPath() + "\\SQL\\EmptyContentDB.bak";
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		string name = current.Name;
		ULS.SendTraceTag(3224844u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Replacing placeholder UserName in Versions table with {0}", name);
		name = SqlSession.QuoteString(name);
		string strPostRestoreAction = "\r\nUPDATE " + SqlSession.QuoteIdentifier(strDatabaseName) + ".[dbo].[Versions] SET UserName='" + name + "'";
		SPDatabase.CreateFromFilePath(connBuilder, strDatabaseName, strPrebakedPath, fCreateNewShare: true, strPostRestoreAction);
	}

	public static SPContentDatabase CreateUnattachedContentDatabase(SqlConnectionStringBuilder connection)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		return CreateUnattachedContentDatabase(connection.DataSource, connection.InitialCatalog, connection.UserID, connection.Password);
	}

	public static SPContentDatabase CreateUnattachedContentDatabase(string databaseInstanceServer, string databaseName, string username, string password)
	{
		SPSqlConnectionString.SplitServerAndInstance(databaseInstanceServer, out var server, out var instance);
		SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder();
		safeSqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(server, instance);
		safeSqlConnectionStringBuilder.InitialCatalog = databaseName;
		safeSqlConnectionStringBuilder.Enlist = false;
		if (string.IsNullOrEmpty(username))
		{
			safeSqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			safeSqlConnectionStringBuilder.IntegratedSecurity = false;
			safeSqlConnectionStringBuilder.UserID = username;
			safeSqlConnectionStringBuilder.Password = ((password == null) ? string.Empty : password);
		}
		SPFarm local = SPFarm.Local;
		SPServer sPServer = new SPServer(server, local, Guid.NewGuid());
		SPFarm.Local.Servers.Ensure(sPServer);
		bool flag = false;
		SPDatabaseServiceInstance sPDatabaseServiceInstance = sPServer.ServiceInstances.GetValue<SPDatabaseServiceInstance>(instance);
		if (sPDatabaseServiceInstance == null)
		{
			sPDatabaseServiceInstance = new SPDatabaseServiceInstance(instance, sPServer, local.Services.GetValue<SPDatabaseService>());
			if (!string.IsNullOrEmpty(username))
			{
				sPDatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
			}
			sPServer.ServiceInstances.Ensure(sPDatabaseServiceInstance);
		}
		else
		{
			foreach (SPDatabase database in sPDatabaseServiceInstance.Databases)
			{
				if (database is SPContentDatabase && database.Name == databaseName)
				{
					flag = true;
				}
			}
		}
		SPWebApplication local2 = SPAdministrationWebApplication.Local;
		ULS.SendTraceTag(1633773362u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Connecting to unattached content database. Connection string acquired: {0}. On Thread {1}.", SqlSession.GetConnectionStringForLogging(safeSqlConnectionStringBuilder.ToString()), Thread.CurrentThread.ManagedThreadId);
		SPContentDatabase sPContentDatabase = new SPContentDatabase(sPDatabaseServiceInstance, databaseName, username, password, 10000, 10000, SPObjectStatus.Online);
		sPContentDatabase.ConnectionString = safeSqlConnectionStringBuilder;
		sPContentDatabase.WebApplication = local2;
		sPContentDatabase.m_ExistsInFarm = flag;
		sPContentDatabase.m_IsAttachedToFarm = false;
		sPContentDatabase.Details["ExistsInFarm"] = Convert.ToString(flag);
		sPContentDatabase.Details["IsAttachedToFarm"] = "false";
		sPContentDatabase.Invalidate();
		sPContentDatabase.SetUnattachedDatabase(isUI: false);
		sPContentDatabase.PromoteProperties();
		SPAdministratorActionProvider.LogAdministratorAction("Administration.ContentDatabase.New", sPContentDatabase.DisplayName, sPContentDatabase.Details);
		return sPContentDatabase;
	}

	internal void SetUnattachedDatabase(bool isUI)
	{
		Guid id = base.Id;
		Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
		if (hashtable == null)
		{
			hashtable = new Hashtable();
			SPThreadContext.Set("unattachedDatabases", hashtable);
		}
		if (hashtable != null && !hashtable.ContainsKey(id))
		{
			hashtable.Add(id, this);
			if (isUI)
			{
				SPThreadContext.Items["UnattachedUI"] = "true";
			}
			else
			{
				SPThreadContext.Items["UnattachedDatabase"] = "true";
			}
		}
	}

	internal void RemoveUnattachedDatabase(bool isUI)
	{
		Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
		Guid id = base.Id;
		if (hashtable == null)
		{
			throw new InvalidOperationException();
		}
		if (hashtable.ContainsKey(id))
		{
			hashtable.Remove(id);
			if (hashtable.Count == 0)
			{
				if (isUI)
				{
					SPThreadContext.Items["UnattachedUI"] = "false";
				}
				else
				{
					SPThreadContext.Items["UnattachedDatabase"] = "false";
				}
			}
			return;
		}
		throw new InvalidOperationException();
	}

	internal void UpdateAlternateAccessMapping(SPAlternateUrlCollection collection)
	{
		try
		{
			if (AlternateAccessMappingXml == null || collection.HasMissingUrl(AlternateAccessMappingXml))
			{
				DirtyDocumentWithForwardLinks();
			}
		}
		catch (Exception)
		{
		}
		AlternateAccessMappingXml = collection.Xml;
	}

	internal void DirtyDocumentWithForwardLinks()
	{
		ULS.SendTraceTag(1652044914u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "All documents with forward links in content database [{0}] is being dirtied.", new object[1] { this }));
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DirtyDocWithForwardLinks();
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number != 3906)
			{
				throw;
			}
		}
	}

	internal HashSet<Guid> GetSiteNeedsFeatureUpgrade()
	{
		Dictionary<Guid, bool> dictSitesNeedUpgrade = null;
		Dictionary<Guid, bool> dictSitesNeedFeatureUpgrade = null;
		SPContentDatabaseSequence.GetSiteNeedsUpgrade(SPManager.Instance.Session, this, out dictSitesNeedUpgrade, out dictSitesNeedFeatureUpgrade);
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (KeyValuePair<Guid, bool> item in dictSitesNeedUpgrade)
		{
			hashSet.Add(item.Key);
		}
		foreach (KeyValuePair<Guid, bool> item2 in dictSitesNeedFeatureUpgrade)
		{
			hashSet.Add(item2.Key);
		}
		return hashSet;
	}

	internal void GetAppSiteDomainPrefix(Guid siteId, out string subscriptionName, out string appSiteDomainId)
	{
		SqlParameter SubscriptionName = null;
		SqlParameter AppSiteDomainId = null;
		subscriptionName = null;
		appSiteDomainId = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAppSiteDomainPrefix(siteId, out SubscriptionName, out AppSiteDomainId);
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 2:
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2461981u, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", siteId.ToString());
			break;
		default:
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetAppSiteDomainPrefix", sPSqlCommand.ReturnValue));
		case 0:
			break;
		}
		if (SubscriptionName != null && DBNull.Value != SubscriptionName.Value)
		{
			subscriptionName = (string)SubscriptionName.Value;
		}
		if (AppSiteDomainId != null && DBNull.Value != AppSiteDomainId.Value)
		{
			appSiteDomainId = (string)AppSiteDomainId.Value;
		}
	}

	internal void GetSiteUrls(Guid siteId, out List<SPSiteUrl> siteUrls)
	{
		siteUrls = null;
		SqlParameter SiteUrls = null;
		SqlParameter FullUrl = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteUrls(siteId, out FullUrl, out SiteUrls);
		base.SqlSession.ExecuteNonQuery(sPSqlCommand);
		switch (sPSqlCommand.ReturnValue)
		{
		case 2:
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2461982u, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", siteId.ToString());
			break;
		default:
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSiteUrls", sPSqlCommand.ReturnValue));
		case 0:
			break;
		}
		if (SiteUrls == null || DBNull.Value == SiteUrls.Value)
		{
			return;
		}
		string text = (string)SiteUrls.Value;
		if (!string.IsNullOrEmpty(text))
		{
			string path = null;
			if (FullUrl != null && DBNull.Value != FullUrl.Value)
			{
				path = (string)FullUrl.Value;
			}
			siteUrls = SiteUrlsStr2Lst(text, path);
		}
	}

	internal void SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls)
	{
		if (string.IsNullOrEmpty(subscriptionName))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461983u, ULSCat.msoulscat_WSS_AppDeployment, "subscriptionName", typeof(ArgumentNullException));
		}
		if (string.IsNullOrEmpty(appSiteDomainId))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461984u, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainId", typeof(ArgumentNullException));
		}
		ULS.SendTraceTag(2461985u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to set app site domain prefix in content db. Site Id {0}. SubscriptionName is {1}. AppSiteDomaindId is {2}.", siteId, subscriptionName, appSiteDomainId);
		if (string.IsNullOrEmpty(appSiteDomainId))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461986u, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainId", typeof(ArgumentNullException));
		}
		SPStoredProceduresContent.tvpSiteUrls2 SiteUrls;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetAppSiteDomainPrefixInContentDb(siteId, subscriptionName, appSiteDomainId, out SiteUrls))
		{
			SiteUrlsToTvpSiteUrls2(siteUrls, ref SiteUrls);
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 2:
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(2461987u, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", siteId);
				break;
			default:
				ULS.SendTraceTag(2462016u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Invalid return code {0} from store proc proc_SetAppSiteDomainPrefixInContentDb", sPSqlCommand.ReturnValue);
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_SetAppSiteDomainPrefixInContentDb", sPSqlCommand.ReturnValue));
			case 0:
				break;
			}
		}
		ULS.SendTraceTag(2462017u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Set app site domain prefix in content db. Site Id {0}. SubscriptionName is {1}. AppSiteDomaindId is {2}.", siteId, subscriptionName, appSiteDomainId);
	}

	internal static void SiteUrlsToTvpSiteUrls2(List<SPSiteUrl> siteUrls, ref SPStoredProceduresContent.tvpSiteUrls2 tvpSiteUrls)
	{
		if (siteUrls == null || siteUrls.Count == 0)
		{
			return;
		}
		foreach (SPSiteUrl siteUrl in siteUrls)
		{
			Uri url = siteUrl.Url;
			tvpSiteUrls.Add(SPHttpUtility.UrlPathDecode(url.Authority, allowHashParameter: false), url.Scheme, (byte)siteUrl.Zone, siteUrl.AppSiteDomainId);
		}
	}

	protected internal override void CleanupAfterMount()
	{
		CleanupAfterMount("dbo");
	}

	internal override void CleanupAfterMount(string schemaName)
	{
		base.CleanupAfterMount(schemaName);
		ConcurrentSiteUpgradeSessionLimit = 10u;
	}

	internal bool IsPostRegisterFixupFlagSet(SPContentDatabasePostRegisterFixupFlag flag)
	{
		return 0 != ((uint)PostRegisterFixupFlags & (uint)flag);
	}

	internal void SetPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag flag)
	{
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			PostRegisterFixupFlags |= (int)flag;
		}
	}

	internal void ClearPostRegisterFixupFlag(SPContentDatabasePostRegisterFixupFlag flag)
	{
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			PostRegisterFixupFlags &= (int)(~flag);
		}
	}

	internal bool AcquireUnsafeHighActivityLock(string activityName, string lockName = "HighActivityLock")
	{
		string lockingInfo = string.Empty;
		return AcquireUnsafeHighActivityLock(activityName, out lockingInfo, lockName);
	}

	internal bool AcquireUnsafeHighActivityLock(string activityName, out string lockingInfo, string lockName = "HighActivityLock")
	{
		lockingInfo = string.Empty;
		try
		{
			string text = (lockingInfo = GetDatabaseInformation(lockName));
			if (text != null)
			{
				string[] array = text.Split(',');
				if (array.Length != 4)
				{
					ULS.SendTraceTag(5326921u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Invalid HighActivityLock format for ContentDB [{0}]: [{1}]", Name, text);
				}
				else
				{
					DateTime result = DateTime.MinValue;
					if (!DateTime.TryParse(array[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
					{
						ULS.SendTraceTag(5326922u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Invalid HighActivityLock date format for ContentDB [{0}]: [{1}]", Name, text);
					}
					else if (DateTime.UtcNow.Subtract(result).TotalHours > 12.0)
					{
						ULS.SendTraceTag(5326923u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock expired for ContentDB [{0}]: [{1}]", Name, text);
					}
					else
					{
						bool flag = true;
						if (!SPKillSwitch.IsActivated(new Guid("946434b7-c21f-4ccd-8e95-48f28c02a6bb"), "5/18/2017", "HighActivityLockExcemptSameActivity") && string.Equals(array[0], activityName, StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(23081036u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock currently locked for ContentDB [{0}] for Activity [{1}] but will be ignored due to matching activity: [{2}]", Name, activityName, text);
							flag = false;
						}
						if (flag)
						{
							ULS.SendTraceTag(5326924u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock currently locked for ContentDB [{0}] for Activity [{1}]: [{2}]", Name, activityName, text);
							return false;
						}
					}
				}
			}
			text = $"{activityName},{DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)},{Environment.MachineName},{Process.GetCurrentProcess().Id}";
			SetDatabaseInformation(lockName, text);
			string text2 = (lockingInfo = GetDatabaseInformation(lockName));
			if (text2 == text)
			{
				ULS.SendTraceTag(5326925u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock successfully locked for ContentDB [{0}]: [{1}]", Name, text);
				return true;
			}
			ULS.SendTraceTag(5326926u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "HighActivityLock lock failed due to another lock for ContentDB [{0}]: expected [{1}], found [{2}]", Name, text, text2);
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5326927u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception inside HighActivityLock.AcquireUnsafeHighActivityLock for ContentDB [{0}]: [{1}]", Name, ex.ToString());
		}
		return true;
	}

	internal void ReleaseUnsafeHighActivityLock(string activityName, string lockName = "HighActivityLock")
	{
		try
		{
			string databaseInformation = GetDatabaseInformation(lockName);
			if (databaseInformation != null)
			{
				string[] array = databaseInformation.Split(',');
				if (array.Length != 4)
				{
					ULS.SendTraceTag(5326928u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Invalid HighActivityLock format for ContentDB [{0}]: [{1}]", Name, databaseInformation);
				}
				else if (array[0] != activityName)
				{
					ULS.SendTraceTag(5326929u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "HighActivityLock name mismatch for ContentDB [{0}]: [{1}]", Name, databaseInformation);
				}
				else
				{
					SetDatabaseInformation(lockName, null);
					ULS.SendTraceTag(5326930u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HighActivityLock successfully unlocked for ContentDB [{0}]: [{1}]", Name, databaseInformation);
				}
			}
			else
			{
				ULS.SendTraceTag(5326931u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "HighActivityLock does not exist even though expected for ContentDB [{0}]", Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5326932u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception inside HighActivityLock.ReleaseUnsafeHighActivityLock for ContentDB [{0}]: [{1}]", Name, ex.ToString());
		}
	}

	private void EnsureAttachedToFarm()
	{
		if (!IsAttachedToFarm)
		{
			string text = UpgradeContext["AllowUnattached"];
			if (text == null || 0 != string.Compare(text, "true", StringComparison.OrdinalIgnoreCase))
			{
				throw new NotSupportedException();
			}
			ULS.SendTraceTag(4760387u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Allow unattached content db because of the UpgradeContext[AllowUnattached] is true");
		}
	}

	internal virtual void ValidateAsMigrationTarget(ServiceExtensionType serviceType, Guid partitionId, SPDatabaseMigrationOptions migrationOptions, ref bool isSubscription)
	{
		ULS.SendTraceTag(5309514u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Validating content database '{0}' for migration of partition ID '{1}' and service type '{2}'.", DisplayName, partitionId, serviceType);
		try
		{
			if (Status != SPObjectStatus.Online)
			{
				throw new InvalidOperationException(SPResource.GetString("ContentDatabaseNotOnline", DisplayName, Status));
			}
			if (IsReadOnly)
			{
				throw new InvalidOperationException(SPResource.GetString("ContentDatabaseCannotBeUsedForMigration", DisplayName, "IsReadOnly"));
			}
			isSubscription = SiteSubscriptions[partitionId] != null;
			if (!isSubscription)
			{
				if (!SiteExists(partitionId, false))
				{
					throw new InvalidOperationException(SPResource.GetString("SiteCollectionNotFoundInDestinationDatabase", partitionId, DisplayName));
				}
			}
			else if ((migrationOptions & SPDatabaseMigrationOptions.Overwrite) == 0 && SPServiceDataMap.GetServiceDataSubscription(serviceType, this).Contains(partitionId))
			{
				throw new InvalidOperationException(SPResource.GetString("SiteSubscriptionDuplicateSubscriptionMapping", base.Id, serviceType));
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(5309515u, ULSCat.msoulscat_WSS_Database, ex, "Could not validate content database '{0}' for migration of partition ID '{1}' and service type '{2}'.", DisplayName, partitionId, serviceType);
			throw;
		}
	}

	internal virtual bool RemoveOneSubscriptionMap(Guid siteSubscriptionId)
	{
		bool result = true;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)DatabaseExtensions)
		{
			if (string.IsNullOrEmpty(item.SiteSubscriptionDeletionStoredProcedureName))
			{
				continue;
			}
			int num = 5;
			while (num > 0)
			{
				try
				{
					string query = string.Format(CultureInfo.InvariantCulture, "EXEC {0} @SiteSubscriptionId;", new object[1] { item.SiteSubscriptionDeletionStoredProcedureName });
					sPSqlCommand.SetQuery(query);
					sPSqlCommand.CommandTimeout = 0;
					base.SqlSession.ExecuteNonQuery(sPSqlCommand);
					num = 0;
				}
				catch (Exception ex)
				{
					num--;
					if (num == 0)
					{
						result = false;
					}
					ULS.SendTraceTag(5611737u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error executing [{0}] (retry {1}) on content database extention[{2}:{3}:{4}] : {5}", item.SiteSubscriptionDeletionStoredProcedureName, num, ToString(), siteSubscriptionId, item.ToString(), ex.ToString());
				}
			}
		}
		return result;
	}

	internal virtual bool HasFundamentalSite(Guid subscriptionId)
	{
		ULS.SendTraceTag(7984709u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HasFundamentalSite called on subscription {0}", subscriptionId);
		ISPSiteLookupProviderExtensionMap iSPSiteLookupProviderExtensionMap = base.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
		Guid defaultExtensionDataHost = iSPSiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(subscriptionId);
		ULS.SendTraceTag(7984710u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "HasFundamentalSite found funsite database {0} for subscription {1}", defaultExtensionDataHost, subscriptionId);
		return defaultExtensionDataHost == base.Id;
	}

	public void RemoveSubscriptionMaps(Guid[] sourceSiteSubscriptionIds, Guid[] targetSiteSubscriptionIds, bool isMitosisSource, bool isExtraLargeTenant)
	{
		Guid[] array = (isMitosisSource ? targetSiteSubscriptionIds : sourceSiteSubscriptionIds);
		bool flag = true;
		ULS.SendTraceTag(5611734u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Remove [{0}] subscription maps from db [{1}]. IsMitosisSource [{2}]. IsExtraLargeTenant [{3}].", array.Length, DisplayName, isMitosisSource, isExtraLargeTenant);
		if (isExtraLargeTenant && targetSiteSubscriptionIds.Length != 1)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Dedicated content database must belong to one and only one subscription id. {0}", new object[1] { targetSiteSubscriptionIds.Length }));
		}
		Guid guid = targetSiteSubscriptionIds[0];
		if (isExtraLargeTenant && isMitosisSource)
		{
			ULS.SendTraceTag(7984711u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Processing extra large subscription {0} as the mitosis source.", guid);
			if (!HasFundamentalSite(guid))
			{
				ULS.SendTraceTag(7984712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Extra Large Tenant [{0}] is splitting from db [{1}]. Removing service DSN from it since it does not contain the fundamental site.", guid, DisplayName);
				flag = RemoveOneSubscriptionMap(guid);
				ResetServiceData(guid);
			}
			if (!flag)
			{
				throw new InvalidOperationException("One or more RemoveOneSubscriptionMap call has failed. Read ULS logs for more details.");
			}
			return;
		}
		Guid[] array2 = array;
		foreach (Guid guid2 in array2)
		{
			flag = RemoveOneSubscriptionMap(guid2) && flag;
			ResetServiceData(guid2);
		}
		if (isExtraLargeTenant && !isMitosisSource)
		{
			ULS.SendTraceTag(7984713u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Processing extra large subscription {0} as the mitosis target.", guid);
			if (!HasFundamentalSite(guid))
			{
				ULS.SendTraceTag(7984714u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Extra Large Tenant [{0}] is splitting to db [{1}]. Removing service DSN from it since it does not contain the fundamental site.", guid, DisplayName);
				flag = RemoveOneSubscriptionMap(guid) && flag;
				ResetServiceData(guid);
			}
		}
		if (!isMitosisSource)
		{
			RestoreExtensionMap();
		}
		if (!flag)
		{
			throw new InvalidOperationException("One or more RemoveOneSubscriptionMap call has failed. Read ULS logs for more details.");
		}
	}

	internal virtual void ResetServiceData(Guid tenantId)
	{
		SPServiceDataMap.ResetServiceDataDsn(tenantId, ServiceExtensionType.All, this);
	}

	internal long ValidateABSLocationOnBlobs(int BatchLimit, SPJobState jobState)
	{
		long totalBlobsProcessed = 0L;
		long totalBlobsFailedVerification = 0L;
		bool finishedScan = false;
		if (!SPContentDatabaseLockManager.CanProcessContentDatabase(this))
		{
			return 0L;
		}
		if (!AbsLocatorPopulationEnabled)
		{
			return 0L;
		}
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			ULS.SendTraceTag(19714704u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "ABS is not deployed on this farm, so we can't validate the ABS Locator.");
			return 0L;
		}
		if (DateTime.UtcNow < SkipAbsLocatorValidationStreamExpires)
		{
			ULS.SendTraceTag(19714705u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Currently {0} database is locked from doing another validation. The Expiration is {1}", Name, SkipAbsLocatorValidationStreamExpires);
			return 0L;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AbsValidateLocators", TaggingUtilities.ReserveTag(19714706u), TaggingUtilities.ReserveTag(19714707u), TaggingUtilities.ReserveTag(19714708u));
		try
		{
			LockForAbsLocatorValidation(lockForProcessing: true, totalBlobsProcessed);
			using (new SPMonitoredScope("ABS Locator Repair for Database : " + Name))
			{
				RemoteBlobStorageSettings.ValidateABSLocators(currentContentAbsStore, this, 300, BatchLimit, jobState, out totalBlobsProcessed, out totalBlobsFailedVerification, out finishedScan);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19714709u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "There was an exception during the ABS Locator validation on database {0} . {1}", Name, ex);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19714710u), ex, new Dictionary<string, object> { { "DatabaseName", Name } });
			throw;
		}
		finally
		{
			if (finishedScan && totalBlobsProcessed == 0)
			{
				DateTime expirationTime = DateTime.UtcNow.AddHours(7.0);
				LockForAbsLocatorValidationUntilTime(expirationTime, totalBlobsProcessed);
			}
			else
			{
				LockForAbsLocatorValidation(lockForProcessing: false, totalBlobsProcessed);
			}
		}
		sPReliabilityMonitor.Success(new Dictionary<string, object>
		{
			{ "DatabaseName", Name },
			{ "BlobsProcessed", totalBlobsProcessed },
			{ "BlobsFailedVerification", totalBlobsFailedVerification }
		});
		return totalBlobsProcessed;
	}

	internal long DrainStreamstoAzure()
	{
		long num = 0L;
		using SPABSHashChecker absHashChecker = new SPABSHashChecker();
		return DrainStreamsToABSStore(absHashChecker, 5000L, null);
	}

	internal long DrainStreamsToABSStore(SPABSHashChecker absHashChecker, long BatchLimit, SPJobState jobState)
	{
		long bytesDrained = 0L;
		long bytesOrphaned = 0L;
		if (!SPContentDatabaseLockManager.CanProcessContentDatabase(this) || !SupportsWholeDBForABSDraining)
		{
			return bytesDrained;
		}
		if (!DrainingToAbsTimerJobEnabled)
		{
			return bytesDrained;
		}
		if (absHashChecker == null)
		{
			return bytesDrained;
		}
		if (SPFarm.Local.ServerDebugFlags.Contains(6015) && (jobState == null || !(bool)jobState["PreDrain"]))
		{
			ULS.SendTraceTag(19994440u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "We don't support the LeaveContentInline flag if its not for pre-drain timerjob.");
			return bytesDrained;
		}
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(5624012u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Draining job enabled, but we are unable to get an AbsBlobStore.");
			return bytesDrained;
		}
		string name = Name;
		if (SkipDrainInlineStreamUntilTomorrow)
		{
			string databaseInformation = GetDatabaseInformation("_SkipDrainStreamUntilTomorrow");
			ULS.SendTraceTag(5624013u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "There is another DrainInLineStream timer job runs for this DB " + name + " Time and Server: " + databaseInformation);
			return bytesDrained;
		}
		LockForDrain(fLock: true, bytesDrained);
		try
		{
			ULS.SendTraceTag(5849816u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Start the  DrainInLineStream timer job runs for this DB " + name);
			using (new SPMonitoredScope("ABS Draining for db : " + name))
			{
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore != null)
				{
					RemoteBlobStorageSettings.MigrateSiteToAbsStorage(currentContentAbsStore, this, Guid.Empty, absHashChecker, BatchLimit, jobState, out bytesDrained, out bytesOrphaned);
				}
			}
			ULS.SendTraceTag(5624014u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for DB {0} Drained {1} bytes. Orphaned {2} bytes. ", name, bytesDrained.ToString(CultureInfo.InvariantCulture), bytesOrphaned.ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5624015u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for DB {0} throw exceptions {1}, Drained {2} bytes. Orphaned {3} bytes.", name, ex.ToString(), bytesDrained.ToString(CultureInfo.InvariantCulture), bytesOrphaned.ToString(CultureInfo.InvariantCulture));
			throw;
		}
		finally
		{
			LockForDrain(fLock: false, bytesDrained);
		}
		return bytesDrained;
	}

	internal List<RawSiteKeyInfo> GetSiteKeyInfoForTenant(Guid siteSubscriptionId)
	{
		if (!SupportsTenantKeyId)
		{
			throw new NotImplementedException("Database is not upgraded to correct schema to run this.");
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyInfoForSitesInSiteSubscription(siteSubscriptionId);
		using SqlDataReader reader = base.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		return ProcessSiteKeyInfoReader(reader);
	}

	internal List<RawSiteKeyInfo> GetSiteKeyInfoForTenantWithIncorrectKey(Guid siteSubscriptionId)
	{
		if (!SupportsTenantKeyId)
		{
			throw new NotImplementedException("Database is not upgraded to correct schema to run this.");
		}
		SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: true);
		SPSite fundamentalSite = sPTenantStore.FundamentalSite;
		RawSiteKeyInfo rawSiteKeyInfo = fundamentalSite.ContentDatabase.GetSiteKeyInfoForSite(fundamentalSite.SiteId).First();
		if (rawSiteKeyInfo == null)
		{
			ULS.SendTraceTag(22344392u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "We could not find a RawSiteKeyInfo for site [{0}]", fundamentalSite.SiteId);
			return null;
		}
		if (rawSiteKeyInfo.TenantKeyId == Guid.Empty)
		{
			ULS.SendTraceTag(22344393u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Site key is not enabled on site [{0}]", fundamentalSite.SiteId);
			return null;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyInfoForSitesInSubscriptionWithWrongTenantKeyId(siteSubscriptionId, rawSiteKeyInfo.TenantKeyId);
		using SqlDataReader reader = base.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		return ProcessSiteKeyInfoReader(reader);
	}

	internal List<RawSiteKeyInfo> GetSiteKeyInfoForSite(Guid siteId)
	{
		if (!SupportsTenantKeyId)
		{
			throw new NotImplementedException("Database is not upgraded to correct schema to run this.");
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeyInfoForSite(siteId);
		using SqlDataReader reader = base.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		return ProcessSiteKeyInfoReader(reader);
	}

	private List<RawSiteKeyInfo> ProcessSiteKeyInfoReader(SqlDataReader reader)
	{
		List<RawSiteKeyInfo> list = new List<RawSiteKeyInfo>();
		while (reader.Read())
		{
			Guid siteId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			byte[] siteKeyLocatorBytes = (reader.IsDBNull(1) ? null : ((byte[])reader.GetValue(1)));
			Guid tenantKeyId = (reader.IsDBNull(2) ? Guid.Empty : reader.GetGuid(2));
			list.Add(new RawSiteKeyInfo(siteId, siteKeyLocatorBytes, tenantKeyId));
		}
		return list;
	}

	internal string ShrinkDrainedDB()
	{
		if (!DrainingToAbsTimerJobEnabled)
		{
			return null;
		}
		if (!SPKillSwitch.IsActivated(shrinkHarderForSqlAzure, "3/12/2018", "shrink harder for sql azure") && base.IsSqlAzure)
		{
			return ShrinkDBInternal(int.MaxValue, 10240, 2048, 50, 2);
		}
		return ShrinkDBInternal(int.MaxValue, 10240, 2048);
	}

	internal void RemoveComplianceTagsMarkForDeletion()
	{
		string name = Name;
		ULS.SendTraceTag(18425743u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start to remove ComplianceTag Marked for Deletion For this DB " + name);
		using (new SPMonitoredScope("Reset Disabled ComplianceTags : " + name))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ResetComplianceTagMarkForDeletion();
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				ULS.SendTraceTag(18425744u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not Completed remove ComplianceTag Marked for Deletion For this db  {1} in time, need to run it later with return code {0} .", sPSqlCommand.ReturnValue, name);
			}
		}
		ULS.SendTraceTag(18425745u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "finished calling remove ComplianceTag Marked for Deletion For this db " + name);
	}

	internal void UpdateComplianceTagsMarkForUpdate()
	{
		string name = Name;
		ULS.SendTraceTag(25298241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Start to update ComplianceTag marked for update for this DB " + name);
		using (new SPMonitoredScope("Update ComplianceTags : " + name))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateComplianceTagMarkForUpdate();
			base.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				ULS.SendTraceTag(25298242u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Not Completed update ComplianceTag Marked for update For this db  {1} in time, need to run it later with return code {0} .", sPSqlCommand.ReturnValue, name);
			}
		}
		ULS.SendTraceTag(25298243u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "finished calling update ComplianceTag Marked for Update For this db " + name);
	}

	public void ShrinkDB(int shrinkDeltaMB, int iterationCount)
	{
		ShrinkDBMessage(shrinkDeltaMB, iterationCount);
	}

	internal string ShrinkDBMessage(int shrinkDeltaMB, int iterationCount)
	{
		string text = null;
		if (!AcquireUnsafeHighActivityLock("SPContentDatabase.ShrinkDB"))
		{
			ULS.SendTraceTag(7373700u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping shrink of the database because it was unable to acquire HighActivityLock.", Name);
			return null;
		}
		try
		{
			return ShrinkDBInternal(int.MaxValue, 0, shrinkDeltaMB, iterationCount, 0);
		}
		finally
		{
			ReleaseUnsafeHighActivityLock("SPContentDatabase.ShrinkDB");
		}
	}

	internal string ShrinkDBInternal(int maxTargetSizeMB = int.MaxValue, int minDBFreeSizeMB = 51200, int shrinkDeltaMB = 10000, int iterationCount = 50, int minFreeUsedRatio = 5)
	{
		string text = null;
		if (SPKillSwitch.IsActivated(shrinkForSqlAzure, "3/12/2018", "shrink for sql azure") && base.IsSqlAzure)
		{
			return null;
		}
		try
		{
			string cmdText = string.Format("\r\n                    DECLARE @DBSizeMB int\r\n                    DECLARE @DBFreeSize int\r\n                    DECLARE @DBTargetSizeMB int \r\n                    DECLARE @MaxShrinkSizeMB int        \r\n                    SET @MaxShrinkSizeMB = {0}\r\n                    DECLARE @Shrinkcount int \r\n                    SET @Shrinkcount = 0\r\n                    \r\n                    SELECT \r\n                        @DBSizeMB =   convert(decimal(12,2),round(datafile.size/128.000,2)) ,\r\n                        @DBTargetSizeMB = convert(decimal(12,2),round(fileproperty(datafile.name,'SpaceUsed')/128.000,2)),\r\n                        @DBFreeSize =convert(decimal(12,2),round((datafile.size-fileproperty(datafile.name,'SpaceUsed'))/128.000,2)) \r\n                    FROM  dbo.sysfiles as datafile\r\n                    WHERE fileid = 1\r\n                    PRINT 'DB size ' + convert(nvarchar(1000), @DBSizeMB, 127) + 'MB, used size ' + convert(nvarchar(1000), @DBTargetSizeMB, 127) + 'MB, free ratio ' + convert(nvarchar(1000), @DBSizeMB / @DBTargetSizeMB, 127)\r\n\r\n                    IF (@DBFreeSize > {2} AND @DBTargetSizeMB < {3} AND @DBSizeMB / @DBTargetSizeMB >= {4})\r\n                    BEGIN\r\n                        PRINT 'Shrinking database'\r\n                        SET @DBFreeSize = @MaxShrinkSizeMB + 1\r\n                        WHILE (@DBFreeSize  IS NOT NULL AND @DBFreeSize > @MaxShrinkSizeMB  AND @Shrinkcount < {1})\r\n                        BEGIN            \r\n                            SELECT \r\n                                @DBSizeMB =   convert(decimal(12,2),round(datafile.size/128.000,2)) ,\r\n                                @DBTargetSizeMB = convert(decimal(12,2),round(fileproperty(datafile.name,'SpaceUsed')/128.000,2)),\r\n                                @DBFreeSize =convert(decimal(12,2),round((datafile.size-fileproperty(datafile.name,'SpaceUsed'))/128.000,2)) \r\n                            FROM  dbo.sysfiles as datafile\r\n                            WHERE fileid = 1\r\n                            \r\n                            IF (@DBFreeSize  IS NOT NULL AND @DBFreeSize > @MaxShrinkSizeMB)\r\n                            BEGIN\r\n                                SET @DBTargetSizeMB = @DBSizeMB - @MaxShrinkSizeMB\r\n                            END\r\n                            IF (@DBTargetSizeMB IS NULL OR @DBTargetSizeMB < 10000)\r\n                            BEGIN\r\n                                SET @DBTargetSizeMB = 10000\r\n                            END\r\n                            SET @Shrinkcount = @Shrinkcount + 1\r\n                            PRINT 'Calling DBCC SHRINKFILE with target size ' + convert(nvarchar(1000), @DBTargetSizeMB, 127) + 'MB'\r\n                            DBCC SHRINKFILE(1, @DBTargetSizeMB)\r\n                            PRINT 'DBCC SHRINKFILE completed'\r\n                        END\r\n                    END \r\n                    ELSE\r\n                    BEGIN\r\n                        PRINT 'Database does not meet shrink criteria, skipping'\r\n                    END\r\n                    ", shrinkDeltaMB, iterationCount, minDBFreeSizeMB, maxTargetSizeMB, minFreeUsedRatio);
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.Text;
			SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] = null;
			base.SqlSession.ExecuteNonQuery(sqlCommand, HandleInfoMessage);
			return SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] as string;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6094997u, ULSCat.msoulscat_WSS_Health, ex, "An error occured while shrink  the database, {0}, for shrink ", Name, ex.ToString());
			throw ex;
		}
	}

	private void HandleInfoMessage(object sender, SqlInfoMessageEventArgs ea)
	{
		try
		{
			string text = "[unknown]";
			string text2 = "[unknown]";
			if (sender is SqlConnection sqlConnection)
			{
				text = sqlConnection.DataSource;
				text2 = sqlConnection.Database;
			}
			string text3 = ((SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] is string text4) ? (text4 + Environment.NewLine) : string.Empty);
			ULS.SendTraceTag(16867851u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPContentDatabase.ShrinkDBInternal for {0} on {1}: Message: {2}", text2, text, ea.Message);
			text3 += ea.Message;
			foreach (SqlError error in ea.Errors)
			{
				ULS.SendTraceTag(16867852u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPContentDatabase.ShrinkDBInternal for {0} on {1}: Error Number {2}: {3}", text2, text, error.Number, error.Message);
			}
			SPThreadContext.Items["SPThreadContext.ShrinkMessageKey"] = text3;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16867853u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception thrown inside SPContentDatabase.HandleInfoMessage: {0}", ex.ToString());
		}
	}

	internal int GetNumberOfChangedSites(SPSiteSubscriptionIdentifier siteSubscriptionId, int lookBackTimeWindowInSeconds, IEnumerable<int> excludeRootWebTemplates)
	{
		if (lookBackTimeWindowInSeconds <= 0)
		{
			throw new ArgumentException(null, "lookBackTimeWindowInSeconds");
		}
		if (!SupportsGetNumberOfChangedSites)
		{
			throw new NotSupportedException();
		}
		try
		{
			Guid? siteSubscriptionId2 = null;
			if (siteSubscriptionId != null)
			{
				siteSubscriptionId2 = siteSubscriptionId.Id;
			}
			SPStoredProceduresContent.tvpArrayOfInts ExcludeRootWebTemplates;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetNumberOfChangedSites(siteSubscriptionId2, lookBackTimeWindowInSeconds, out ExcludeRootWebTemplates);
			if (excludeRootWebTemplates != null)
			{
				foreach (int excludeRootWebTemplate in excludeRootWebTemplates)
				{
					ExcludeRootWebTemplates.Add(excludeRootWebTemplate);
				}
			}
			return (int)base.SqlSession.ExecuteScalar(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18474903u, ULSCat.msoulscat_WSS_Database, ex, "Failed to get number of changed sites from SPContentDatabase [ID={0}, Name={1}].", base.Id, Name);
			throw;
		}
	}

	private List<AppSiteInfo> GetAppSiteInfoList()
	{
		List<AppSiteInfo> list = null;
		if (SupportsDatabaseAppWebDomainNames)
		{
			try
			{
				list = new List<AppSiteInfo>();
				Guid guid = Guid.Empty;
				using (new SPMonitoredScope("SPStoredProceduresContent.proc_App_GetAppSiteInfo"))
				{
					SqlParameter MinSiteId = new SqlParameter("@MinSiteId", guid);
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppSiteInfo(5000, out MinSiteId);
					MinSiteId.Direction = ParameterDirection.InputOutput;
					do
					{
						MinSiteId.Value = guid;
						using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand))
						{
							while (sqlDataReader.Read())
							{
								Guid guid2 = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
								string text = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
								string text2 = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
								if (guid2 != Guid.Empty && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
								{
									list.Add(new AppSiteInfo(guid2, text, text2));
									continue;
								}
								ULS.SendTraceTag(19759755u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Invalid app site info. siteId = {0}, subscriptionName = [{1}], appSiteDomainId = [{2}]", guid2, (text == null) ? "(null)" : text, (text2 == null) ? "(null)" : text2);
							}
						}
						guid = (((SqlGuid)MinSiteId.SqlValue).IsNull ? Guid.Empty : ((Guid)MinSiteId.Value));
					}
					while (guid != Guid.Empty);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19759756u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to read app site info. ex = {0}", ex.ToString());
				list = null;
			}
		}
		else
		{
			ULS.SendTraceTag(19759757u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content database {0} does not support reading app site info.", DatabaseId);
		}
		return list;
	}

	private List<string> GetSiteAppWebDomainIds(Guid siteId)
	{
		ULS.SendTraceTag(19759758u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content Database ID = {0}, Site ID = {1}", DatabaseId, siteId);
		List<string> list = null;
		if (SupportsAppWebCloudDns)
		{
			try
			{
				list = new List<string>();
				using (new SPMonitoredScope("SPStoredProceduresContent.proc_App_GetSiteAppWebDomainIds"))
				{
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetSiteAppWebDomainIds(siteId);
					using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
					while (sqlDataReader.Read())
					{
						string text = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19759759u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to read site app web info. ex = {0}", ex.ToString());
				list = null;
			}
		}
		else
		{
			ULS.SendTraceTag(19759760u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Content database {0} does not support reading site app web info.", DatabaseId);
		}
		return list;
	}

	internal List<string> GetAppDomains()
	{
		ULS.SendTraceTag(19759761u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content Database ID = {0}", DatabaseId);
		List<string> list = new List<string>();
		try
		{
			List<AppSiteInfo> appSiteInfoList = GetAppSiteInfoList();
			if (appSiteInfoList != null)
			{
				foreach (AppSiteInfo item in appSiteInfoList)
				{
					List<string> siteAppWebDomainIds = GetSiteAppWebDomainIds(item.SiteId);
					if (siteAppWebDomainIds == null)
					{
						continue;
					}
					foreach (string item2 in siteAppWebDomainIds)
					{
						string cnameName = Microsoft.SharePoint.Utilities.SPUtility.GetCnameName(item.SubscriptionName, item.AppSiteDomainId, item2);
						list.Add(cnameName);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19759762u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to make app web domains. ex = {0}", ex.ToString());
			list = null;
		}
		return list;
	}

	internal void GetAppDomains(Guid siteId, List<string> appWebDomains, out string subscriptionName)
	{
		ULS.SendTraceTag(18990365u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "GetAppDomains:  siteId = {0}, SupportsAppWebCloudDns = {1}", siteId, SupportsAppWebCloudDns);
		subscriptionName = null;
		string text = null;
		try
		{
			if (SupportsAppWebCloudDns)
			{
				using (new SPMonitoredScope("SPStoredProceduresContent.proc_App_GetAppSiteInfoAndWebDomainIds"))
				{
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppSiteInfoAndWebDomainIds(siteId);
					using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand);
					if (sqlDataReader.Read())
					{
						subscriptionName = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
						text = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
					}
					if (!string.IsNullOrEmpty(subscriptionName) && !string.IsNullOrEmpty(text) && sqlDataReader.NextResult())
					{
						while (sqlDataReader.Read())
						{
							string appWebDomainId = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
							string cnameName = Microsoft.SharePoint.Utilities.SPUtility.GetCnameName(subscriptionName, text, appWebDomainId);
							appWebDomains.Add(cnameName);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18990366u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to get app web domains. siteId = {0}, ex = {1}", siteId, ex.ToString());
			throw;
		}
		ULS.SendTraceTag(18990367u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Return from GetAppDomains:  subscriptionName = {0}, appWebDomains.Count = {1}.", subscriptionName, appWebDomains.Count);
	}

	internal List<string> GetAppDomains(List<Guid> siteIdsInScope)
	{
		List<string> list = new List<string>();
		foreach (Guid item in siteIdsInScope)
		{
			ULS.SendTraceTag(18449761u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Get app domains of site ID = {0}", item);
			string subscriptionName = null;
			GetAppDomains(item, list, out subscriptionName);
		}
		return list;
	}

	internal List<string> GetAppDomains(SPSiteSubscription subscription)
	{
		ULS.SendTraceTag(18449762u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Content Database ID = {0}, subscription.Id.Id = {1}", DatabaseId, subscription?.Id.Id ?? Guid.Empty);
		List<string> result = null;
		if (SupportsAppWebCloudDns)
		{
			try
			{
				List<Guid> siteIDsInScope = SPSiteSubscriptionSiteCollection.GetSiteIDsInScope(this, subscription.Id.Id);
				if (siteIDsInScope != null)
				{
					result = GetAppDomains(siteIDsInScope);
				}
				else
				{
					ULS.SendTraceTag(18449763u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Subscription ID = {0} has no site collections in content database ID = {1}.", subscription.Id.Id, DatabaseId);
					result = new List<string>();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18449792u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to make app web domains. ex = {0}", ex.ToString());
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(18449793u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Content database {0} does not support app Cloud DNS.", DatabaseId);
		}
		return result;
	}

	internal List<Guid> GetSiteSubscriptionsInContentDB(bool onlySubsWithFunSites)
	{
		List<Guid> list = null;
		if (!UseContentDBToFetchSiteSubscription)
		{
			list = ((!(base.Farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)) ? new List<Guid>() : iSPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInContentDB(base.Id, onlySubsWithFunSites));
		}
		else
		{
			list = new List<Guid>();
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteSubscriptionsInContentDB(onlySubsWithFunSites);
			using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand))
			{
				while (sqlDataReader.Read())
				{
					list.Add(sqlDataReader.GetGuid(0));
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSiteSubscriptionsInContentDB", sPSqlCommand.ReturnValue));
			}
		}
		return list;
	}

	internal bool DoesSubscriptionExistInDB(Guid subscriptionId)
	{
		if (UseContentDBToFetchSiteSubscription)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CheckSubscriptionIdExistsInContentDB(subscriptionId))
			{
				base.SqlSession.ExecuteNonQuery(sPSqlCommand);
				return sPSqlCommand.ReturnValue == 1;
			}
		}
		if (base.Farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			return iSPSiteLookupProviderSiteSubscription.DoesSubscriptionExist(subscriptionId, base.Farm.Id, null, base.Id);
		}
		throw new NotSupportedException();
	}

	internal IList<string> GetSiteNames(SPSiteCollection.CollectionType type = SPSiteCollection.CollectionType.NonRedirected)
	{
		IList<string> list = new List<string>();
		if (UseContentDBToFetchSiteNames)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteNames();
			using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand))
			{
				while (sqlDataReader.Read())
				{
					string text = sqlDataReader.GetString(0);
					bool boolean = sqlDataReader.GetBoolean(1);
					string schemeString = SPHostHeaderSiteUri.GetSchemeString((SPHostHeaderSiteUriScheme)sqlDataReader.GetInt32(2));
					string item = ((!boolean) ? text.Substring(text.IndexOf('/') + 1) : (schemeString + "://" + text));
					list.Add(item);
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSiteNames", sPSqlCommand.ReturnValue));
			}
		}
		else
		{
			SPSiteLookupProvider siteLookupProvider = base.ConfigurationDatabase.SiteLookupProvider;
			SPConfigurationDatabaseSiteLookupProvider sPConfigurationDatabaseSiteLookupProvider = siteLookupProvider as SPConfigurationDatabaseSiteLookupProvider;
			SPSiteMapDatabaseSiteLookupProvider sPSiteMapDatabaseSiteLookupProvider = siteLookupProvider as SPSiteMapDatabaseSiteLookupProvider;
			if (sPConfigurationDatabaseSiteLookupProvider == null && sPSiteMapDatabaseSiteLookupProvider == null)
			{
				list = siteLookupProvider.GetSiteNames(this);
			}
			else if (sPConfigurationDatabaseSiteLookupProvider != null)
			{
				list = sPConfigurationDatabaseSiteLookupProvider.GetSiteNames(this, SPSiteCollection.Scope.ContentDatabase, type);
			}
			else if (sPSiteMapDatabaseSiteLookupProvider != null)
			{
				list = sPSiteMapDatabaseSiteLookupProvider.GetSiteNames(this, SPSiteCollection.Scope.ContentDatabase, type);
			}
		}
		return list;
	}

	internal List<Guid> GetSiteIdsForSiteSubscriptionInContentDB(Guid siteSubscriptionId)
	{
		if (Guid.Empty == siteSubscriptionId)
		{
			throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", siteSubscriptionId), "siteSubscriptionId");
		}
		List<Guid> list = new List<Guid>();
		if (UseContentDBToFetchSiteIdsForSiteSubscription)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteSubscriptionSiteIdsInContentDatabase(siteSubscriptionId);
			using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand))
			{
				while (sqlDataReader.Read())
				{
					list.Add(sqlDataReader.GetGuid(0));
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSiteSubscriptionSiteIdsInContentDatabase", sPSqlCommand.ReturnValue));
			}
		}
		else if (base.Farm.ConfigurationDatabase.SiteLookupProvider is ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription)
		{
			list = iSPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInContentDatabase(base.Id, siteSubscriptionId);
		}
		return list;
	}

	internal bool ResetSkippedDeadAbsBlobs(int batchSize)
	{
		bool result = false;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ResetSkippedDeadAbsBlobs(batchSize))
		{
			using SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetBoolean(0);
			}
		}
		return result;
	}

	internal void ProvisionNewCollation()
	{
		lock (m_provision_lock)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CreateGB180302022NvpObjects();
			base.SqlSession.ExecuteReader(sPSqlCommand);
		}
		ULS.SendTraceTag(507364819u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Add new collation support to database {0}", Name);
	}
}
