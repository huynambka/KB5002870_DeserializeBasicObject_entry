using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Utilities.Win32;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("C1C16DA1-E487-439b-AE76-A38F61B66793")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDatabase : SPPersistedUpgradableObject, IBackupRestore, ISupportSnapshotUpgrade
{
	private class DefaultSPDatabaseServiceInstanceProvider : ISPDatabaseServiceInstanceProvider
	{
		private SPDatabaseServiceInstancePair _pair;

		public SPDatabaseServiceInstancePair GetServiceInstances(string databaseName, SPDatabaseServiceInstance databaseServiceInstance, SPDatabaseServiceInstance databaseFailoverServiceInstance)
		{
			_pair = _pair ?? new SPDatabaseServiceInstancePair(databaseServiceInstance, databaseFailoverServiceInstance);
			return _pair;
		}
	}

	private class RestoreData
	{
		public string DataName;

		public string LogName;

		public string MdfPath;

		public string LdfPath;
	}

	internal enum MetricsLevel
	{
		Database,
		Pool
	}

	internal enum RefreshPerformanceMetricsResult
	{
		Success,
		Failure,
		Disabled,
		RefreshInProgress,
		RefreshTooSoon,
		DatabaseIsStale
	}

	[Flags]
	protected internal enum DatabaseOptions
	{
		AutoCreateStatistics = 0,
		AutoUpdateStatistics = 1,
		AutoClose = 2,
		AutoShrink = 3,
		AnsiNullDefault = 4,
		AnsiNulls = 5,
		AnsiWarnings = 6,
		ArithAbort = 7,
		ConcatNullYieldsNull = 8,
		CursorCloseOnUpdate = 9,
		DboUseOnly = 0xA,
		DefaultToLocalCursor = 0xB,
		MergePublish = 0xC,
		NumericRoundAbort = 0xD,
		Offline = 0xE,
		Published = 0xF,
		QuotedIdentifier = 0x10,
		ReadOnly = 0x11,
		RecursiveTriggers = 0x12,
		SelectIntoBulkcopy = 0x13,
		SingleUser = 0x14,
		Subscribed = 0x15,
		TornPageDetection = 0x16,
		TruncLogOnChkpt = 0x17
	}

	[Flags]
	internal enum SqlAzureDatabaseOptions
	{
		SqlAzureEditionPremium = 0,
		SqlAzureEditionBasic = 1,
		SqlAzureEditionStandard = 2,
		SqlAzureSLOP1 = 3,
		SqlAzureSLOP2 = 4,
		SqlAzureSLOP4 = 5,
		SqlAzureSLOP6 = 6,
		SqlAzureSLOS7 = 7,
		SqlAzureMaxSize150GB = 8,
		SqlAzureMaxSize400GB = 9,
		SqlAzureMaxSize500GB = 0xA,
		SqlAzureMaxSize1TB = 0xB
	}

	internal abstract class SqlAzureDatabaseSku
	{
		internal enum SqlAzureEdition
		{
			Basic,
			Standard,
			Premium
		}

		internal enum SqlAzureSLOPremium
		{
			P1,
			P2,
			P4,
			P6
		}

		internal enum SqlAzureSLOBasic
		{
			basic
		}

		internal enum SqlAzureSLOStandard
		{
			S7
		}

		internal enum SqlAzureMaxGBSize
		{
			_150,
			_400,
			_1024
		}

		internal string Edition { get; private set; }

		internal string SLO { get; private set; }

		internal int MaxGBSize { get; private set; }

		internal SqlAzureDatabaseSku(Enum edition, Enum serviceLevel, SqlAzureMaxGBSize sizeGb)
		{
			Edition = edition.ToString();
			SLO = serviceLevel.ToString();
			int result = 0;
			if (int.TryParse(sizeGb.ToString().TrimStart('_'), out result))
			{
				MaxGBSize = result;
			}
			else
			{
				MaxGBSize = 400;
			}
		}

		internal SqlAzureDatabaseSku()
		{
		}
	}

	internal sealed class SqlAzureEditionBasic : SqlAzureDatabaseSku
	{
		public SqlAzureEditionBasic(SqlAzureSLOBasic basicSlo, SqlAzureMaxGBSize sizeGb)
			: base(SqlAzureEdition.Basic, basicSlo, sizeGb)
		{
		}
	}

	internal sealed class SqlAzureEditionStandard : SqlAzureDatabaseSku
	{
		public SqlAzureEditionStandard(SqlAzureSLOStandard standardSlo, SqlAzureMaxGBSize sizeGb)
			: base(SqlAzureEdition.Standard, standardSlo, sizeGb)
		{
		}
	}

	internal sealed class SqlAzureEditionPremium : SqlAzureDatabaseSku
	{
		public SqlAzureEditionPremium(SqlAzureSLOPremium premiumSlo, SqlAzureMaxGBSize sizeGb)
			: base(SqlAzureEdition.Premium, premiumSlo, sizeGb)
		{
		}
	}

	private const int m_maxRetryCountForDatabaseCreation = 4;

	private const string AzureDBSPACESQL = "\r\n            select\r\n                   convert(float,sum(reserved_page_count) * 8.0 / 1024.0),\r\n                   convert(float,(sum(reserved_page_count) - sum(used_Page_count))*8.0/1024.0)\r\n            from\r\n                  sys.dm_db_partition_stats";

	private const string DBSPACESQL = "\r\n            declare @pages bigint\r\n                    ,@dbsize bigint\r\n                    ,@logsize bigint\r\n                    ,@reservedpages  bigint\r\n                    ,@usedpages  bigint\r\n\r\n            select @dbsize = sum(convert(bigint,case when status & 64 = 0 then size else 0 end))\r\n            , @logsize = sum(convert(bigint,case when status & 64 <> 0 then size else 0 end))\r\n            from dbo.sysfiles\r\n\r\n            select @reservedpages = sum(a.total_pages),\r\n                   @usedpages = sum(a.used_pages),\r\n                   @pages = sum(\r\n                   CASE\r\n                        When it.internal_type IN (202,204) Then 0\r\n                        When a.type <> 1 Then a.used_pages\r\n                        When p.index_id < 2 Then a.data_pages\r\n                        Else 0\r\n                   END\r\n                )\r\n            from sys.partitions p join sys.allocation_units a on p.partition_id = a.container_id\r\n            left join sys.internal_tables it on p.object_id = it.object_id\r\n\r\n            select\r\n                 convert(float,(@dbsize + @logsize)* 8192.0 / 1048576.0),\r\n                 convert(float, case when @dbsize >= @reservedpages then\r\n                (@dbsize - @reservedpages) * 8192.0 / 1048576 else 0 end)";

	private static Guid DontUseSqlAzureDbOptions = new Guid("6a5e4963-db2e-4d3f-98d2-b5296cc7f0c4");

	private string[] reservedChars = new string[12]
	{
		"'", "\"", ";", "=", "*", "|", "\\", ":", "<", ">",
		"?", "/"
	};

	private SafeSqlConnectionStringBuilder m_nonSnapshotConnectionString;

	private SafeSqlConnectionStringBuilder m_upgSnapshotConnectionString;

	private SafeSqlConnectionStringBuilder m_readOnlyIntentConnectionString;

	private SqlSession m_nonSnapshotSqlSession;

	private SqlSession m_upgSnapshotSqlSession;

	private SqlSession m_readOnlyIntentSqlSession;

	[Persisted]
	private SPDatabaseServiceInstance m_FailoverServiceInstance;

	[Persisted]
	private SPDatabaseSnapshotCollection m_Snapshots;

	[Persisted]
	private bool m_IsSqlAzure;

	[Persisted]
	private bool m_IsSqlAzureSet;

	[Persisted]
	private string m_Username;

	[Persisted]
	private string m_Password;

	[Persisted]
	private SPEncryptedString m_EncryptedPassword;

	[Persisted]
	private SPSecureDBCredential m_dboCredentialSettings;

	[Persisted]
	private SPSecureDBCredential m_dbaccessCredentialSettings;

	private string m_AzureDBProvUsername;

	private string m_AzureDBProvPassword;

	[Persisted]
	private string m_upgradeSnapshotName;

	[Persisted]
	private bool m_supportsSnapshotUpgrade;

	[Persisted]
	private bool m_MultiSubnetFailover;

	[Persisted]
	private SPAvailabilityGroup m_availabilityGroup;

	[Persisted]
	private bool m_BackupOverrideTimeoutHasValue;

	[Persisted]
	private TimeSpan m_BackupOverrideTimeout;

	private bool? m_upgradeInThisProcess;

	private SPSqlServerEngineEdition m_SqlEdition = SPSqlServerEngineEdition.Unknown;

	private SPVolatileCache<Guid, Version> m_VersionsCache;

	private SPDatabaseParameters m_DatabaseParameters;

	private bool? m_CachedIsReadOnly = null;

	private static SPVolatileCache<Guid, long> s_DbVersionCache = new SPVolatileCache<Guid, long>("track database versions");

	private long m_cachedDbPersistObjectVersion = SPConstants.InvalidRowVersion;

	private static SPVolatileCache<Guid, bool> s_contentDbsUpgrading = new SPVolatileCache<Guid, bool>("content dbs upgrading in this process");

	[Persisted]
	private ISPDatabaseServiceInstanceProvider m_customServiceInstanceProvider;

	private static bool? m_ShouldUseDboAccountForAzure = null;

	private static readonly Guid s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch = new Guid("1a23769a-9065-4274-890e-e299c882cf4f");

	private DateTime m_LastBusyRefresh = DateTime.MinValue;

	private int m_InUtilizationRefresh;

	internal double m_Utilization;

	internal static double ThrottlingThreshold = 75.0;

	[Persisted]
	internal TimeSpan PerformanceMetricsRefreshInterval = new TimeSpan(0, 5, 0);

	private bool m_BlockFarmLevelCredential;

	protected static string[] SqlDatabaseOption = new string[24]
	{
		"auto create statistics", "auto update statistics", "autoclose", "autoshrink", "ANSI null default", "ANSI nulls", "ANSI warnings", "arithabort", "concat null yields null", "cursor close on Update",
		"dbo use only", "default to local cursor", "merge publish", "numeric roundabort", "offline", "published", "quoted identifier", "read only", "recursive triggers", "select into/bulkcopy",
		"single user", "subscribed", "torn page detection", "trunc. log on chkpt."
	};

	private static string[] SqlDatabaseOptionNew = new string[24]
	{
		"AUTO_CREATE_STATISTICS", "AUTO_UPDATE_STATISTICS", "AUTO_CLOSE", "AUTO_SHRINK", "ANSI_NULL_DEFAULT", "ANSI_NULLS", "ANSI_WARNINGS", "ARITHABORT", "CONCAT_NULL_YIELDS_NULL", "CURSOR_CLOSE_ON_COMMIT",
		"RESTRICTED_USER,MULTI_USER", "CURSOR_DEFAULT,LOCAL,GLOBAL", "merge publish,,,", "NUMERIC_ROUNDABORT", "OFFLINE,ONLINE", "publish,,,", "QUOTED_IDENTIFIER", "READ_ONLY,READ_WRITE", "RECURSIVE_TRIGGERS", "BULK_LOGGED,FULL",
		"SINGLE_USER,MULTI_USER", "subscribe,,,", "TORN_PAGE_DETECTION", "RECOVERY,SIMPLE,FULL"
	};

	private static readonly ReadOnlyCollection<string> SqlAzureMIUnmodifiedOption = new ReadOnlyCollection<string>(new List<string> { "AUTO_CLOSE", "RESTRICTED_USER,MULTI_USER", "OFFLINE,ONLINE", "READ_ONLY,READ_WRITE", "BULK_LOGGED,FULL", "SINGLE_USER,MULTI_USER", "TORN_PAGE_DETECTION", "RECOVERY,SIMPLE,FULL" });

	private bool m_CanSelectForBackup;

	private bool m_CanSelectForRestore;

	private SPSqlBackupRestoreHelper m_SqlBackup;

	private string m_BackupLocation;

	private string m_schemaVersionXml;

	private bool? m_onHigherSchemaVersion;

	private bool UpgradeInThisProcess
	{
		get
		{
			if (m_upgradeInThisProcess.HasValue)
			{
				return m_upgradeInThisProcess.Value;
			}
			if (s_contentDbsUpgrading.TryGetValue(base.Id, out var retval))
			{
				m_upgradeInThisProcess = retval;
			}
			else
			{
				m_upgradeInThisProcess = false;
			}
			return m_upgradeInThisProcess.Value;
		}
		set
		{
			s_contentDbsUpgrading[base.Id] = value;
			m_upgradeInThisProcess = value;
		}
	}

	bool ISupportSnapshotUpgrade.SupportsSnapshotUpgrade
	{
		get
		{
			return m_supportsSnapshotUpgrade;
		}
		set
		{
			m_supportsSnapshotUpgrade = value;
		}
	}

	internal string UpgradeSnapshotName => m_upgradeSnapshotName;

	public string NormalizedDataSource => ServiceInstance.NormalizedDataSource;

	public ISPDatabaseServiceInstanceProvider ServiceInstanceProvider
	{
		get
		{
			return m_customServiceInstanceProvider ?? new DefaultSPDatabaseServiceInstanceProvider();
		}
		set
		{
			m_customServiceInstanceProvider = value;
		}
	}

	public SPServer Server
	{
		get
		{
			if (ServiceInstance == null)
			{
				ULS.SendTraceTag(8246465u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPDatabase: ServiceInstance is null. Call stack: {0}.", Environment.StackTrace);
			}
			return ServiceInstance.Server;
		}
	}

	public SPDatabaseServiceInstance ServiceInstance => GetServiceInstancePair().ServiceInstance;

	public SPServer FailoverServer
	{
		get
		{
			if (FailoverServiceInstance == null)
			{
				return null;
			}
			return FailoverServiceInstance.Server;
		}
	}

	public virtual SPDatabaseServiceInstance FailoverServiceInstance
	{
		get
		{
			return GetServiceInstancePair().FailoverServiceInstance;
		}
		set
		{
			if (value == null)
			{
				m_FailoverServiceInstance = null;
				if (!SPKillSwitch.IsActivated(s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch, "2016/06/06", "traceConnectionStringOnServerChange"))
				{
					try
					{
						ULS.SendTraceTag(19198082u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.FailoverServiceInstance: Setting failover for {0} [{1}] to null.", ToString(), base.Id);
						GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: false);
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19198083u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.FailoverServiceInstance: Encountered exception when logging after setting failover for {0} [{1}] to null: {2}", ToString(), base.Id, ex);
						return;
					}
				}
				return;
			}
			SPServer server = value.Server;
			if (server == null)
			{
				ULS.SendTraceTag(1768454767u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", "The database services parent SPServer is null");
				throw new InvalidOperationException(SPResource.GetString("NullServerErrorMessage"));
			}
			base.Farm.Servers.Ensure(server);
			server.ServiceInstances.Ensure(value);
			if (value.Id == ServiceInstance.Id)
			{
				throw new SPException(SPResource.GetString("InvalidFailoverServer"));
			}
			m_FailoverServiceInstance = value;
			if (SPKillSwitch.IsActivated(s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch, "2016/06/06", "traceConnectionStringOnServerChange"))
			{
				return;
			}
			try
			{
				ULS.SendTraceTag(19198084u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.FailoverServiceInstance: Setting failover for {0} [{1}] to {2} [{3}].", ToString(), base.Id, server, server.Id);
				GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: false);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19198085u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.FailoverServiceInstance: Encountered exception when logging after setting failover for {0} [{1}]: {2}", ToString(), base.Id, ex2);
			}
		}
	}

	public string DatabaseConnectionString => ConnectionString.ToString();

	public string LegacyDatabaseConnectionString
	{
		get
		{
			string text = new SPSqlConnectionString(DatabaseConnectionString);
			ULS.SendTraceTag(1681091433u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "DatabaseConnectionString acquired.  {0}", new object[1] { SqlSession.GetConnectionStringForLogging(text) }));
			return text;
		}
	}

	private SafeSqlConnectionStringBuilder NonSnapshotConnectionString
	{
		get
		{
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = m_nonSnapshotConnectionString;
			if (safeSqlConnectionStringBuilder == null)
			{
				safeSqlConnectionStringBuilder = (m_nonSnapshotConnectionString = GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: false));
			}
			return safeSqlConnectionStringBuilder;
		}
		set
		{
			m_nonSnapshotConnectionString = value;
		}
	}

	private SafeSqlConnectionStringBuilder UpgradeSnapshotConnectionString
	{
		get
		{
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = m_upgSnapshotConnectionString;
			if (safeSqlConnectionStringBuilder == null)
			{
				safeSqlConnectionStringBuilder = (m_upgSnapshotConnectionString = GenerateConnectionStringFromComponents(upgradeSnapshotConnection: true, readOnlyIntent: false));
			}
			return safeSqlConnectionStringBuilder;
		}
	}

	private SafeSqlConnectionStringBuilder ReadOnlyIntentConnectionString
	{
		get
		{
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = m_readOnlyIntentConnectionString;
			if (safeSqlConnectionStringBuilder == null)
			{
				safeSqlConnectionStringBuilder = (m_readOnlyIntentConnectionString = GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: true));
			}
			return safeSqlConnectionStringBuilder;
		}
	}

	internal SafeSqlConnectionStringBuilder ConnectionString
	{
		get
		{
			if (ConnectToUpgradeSnapshot)
			{
				return UpgradeSnapshotConnectionString;
			}
			return NonSnapshotConnectionString;
		}
		set
		{
			NonSnapshotConnectionString = value;
			InvalidateSqlSession();
		}
	}

	internal virtual bool ShouldUseDboAccount
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("2d642334-6979-43ce-90ab-572e204c23ab"), "11/10/2017", "ShouldUseDboAccount for non-content dbs"))
			{
				if (!m_ShouldUseDboAccountForAzure.HasValue)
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
					ULS.SendTraceTag(25448483u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPDatabase.ShouldUseDboAccount(): return {0}", keyExists.ToString(CultureInfo.InvariantCulture));
					m_ShouldUseDboAccountForAzure = keyExists;
				}
				return m_ShouldUseDboAccountForAzure.Value;
			}
			return true;
		}
	}

	internal SqlSession AdminSqlSession
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("258e479d-a5f2-47ea-95ad-e282866c9a47"), "11/28/2016", "Force Master access is done by server admin account") && ServiceInstance.SecureDBCredential != null && ServiceInstance.SecureDBCredential.Username != null)
			{
				SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(DatabaseConnectionString);
				safeSqlConnectionStringBuilder.UserID = ServiceInstance.SecureDBCredential.Username;
				safeSqlConnectionStringBuilder.Password = ServiceInstance.SecureDBCredential.Password;
				safeSqlConnectionStringBuilder.IntegratedSecurity = false;
				return new SqlSession(safeSqlConnectionStringBuilder.ToString());
			}
			return SqlSession;
		}
	}

	internal SqlSession ReadOnlyIntentSqlSession
	{
		get
		{
			SqlSession sqlSession = m_readOnlyIntentSqlSession;
			if (sqlSession == null)
			{
				sqlSession = (m_readOnlyIntentSqlSession = CreateSqlSessionForPartitionKey(PartitionKey, connectToUpgSnapshot: false, readOnlyIntent: true));
			}
			if (SPHttpThrottleSettings.IsKnownBackgroundProcess && UpdateUtilization(sqlSession) >= ThrottlingThreshold)
			{
				throw new TimeoutException();
			}
			return sqlSession;
		}
	}

	private string UserNameForConnection
	{
		get
		{
			if (ShouldUseDboAccount)
			{
				if (ShouldUseFarmLevelCredential)
				{
					if (m_AzureDBProvUsername != null)
					{
						return m_AzureDBProvUsername;
					}
					return base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username;
				}
				if (m_dboCredentialSettings != null)
				{
					return m_dboCredentialSettings.Username;
				}
				return null;
			}
			if (ShouldUseFarmLevelCredential)
			{
				return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
			}
			if (m_dbaccessCredentialSettings != null)
			{
				return m_dbaccessCredentialSettings.Username;
			}
			return null;
		}
	}

	private string PasswordForConnection
	{
		get
		{
			if (ShouldUseDboAccount)
			{
				if (ShouldUseFarmLevelCredential)
				{
					if (m_AzureDBProvPassword != null)
					{
						return m_AzureDBProvPassword;
					}
					return base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password;
				}
				if (m_dboCredentialSettings != null)
				{
					return m_dboCredentialSettings.Password;
				}
				return null;
			}
			if (ShouldUseFarmLevelCredential)
			{
				return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
			}
			if (m_dbaccessCredentialSettings != null)
			{
				return m_dbaccessCredentialSettings.Password;
			}
			return null;
		}
	}

	public string Username
	{
		get
		{
			return UserNameForConnection;
		}
		set
		{
			if (ShouldUseFarmLevelCredential)
			{
				m_AzureDBProvUsername = value;
			}
			else
			{
				DboSecureDBCredential.Username = value;
			}
		}
	}

	public string Password
	{
		get
		{
			return PasswordForConnection;
		}
		set
		{
			if (ShouldUseFarmLevelCredential)
			{
				m_AzureDBProvPassword = value;
			}
			else
			{
				DboSecureDBCredential.Password = value;
			}
		}
	}

	public string DBAccessUsername
	{
		get
		{
			if (ShouldUseFarmLevelCredential)
			{
				return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
			}
			if (m_dbaccessCredentialSettings != null)
			{
				return m_dbaccessCredentialSettings.Username;
			}
			return null;
		}
	}

	public string DBAccessPassword
	{
		get
		{
			if (ShouldUseFarmLevelCredential)
			{
				return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
			}
			if (m_dbaccessCredentialSettings != null)
			{
				return m_dbaccessCredentialSettings.Password;
			}
			return null;
		}
	}

	public bool Exists => GetExists(ConnectionString);

	internal SqlSession NonSnapshotSqlSession
	{
		get
		{
			SqlSession sqlSession = m_nonSnapshotSqlSession;
			if (sqlSession == null)
			{
				sqlSession = (m_nonSnapshotSqlSession = CreateSqlSession(connectToUpgSnapshot: false));
			}
			if (SPHttpThrottleSettings.IsKnownBackgroundProcess && UpdateUtilization(sqlSession) >= ThrottlingThreshold)
			{
				throw new TimeoutException();
			}
			return sqlSession;
		}
	}

	private SqlSession UpgSnapshotSqlSession
	{
		get
		{
			SqlSession sqlSession = m_upgSnapshotSqlSession;
			if (sqlSession == null)
			{
				sqlSession = (m_upgSnapshotSqlSession = CreateSqlSession(connectToUpgSnapshot: true));
			}
			return sqlSession;
		}
	}

	internal bool ConnectToUpgradeSnapshot
	{
		get
		{
			if (((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade && Status == SPObjectStatus.Upgrading && !UpgradeInThisProcess)
			{
				return !string.IsNullOrEmpty(UpgradeSnapshotName);
			}
			return false;
		}
	}

	internal SqlSession SqlSession
	{
		get
		{
			if (ConnectToUpgradeSnapshot)
			{
				return UpgSnapshotSqlSession;
			}
			return NonSnapshotSqlSession;
		}
	}

	internal virtual SqlPartitionKey PartitionKey => null;

	internal virtual bool SecurityOnOperationCheck => false;

	public SPDatabaseSnapshotCollection Snapshots
	{
		get
		{
			if (m_Snapshots == null)
			{
				SPDatabaseSnapshotCollection snapshots = new SPDatabaseSnapshotCollection(this);
				m_Snapshots = snapshots;
			}
			return m_Snapshots;
		}
	}

	internal SPSqlServerEngineEdition SqlEdition
	{
		get
		{
			if (m_SqlEdition == SPSqlServerEngineEdition.Unknown)
			{
				using SqlCommand sqlCommand = new SqlCommand("SELECT(SERVERPROPERTY('EngineEdition'))");
				sqlCommand.CommandType = CommandType.Text;
				using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				if (sqlDataReader.Read())
				{
					try
					{
						m_SqlEdition = (SPSqlServerEngineEdition)Enum.Parse(typeof(SPSqlServerEngineEdition), sqlDataReader.GetInt32(0).ToString(CultureInfo.InvariantCulture));
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(947351352u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to query for the SqlEdition of database {0}. The error contained the following message: {1}", Name, ex.Message);
						m_SqlEdition = SPSqlServerEngineEdition.Unknown;
					}
				}
			}
			return m_SqlEdition;
		}
	}

	public override bool NeedsUpgrade
	{
		get
		{
			RefreshObject();
			return base.NeedsUpgrade;
		}
	}

	internal SPVolatileCache<Guid, Version> VersionsCache
	{
		get
		{
			RefreshObject();
			if (m_VersionsCache == null)
			{
				SPVolatileCache<Guid, Version> value = new SPVolatileCache<Guid, Version>();
				Interlocked.CompareExchange(ref m_VersionsCache, value, null);
			}
			return m_VersionsCache;
		}
	}

	public Version BuildVersion => GetVersionForId(SPConstant.BuildVersionId, null);

	internal bool CachedIsReadOnly
	{
		get
		{
			if (!m_CachedIsReadOnly.HasValue)
			{
				m_CachedIsReadOnly = IsReadOnly;
			}
			return m_CachedIsReadOnly.Value;
		}
	}

	public virtual bool IsReadOnly
	{
		get
		{
			bool result = false;
			using (SqlCommand sqlCommand = new SqlCommand("  DECLARE @DatabaseReadOnly sql_variant\r\n    SET  @DatabaseReadOnly = DatabasePropertyEx(db_name(),'Updateability')\r\n    IF (@DatabaseReadOnly = N'READ_ONLY')\r\n    BEGIN  SELECT CAST(1 AS BIT)   END\r\n    ELSE\r\n    BEGIN  SELECT CAST(0 AS BIT)  END\r\n"))
			{
				sqlCommand.CommandType = CommandType.Text;
				try
				{
					using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
					if (sqlDataReader.Read())
					{
						result = sqlDataReader.GetBoolean(0);
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(943027252u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to verify that the database is read only for database {0}. The error contained the following message: {1}", Name, ex.Message);
				}
			}
			return result;
		}
	}

	public virtual bool IncludeInVssBackup => true;

	internal bool FileStreamFileGroupExists
	{
		get
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.AppendQuery("SELECT @count = COUNT(1) FROM sys.filegroups WHERE type = 'FD'");
			SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@count", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlSession.ExecuteNonQuery(sPSqlCommand);
			return (int)sPSqlCommand.Parameters["@count"].Value > 0;
		}
	}

	public bool MultiSubnetFailover
	{
		get
		{
			return m_MultiSubnetFailover;
		}
		set
		{
			m_MultiSubnetFailover = value;
			InvalidateConnectionString();
		}
	}

	internal SPSecureDBCredential DboSecureDBCredential
	{
		get
		{
			if (m_dboCredentialSettings == null)
			{
				string name;
				if (base.Parent is SPDatabaseServiceInstance)
				{
					string text = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(Server.Name));
					string text2 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(Name));
					name = text + ":DBOwner:" + text2;
				}
				else
				{
					name = Name + ":DBOwner";
				}
				bool isSqlAzure = m_IsSqlAzure;
				m_dboCredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(name, isSqlAzure, SPUtilityInternal.VKEY_FPSEFarmCredentials, this);
				ULS.SendTraceTag(3446272u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "creating DboSecureDBCredential [{0}], ParentId is [{1}]", m_dboCredentialSettings.Id, base.Id);
			}
			return m_dboCredentialSettings;
		}
	}

	internal SPSecureDBCredential DbaccessSecureDBCredential
	{
		get
		{
			if (m_dbaccessCredentialSettings == null)
			{
				string name;
				if (base.Parent is SPDatabaseServiceInstance)
				{
					string text = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(Server.Name));
					string text2 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(Name));
					name = text + ":DBAccess:" + text2;
				}
				else
				{
					name = Name + ":DBAccess";
				}
				bool isSqlAzure = m_IsSqlAzure;
				m_dbaccessCredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(name, isSqlAzure, SPUtilityInternal.VKEY_FPSECredentials, this);
				ULS.SendTraceTag(3446273u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "creating DboSecureDBCredential [{0}], ParentId is [{1}]", m_dboCredentialSettings.Id, base.Id);
			}
			return m_dbaccessCredentialSettings;
		}
	}

	private static int MaxRetryCountForDatabaseCreation => 4;

	internal virtual SPFeatureId SPDatabaseQosEventFeature => SPFeatureId.SPDatabase_Unknown;

	private static string SharePointDataPath
	{
		get
		{
			string text = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Microsoft\\SharePoint\\";
			ULS.SendTraceTag(3224856u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Using {0} for restore share", text);
			return text;
		}
	}

	internal bool AlwaysOnAG
	{
		get
		{
			return null != m_availabilityGroup;
		}
		set
		{
			if (value)
			{
				if (!EnsureAvailabilityGroup())
				{
					ULS.SendTraceTag(17052894u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Unable to set AlwaysOnAG for database {0}.", Name);
					throw new ArgumentException(SPResource.GetString("WrongValue", "AlwaysOnAG", "true"));
				}
			}
			else if (null == AvailabilityGroup)
			{
				ULS.SendTraceTag(17052895u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "AlwaysOnAG is already off for {0}. Do nothing.", Name);
			}
			else
			{
				ULS.SendTraceTag(17052896u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Remove {0} from availability group and deleting secondaries.", Name);
				AvailabilityGroup.RemoveDatabase(this, deleteSecondaries: true);
			}
		}
	}

	internal string AvailabilityGroupName
	{
		get
		{
			if (null == m_availabilityGroup)
			{
				return null;
			}
			return m_availabilityGroup.Name;
		}
		set
		{
			if (null != m_availabilityGroup)
			{
				string availabilityGroupName = AvailabilityGroupName;
				ULS.SendTraceTag(17052897u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Cannot set AvailabilityGroupName. It already has a value: {0}", availabilityGroupName);
				throw new NotSupportedException(SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", availabilityGroupName));
			}
			m_availabilityGroup = SPAvailabilityGroup.EnsureInFarm(value, base.Farm);
			m_availabilityGroup.EnsureConnectionString(this);
		}
	}

	public SPAvailabilityGroup AvailabilityGroup
	{
		get
		{
			return m_availabilityGroup;
		}
		set
		{
			m_availabilityGroup = value;
		}
	}

	public bool IsSqlAzure
	{
		get
		{
			if (m_IsSqlAzureSet)
			{
				return m_IsSqlAzure;
			}
			return SqlSession.IsSqlAzure;
		}
		set
		{
			SetIsSqlAzure(value);
		}
	}

	internal double Utilization
	{
		get
		{
			UpdateUtilization(SqlSession);
			return m_Utilization;
		}
		set
		{
			m_Utilization = value;
		}
	}

	internal static bool CurrentDatabaseIsBusy
	{
		get
		{
			using SPSite sPSite = SPControl.SPSiteFromContextNoCache();
			SPDatabase contentDatabase = sPSite.ContentDatabase;
			return contentDatabase.Utilization >= ThrottlingThreshold;
		}
	}

	internal virtual bool EnablePerformanceMonitoring => false;

	internal bool BlockFarmLevelCredential
	{
		get
		{
			return m_BlockFarmLevelCredential;
		}
		set
		{
			m_BlockFarmLevelCredential = value;
		}
	}

	internal bool ShouldUseFarmLevelCredential
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("e09da41d-3718-4161-9cdc-1d248be7cedf"), "1/23/2018", "ShouldNotUseFarmLevelDuringFarmJoin"))
			{
				if (BlockFarmLevelCredential)
				{
					return false;
				}
				if (m_IsSqlAzure && base.Farm != null)
				{
					return base.Farm.HasFarmLevelAzureCredentials;
				}
				return false;
			}
			if (m_IsSqlAzure && base.Farm != null)
			{
				return base.Farm.HasFarmLevelAzureCredentials;
			}
			return false;
		}
	}

	internal SPSqlBackupRestoreHelper SqlBackupRestoreHelper => m_SqlBackup;

	public string BackupLocation
	{
		get
		{
			if (!string.IsNullOrEmpty(m_BackupLocation))
			{
				return m_BackupLocation;
			}
			if (m_SqlBackup == null)
			{
				return null;
			}
			return m_SqlBackup.Location;
		}
		set
		{
			if (m_SqlBackup == null)
			{
				m_BackupLocation = value;
				return;
			}
			ULS.SendTraceTag(17052898u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Cannot set BackupLocation. It already has a value: {0}", BackupLocation);
			throw new NotSupportedException(SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", BackupLocation));
		}
	}

	public ulong DiskSizeRequired => GetSizeInMB() * 1024 * 1024;

	public TimeSpan? BackupTimeoutOverride
	{
		get
		{
			if (m_BackupOverrideTimeoutHasValue)
			{
				return m_BackupOverrideTimeout;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				m_BackupOverrideTimeoutHasValue = true;
				m_BackupOverrideTimeout = value.Value;
			}
			else
			{
				m_BackupOverrideTimeoutHasValue = false;
				m_BackupOverrideTimeout = default(TimeSpan);
			}
		}
	}

	public virtual bool CanSelectForBackup
	{
		get
		{
			return m_CanSelectForBackup;
		}
		set
		{
			m_CanSelectForBackup = value;
		}
	}

	public virtual bool CanSelectForRestore
	{
		get
		{
			return m_CanSelectForRestore;
		}
		set
		{
			m_CanSelectForRestore = value;
		}
	}

	public bool CanRenameOnRestore => true;

	public string SchemaVersionXml
	{
		get
		{
			if (m_schemaVersionXml == null)
			{
				SPManager instance = SPManager.Instance;
				List<Type> list = new List<Type>();
				List<Version> list2 = new List<Version>();
				List<Version> list3 = new List<Version>();
				instance.GetObjectSchemaVersions(this, list, list2, list3);
				StringBuilder stringBuilder = new StringBuilder("<SchemaVersions>");
				for (int i = 0; i < list.Count; i++)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<SchemaVersion Current=\"{0}\" Target=\"{1}\" Sequence=\"{2}\"/>", new object[3]
					{
						list2[i],
						list3[i],
						list[i]
					}));
				}
				stringBuilder.Append("</SchemaVersions>");
				m_schemaVersionXml = stringBuilder.ToString();
			}
			return m_schemaVersionXml;
		}
	}

	internal bool AllowDatabaseWithHigherSchemaVersion
	{
		get
		{
			bool result = false;
			if (ServiceInstance != null && ServiceInstance.Service != null)
			{
				SPDatabaseService sPDatabaseService = ServiceInstance.Service as SPDatabaseService;
				result = sPDatabaseService.AllowDatabaseWithHigherSchemaVersion;
			}
			return result;
		}
	}

	public bool ShouldSkipUpgradeForHigherSchemaVersion
	{
		get
		{
			if (!AllowDatabaseWithHigherSchemaVersion)
			{
				return false;
			}
			if (!m_onHigherSchemaVersion.HasValue)
			{
				bool value = true;
				try
				{
					SPManager instance = SPManager.Instance;
					List<Type> list = new List<Type>();
					List<Version> list2 = new List<Version>();
					List<Version> list3 = new List<Version>();
					instance.GetObjectSchemaVersions(this, list, list2, list3);
					for (int i = 0; i < list.Count; i++)
					{
						if (list2[i] < list3[i])
						{
							value = false;
							break;
						}
					}
				}
				catch
				{
				}
				finally
				{
					m_onHigherSchemaVersion = value;
				}
			}
			return m_onHigherSchemaVersion.Value;
		}
	}

	internal DateTime LastIndexDefragDateTimeUtc { get; set; }

	internal float FreeToUsedSpaceRatio { get; set; }

	void ISupportSnapshotUpgrade.CreateUpgradeSnapshot()
	{
		UpgradeInThisProcess = true;
		if (string.IsNullOrEmpty(UpgradeSnapshotName) && Snapshots.IsSnapshotSupported)
		{
			SPDatabaseSnapshot sPDatabaseSnapshot = Snapshots.CreateSnapshot();
			m_upgradeSnapshotName = sPDatabaseSnapshot.Name;
			InvalidateConnectionString();
			Update();
		}
	}

	void ISupportSnapshotUpgrade.DrainConnections()
	{
		if (IsSqlAzure)
		{
			throw new NotSupportedException();
		}
		try
		{
			SqlSession masterSession = ServiceInstance.GetMasterSession();
			using (SqlCommand sqlCommand = new SqlCommand(string.Format(CultureInfo.InvariantCulture, "alter database {0} set read_only, single_user with rollback immediate\r\n                            waitfor delay '00:00:20'\r\n                            alter database {0} set read_write, multi_user with rollback immediate", new object[1] { SqlSession.QuoteIdentifier(Name) })))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				masterSession.ExecuteNonQuery(sqlCommand);
			}
			InvalidateConnectionString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1442443u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to drain all existing connections to the database, {0}. The error contained the following message: {1}", Name, ex.Message);
			throw;
		}
	}

	void ISupportSnapshotUpgrade.CreateUpgradeSnapshotAndDrainConnections()
	{
		((ISupportSnapshotUpgrade)this).CreateUpgradeSnapshot();
		((ISupportSnapshotUpgrade)this).DrainConnections();
	}

	void ISupportSnapshotUpgrade.RevertFromUpgradeSnapshot()
	{
		if (!string.IsNullOrEmpty(UpgradeSnapshotName))
		{
			Snapshots[UpgradeSnapshotName]?.Restore(force: true);
			m_upgradeSnapshotName = string.Empty;
			InvalidateConnectionString();
			Update();
		}
	}

	void ISupportSnapshotUpgrade.DeleteUpgradeSnapshot()
	{
		if (string.IsNullOrEmpty(UpgradeSnapshotName))
		{
			return;
		}
		SPDatabaseSnapshot sPDatabaseSnapshot = Snapshots[UpgradeSnapshotName];
		if (sPDatabaseSnapshot != null)
		{
			try
			{
				sPDatabaseSnapshot.Delete(force: false);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1442444u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "A SqlException was thrown while deleting database snapshot with error message %s.", ex.Message);
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(1442445u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An SPException was thrown while deleting database snapshot with error message %s.", ex2.Message);
			}
		}
		m_upgradeSnapshotName = string.Empty;
		InvalidateConnectionString();
		Update();
	}

	private SPDatabaseServiceInstancePair GetServiceInstancePair()
	{
		return ServiceInstanceProvider.GetServiceInstances(Name, (SPDatabaseServiceInstance)base.Parent, GetPersistedFailoverServiceInstance());
	}

	private SPDatabaseServiceInstance GetPersistedFailoverServiceInstance()
	{
		SPDatabaseServiceInstance sPDatabaseServiceInstance = (SPDatabaseServiceInstance)base.Parent;
		if (m_FailoverServiceInstance != null && m_FailoverServiceInstance.Server.IsSqlAzure != sPDatabaseServiceInstance.Server.IsSqlAzure)
		{
			ULS.SendTraceTag(22889990u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The current FailoverServiceInstance {0} IsSqlAzure: {1} And new Parent {2} IsSqlAzure: {3}. We are going to remove the failoverService instance", m_FailoverServiceInstance.Server.Name, m_FailoverServiceInstance.Server.IsSqlAzure, sPDatabaseServiceInstance.Server.Name, sPDatabaseServiceInstance.Server.IsSqlAzure);
			return null;
		}
		return m_FailoverServiceInstance;
	}

	internal void UpdateDataSource(string dataSource)
	{
		int num = dataSource.IndexOf(',');
		string text;
		if (num < 0)
		{
			ULS.SendTraceTag(17052876u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "No port in DataSource {0}. Should be fine", dataSource);
			text = dataSource;
		}
		else
		{
			text = dataSource.Substring(0, num);
			ULS.SendTraceTag(17052877u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found port character in {0}. Using {1} instead", dataSource, text);
		}
		ChangeDatabaseInstance(text);
		if (num < 0)
		{
			ULS.SendTraceTag(17052878u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Standard DataSource format {0} processed. No additional work needed", dataSource);
			return;
		}
		if (m_nonSnapshotConnectionString != null)
		{
			string text2 = m_nonSnapshotConnectionString.ToString();
			m_nonSnapshotConnectionString.DataSource = dataSource;
			ULS.SendTraceTag(17052879u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Updating NonSnapshotConnectionString from {0} to {1}", text2, m_nonSnapshotConnectionString.ToString());
		}
		if (m_upgSnapshotConnectionString != null)
		{
			string text2 = m_upgSnapshotConnectionString.ToString();
			m_upgSnapshotConnectionString.DataSource = dataSource;
			ULS.SendTraceTag(17052880u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Updating UpgradeSnapshotConnectionString from {0} to {1}", text2, m_upgSnapshotConnectionString.ToString());
		}
		InvalidateSqlSession();
	}

	private SafeSqlConnectionStringBuilder GenerateConnectionStringFromComponents(bool upgradeSnapshotConnection, bool readOnlyIntent)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(Server.Name, ServiceInstance.Name);
		if (FailoverServiceInstance != null)
		{
			sqlConnectionStringBuilder.FailoverPartner = SPSqlConnectionString.GetNormalizedDataSource(FailoverServer.Name, FailoverServiceInstance.Name);
		}
		if (upgradeSnapshotConnection)
		{
			sqlConnectionStringBuilder.InitialCatalog = UpgradeSnapshotName;
		}
		else
		{
			sqlConnectionStringBuilder.InitialCatalog = Name;
		}
		sqlConnectionStringBuilder.Enlist = false;
		SPDatabaseService sPDatabaseService = ServiceInstance.Service as SPDatabaseService;
		sqlConnectionStringBuilder.ConnectTimeout = sPDatabaseService.ConnectionTimeout;
		sqlConnectionStringBuilder.Pooling = sPDatabaseService.UsePooling;
		sqlConnectionStringBuilder.MaxPoolSize = sPDatabaseService.MaximumPoolSize;
		sqlConnectionStringBuilder.MinPoolSize = sPDatabaseService.MinimumPoolSize;
		sqlConnectionStringBuilder.PacketSize = sPDatabaseService.PacketSize;
		if (string.IsNullOrEmpty(Username))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = UserNameForConnection;
			if (string.IsNullOrEmpty(PasswordForConnection))
			{
				throw new InvalidOperationException("Empty password should not be used in SQL Authentication connection.");
			}
			sqlConnectionStringBuilder.Password = PasswordForConnection;
		}
		if (MultiSubnetFailover)
		{
			sqlConnectionStringBuilder.MultiSubnetFailover = true;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "SharePoint[{0}][{1}][{2}]", new object[3]
		{
			Process.GetCurrentProcess().ProcessName,
			AppDomain.CurrentDomain.Id,
			sqlConnectionStringBuilder.InitialCatalog
		});
		if (text.Length > 128)
		{
			text = text.Substring(0, 128);
		}
		sqlConnectionStringBuilder.ApplicationName = text;
		string text2 = "14790f28-8ffe-47a3-8693-e1685fb6a865";
		try
		{
			if (SPThreadContext.Items[text2] == null)
			{
				SPThreadContext.Items[text2] = text2;
				SPDatabase sPDatabase = this;
				if (!(this is SPConfigurationDatabase) && base.Farm != null && base.Farm.ConfigurationDatabase != null)
				{
					sPDatabase = base.Farm.ConfigurationDatabase.GetObject(base.Id, checkInMemoryCache: true, checkFileSystemCache: true, checkDatabase: false) as SPDatabase;
				}
				bool flag = false;
				if (sPDatabase != null && !object.ReferenceEquals(sPDatabase, this))
				{
					flag = true;
				}
				ULS.SendTraceTag(9201692u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Generated {0} connection string for {1}[{2}][{3}] with persisted object version [{4}]: Datasource = [{5}], FailoverPartner = [{6}]", upgradeSnapshotConnection ? "upgrade snapshot" : "nonsnapshot", flag ? "potentially stale " : " ", ToString(), base.Id, base.Version, sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.FailoverPartner);
			}
		}
		catch
		{
		}
		finally
		{
			SPThreadContext.Items[text2] = null;
		}
		return new SafeSqlConnectionStringBuilder(sqlConnectionStringBuilder, copy: false);
	}

	[Obsolete("This property has no effect.  Remove all overrides.")]
	protected virtual bool PreventConnectionDuringUpgrade()
	{
		return false;
	}

	private void RefreshObject()
	{
		if (base.WasCreated)
		{
			long retval = SPConstants.InvalidRowVersion;
			s_DbVersionCache.TryGetValue(base.Id, out retval);
			if (m_cachedDbPersistObjectVersion != retval)
			{
				ULS.SendTraceTag(3465750u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "database {0} updated, needsRefresh", Name);
				m_cachedDbPersistObjectVersion = retval;
				m_VersionsCache = null;
				InvalidateCompatibility();
			}
		}
	}

	public bool IsEmpty()
	{
		return IsEmpty(SqlSession);
	}

	internal static bool IsEmpty(SqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand("SELECT count(*) from sysobjects where type='P' and category = 0; SELECT count(*) from sysobjects WHERE type = 'U' and name not like N'dtproperties'");
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		sqlDataReader.Read();
		int @int = sqlDataReader.GetInt32(0);
		sqlDataReader.NextResult();
		sqlDataReader.Read();
		int int2 = sqlDataReader.GetInt32(0);
		if (@int == 0 && int2 == 0)
		{
			return true;
		}
		return false;
	}

	public SPDatabase()
	{
		m_CanSelectForBackup = true;
		m_CanSelectForRestore = true;
	}

	public SPDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
		for (int i = 0; i < reservedChars.Length; i++)
		{
			if (-1 != name.IndexOf(reservedChars[i]))
			{
				throw new SPException(SPResource.GetString("InvalidDatabaseName", name));
			}
		}
		m_CanSelectForBackup = true;
		m_CanSelectForRestore = true;
	}

	public SPDatabase(SPDatabaseParameters parameters)
		: this(parameters?.Database, parameters?.EnsureServiceInstance())
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (!string.IsNullOrEmpty(parameters.Username))
		{
			Username = parameters.Username;
			Password = parameters.Password;
		}
		m_DatabaseParameters = parameters;
	}

	public override void Upgrade(bool recursively)
	{
		bool flag = (base.UpgradeManager.Session.OperationFlags & SPUpgradeOperationFlags.UseSnapshot) == SPUpgradeOperationFlags.UseSnapshot;
		try
		{
			UpgradeInThisProcess = true;
			if (flag && (object)this != null && ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade)
			{
				((ISupportSnapshotUpgrade)this).CreateUpgradeSnapshotAndDrainConnections();
			}
			base.Upgrade(recursively);
		}
		catch
		{
			if (flag && (object)this != null && ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade)
			{
				((ISupportSnapshotUpgrade)this).RevertFromUpgradeSnapshot();
			}
			throw;
		}
		finally
		{
			if (flag && (object)this != null && ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade)
			{
				((ISupportSnapshotUpgrade)this).DeleteUpgradeSnapshot();
			}
			UpgradeInThisProcess = false;
		}
	}

	internal virtual bool UsesLoggedSqlSession()
	{
		return false;
	}

	internal virtual uint GetAccessLogTag()
	{
		return 0u;
	}

	internal virtual Microsoft.SharePoint.Diagnostics.PCID GetAccessPerfCounter()
	{
		throw new NotSupportedException("All DBs does not support Access Perf. Counters");
	}

	internal SqlSession CreateSqlSession(bool connectToUpgSnapshot)
	{
		return CreateSqlSessionForPartitionKey(PartitionKey, connectToUpgSnapshot, readOnlyIntent: false);
	}

	internal SqlSession CreateSqlSessionForPartitionKey(SqlPartitionKey pkey)
	{
		return CreateSqlSessionForPartitionKey(pkey, ConnectToUpgradeSnapshot, readOnlyIntent: false);
	}

	internal SqlSession CreateSqlSessionForPartitionKey(SqlPartitionKey pkey, bool connectToUpgSnapshot, bool readOnlyIntent)
	{
		int minCmdTimeout = 300;
		SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = (connectToUpgSnapshot ? UpgradeSnapshotConnectionString : ((!readOnlyIntent) ? NonSnapshotConnectionString : ReadOnlyIntentConnectionString));
		if (!(this is SPConfigurationDatabase))
		{
			minCmdTimeout = (ServiceInstance.Service as SPDatabaseService).CommandTimeout;
		}
		if (UsesLoggedSqlSession())
		{
			SqlSession sqlSession = new UsageLoggedSqlSession(Name, GetAccessPerfCounter(), GetAccessLogTag(), safeSqlConnectionStringBuilder, SqlSessionIdentity.Process, minCmdTimeout, bindReqGuid: true, (!m_IsSqlAzureSet) ? ((bool?)null) : new bool?(m_IsSqlAzure), pkey);
			SetIsSqlAzure(sqlSession.IsSqlAzure);
			sqlSession.SecurityOnOperationCheck = SecurityOnOperationCheck;
			return sqlSession;
		}
		if (!m_IsSqlAzureSet)
		{
			SqlSession sqlSession2 = new SqlSession(safeSqlConnectionStringBuilder, SqlSessionIdentity.Process, minCmdTimeout, bindReqGuid: true, null, SPDatabaseQosEventFeature, pkey);
			SetIsSqlAzure(sqlSession2.IsSqlAzure);
			sqlSession2.SecurityOnOperationCheck = SecurityOnOperationCheck;
			return sqlSession2;
		}
		SqlSession sqlSession3 = new SqlSession(safeSqlConnectionStringBuilder, SqlSessionIdentity.Process, minCmdTimeout, bindReqGuid: true, m_IsSqlAzure, SPDatabaseQosEventFeature, pkey);
		sqlSession3.SecurityOnOperationCheck = SecurityOnOperationCheck;
		return sqlSession3;
	}

	internal PersistentSqlSession CreatePersistentSqlSession()
	{
		return CreatePersistentSessionForPartitionKey(PartitionKey, readOnlyIntent: false);
	}

	internal PersistentSqlSession CreatePersistentSqlSession(bool readOnlyIntent)
	{
		return CreatePersistentSessionForPartitionKey(PartitionKey, readOnlyIntent);
	}

	internal PersistentSqlSession CreatePersistentSessionForPartitionKey(SqlPartitionKey pkey, bool readOnlyIntent)
	{
		int minCmdTimeout = 300;
		if (!(this is SPConfigurationDatabase))
		{
			minCmdTimeout = (ServiceInstance.Service as SPDatabaseService).CommandTimeout;
		}
		if (!m_IsSqlAzureSet)
		{
			SetIsSqlAzure(SqlSession.IsSqlAzure);
		}
		if (readOnlyIntent)
		{
			return new PersistentSqlSession(ReadOnlyIntentConnectionString.ToString(), SqlSessionIdentity.Process, minCmdTimeout, bindReqGuid: true, m_IsSqlAzure, pkey);
		}
		return new PersistentSqlSession(ConnectionString.ToString(), SqlSessionIdentity.Process, minCmdTimeout, bindReqGuid: true, m_IsSqlAzure, pkey);
	}

	internal TransactionalSqlSession CreateTransactionalSession()
	{
		return CreateTransactionalSessionForPartitionKey(PartitionKey, readOnlyIntent: false);
	}

	internal TransactionalSqlSession CreateTransactionalSessionForPartitionKey(SqlPartitionKey pkey, bool readOnlyIntent)
	{
		return new TransactionalSqlSession(readOnlyIntent ? ReadOnlyIntentConnectionString.ToString() : ConnectionString.ToString(), pkey);
	}

	protected Version GetVersionForId(Guid id, Version defaultVersion)
	{
		return SPDatabaseSequence.GetVersion(this, id, defaultVersion, SqlSession, null);
	}

	public void AddFailoverServiceInstance(string failoverServerInstance)
	{
		if (string.IsNullOrEmpty(failoverServerInstance))
		{
			FailoverServiceInstance = null;
		}
		else
		{
			FailoverServiceInstance = EnsureServerandServiceInstance(failoverServerInstance, ServiceInstance.SecureDBCredential.Username, ServiceInstance.SecureDBCredential.Password, bSetDB: false);
		}
	}

	internal static SPConfigurationDatabase GetSPConfigurationDatabaseOrThrow()
	{
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		if (null == local)
		{
			string text = "GetSPConfigurationDatabaseOrThrow: Unable to find the local configuration database";
			ULS.SendTraceTag(41564162u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
		return local;
	}

	public void AddFailoverServiceInstance(string failoverServerInstance, bool isSqlAzure, bool ensurePermissions)
	{
		if (string.IsNullOrEmpty(failoverServerInstance))
		{
			FailoverServiceInstance = null;
		}
		else
		{
			FailoverServiceInstance = EnsureServerandServiceInstance(failoverServerInstance, ServiceInstance.SecureDBCredential.Username, ServiceInstance.SecureDBCredential.Password, bSetDB: false, isSqlAzure, ensurePermissions);
		}
	}

	public void ChangeDatabaseInstance(string databaseServiceInstance)
	{
		if (string.IsNullOrEmpty(databaseServiceInstance))
		{
			ULS.SendTraceTag(669642u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", "The newParent parameter given to ReParent() is null");
			throw new ArgumentNullException("databaseServiceInstance");
		}
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			ULS.SendTraceTag(9192289u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", "Unable to connect to the server farm");
			throw new InvalidOperationException();
		}
		bool flag = SqlSession.DataSourceLooksLikeAzure(databaseServiceInstance);
		string text = null;
		string text2 = null;
		if (flag && local.HasFarmLevelAzureCredentials)
		{
			text = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username;
			text2 = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Password;
		}
		else
		{
			text = ServiceInstance.SecureDBCredential.Username;
			text2 = ServiceInstance.SecureDBCredential.Password;
		}
		SPDatabaseServiceInstance newParent = EnsureServerandServiceInstance(databaseServiceInstance, text, text2, bSetDB: false);
		ChangeDatabaseInstance(newParent);
	}

	public void ChangeDatabaseInstance(SPDatabaseServiceInstance newParent)
	{
		bool flag = SPKillSwitch.IsActivated(new Guid("73644e20-26e8-412b-bda3-981acef166f8"), "1/18/2017", "Force adding the farm account and web app on service instance change");
		if (null == newParent)
		{
			ULS.SendTraceTag(930362932u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", "The newParent parameter given to ReParent() is null");
			throw new ArgumentNullException("newParent");
		}
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			ULS.SendTraceTag(930362933u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", "Unable to connect to the server farm");
			throw new InvalidOperationException();
		}
		SPConfigurationDatabase local2 = SPConfigurationDatabase.Local;
		if (null == local2)
		{
			ULS.SendTraceTag(930362934u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", "Unable to connect to the configuration database");
			throw new InvalidOperationException();
		}
		SPServer server = newParent.Server;
		if (server == null)
		{
			ULS.SendTraceTag(930362935u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", "The database services parent SPServer is null");
			throw new InvalidOperationException(SPResource.GetString("NullServerErrorMessage"));
		}
		local.Servers.Ensure(server);
		server.ServiceInstances.Ensure(newParent);
		if (!flag)
		{
			IsSqlAzure = newParent.Server.IsSqlAzure;
			if (FailoverServiceInstance != null && FailoverServiceInstance.Server.IsSqlAzure != newParent.Server.IsSqlAzure)
			{
				ULS.SendTraceTag(21304336u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The current FailoverServiceInstance {0} IsSqlAzure: {1} And new Parent {2} IsSqlAzure: {3}. We are going to remove the failoverService instance", FailoverServiceInstance.Server.Name, FailoverServiceInstance.Server.IsSqlAzure, newParent.Server.Name, newParent.Server.IsSqlAzure);
				FailoverServiceInstance = null;
			}
		}
		base.ParentId = newParent.Id;
		SPRestore.UpdatePersistedObjectParentId(local, this);
		InvalidateConnectionString();
		local2.RefreshCache();
		if (!SPKillSwitch.IsActivated(s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch, "2016/06/06", "traceConnectionStringOnServerChange"))
		{
			try
			{
				SPDatabase sPDatabase = (SPDatabase)local2.GetObject(base.Id);
				if (sPDatabase != null)
				{
					sPDatabase.GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: false);
				}
				else
				{
					ULS.SendTraceTag(19198086u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "SPDatabase.ChangeDatabaseInstance: Failed to refresh [{0}] [{1}] after UpdatePersistedObjectParentId.", ToString(), base.Id);
					GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: false);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19198087u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.ChangeDatabaseInstance: Encountered exception when logging [{0}] [{1}] after UpdatePersistedObjectParentId: {2}", ToString(), base.Id, ex);
			}
		}
		SPConfigurationDatabase sPConfigurationDatabase = this as SPConfigurationDatabase;
		if (null != sPConfigurationDatabase)
		{
			ULS.SendTraceTag(17052881u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ChangeDatabaseInstance called on config DB. Ensuring valid connection string in registry.");
			sPConfigurationDatabase.EnsureRegistryConnectionStringMatchesObjectModel();
		}
		if (flag)
		{
			return;
		}
		SPDatabase sPDatabase2 = (SPDatabase)local2.GetObject(base.Id);
		if (!newParent.Server.IsSqlAzure)
		{
			return;
		}
		ULS.SendTraceTag(20979843u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "We are forcing the Farm account permissions on database because this could be a move to Azure");
		FarmAccountTakeOwnership(sPDatabase2);
		SPContentDatabase contentDatabase = sPDatabase2 as SPContentDatabase;
		if (!(contentDatabase != null) || !(contentDatabase.WebApplication != null))
		{
			return;
		}
		ULS.SendTraceTag(20979844u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "We are forcing the Web application account permissions on database because this could be a move to Azure");
		WebApplicationTakeOwnership(contentDatabase.WebApplication, contentDatabase);
		contentDatabase.LogRestoreEvent();
		if (!SPKillSwitch.IsActivated(new Guid("145d74de-f182-4cf6-bfa3-c2d4f13da6b1"), "2/14/2017", "Making it so database extensions have proper permissions."))
		{
			contentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PostDatabaseMount(contentDatabase);
			}, noThrow: true);
		}
	}

	internal static void FarmAccountTakeOwnership(SPDatabase database)
	{
		if (!(database != null))
		{
			return;
		}
		if (string.IsNullOrEmpty(database.Username))
		{
			SecurityIdentifier adminAppPoolSID = GetAdminAppPoolSID(database);
			try
			{
				database.GrantAccess(adminAppPoolSID, "db_owner");
				return;
			}
			catch (Exception ex)
			{
				SPTimerService timerService = database.Farm.TimerService;
				string text = string.Empty;
				if (timerService != null)
				{
					SPProcessIdentity processIdentity = database.Farm.TimerService.ProcessIdentity;
					text = processIdentity.ToString();
				}
				ULS.SendTraceTag(1680896609u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant {0} ownership of the {1} database.  This may be expected if the caller does not have permisssion to add these users to the db_owner group in the database or if the database is read-only.  To ensure that SharePoint functions correctly, manually add the accounts specified above to the db_owner group of the database before performing this operation.  The following information was provided with this error: {3}", text, database.Name, ex.Message);
				return;
			}
		}
		if (database.IsSqlAzure && database.Farm.AzureDBCredSettings != null && database.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings != null)
		{
			SecureString securePassword = SPSecureString.FromString(database.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password);
			database.AddLogon(database.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username, securePassword, "db_owner");
		}
	}

	internal static SecurityIdentifier GetAdminAppPoolSID(SPDatabase database)
	{
		SPProcessIdentity processIdentity = database.Farm.TimerService.ProcessIdentity;
		bool isMachineAccount;
		return processIdentity.GetMachineRelativeSecurityIdentifier(database.ServiceInstance.Server, out isMachineAccount);
	}

	public void GrantOwnerAccessToDatabaseAccount()
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		FarmAccountTakeOwnership(this);
	}

	internal static void WebApplicationTakeOwnership(SPWebApplication webApp, SPDatabase database)
	{
		if (!(database != null))
		{
			return;
		}
		if (string.IsNullOrEmpty(database.Username))
		{
			try
			{
				if (webApp != null)
				{
					bool isMachineAccount;
					SecurityIdentifier machineRelativeSecurityIdentifier = webApp.ApplicationPool.GetMachineRelativeSecurityIdentifier(database.ServiceInstance.Server, out isMachineAccount);
					database.GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680896610u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant {0} ownership of the {1} database.  This may be expected if the caller does not have permisssion to add these users to the db_owner group in the database or if the database is read-only.  To ensure that SharePoint functions correctly, manually add the accounts specified above to the db_owner group of the database before performing this operation.  The following information was provided with this error: {3}", webApp.ApplicationPool.Username, database.Name, ex.Message);
				return;
			}
		}
		if (database.IsSqlAzure && database.Farm.AzureDBCredSettings != null && database.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings != null)
		{
			SecureString securePassword = SPSecureString.FromString(database.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password);
			database.AddLogon(database.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username, securePassword, "SPDataAccess");
		}
	}

	internal void AddUserToShellAccessRole(string user)
	{
		if (!ExistsRole(SPConstants.ShellAccessRole))
		{
			AddRole(SPConstants.ShellAccessRole);
			if (ExistsRole("SPDataAccess"))
			{
				GrantRolePermissions("SPDataAccess", SPConstants.ShellAccessRole);
			}
			else
			{
				GrantRolePermissions("db_owner", SPConstants.ShellAccessRole);
			}
		}
		try
		{
			GrantAccess(user, SPConstants.ShellAccessRole);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718514994u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant {0} Shell_Access of the {1} database.  This may be expected if the caller does not have permisssion to add these users to the Shell_Access Role in the database or if the database is read-only.  To ensure that PowerShell functions correctly, manually add the accounts specified above to the Shell_Access_Role of the database before performing this operation.  The following information was provided with this error: {3}", user, Name, ex.Message);
			throw;
		}
	}

	internal void AddUserToShellAccessRole(string user, bool sync)
	{
		AddUserToShellAccessRole(user);
		if (sync)
		{
			SPConfigurationDatabase configurationDatabase = SPFarm.Local.ConfigurationDatabase;
			if (configurationDatabase != null)
			{
				configurationDatabase.AddUserToShellAccessRole(user);
			}
			SyncShellAccessRoleToAdminContent(user);
		}
		SPServer.AddMemberToLocalAdministrationWorkerProcessGroup(user);
		if (SPFarm.Local.TimerService != null && SPFarm.Local.TimerService.Instances.Count > 1)
		{
			string[] loginsToAdd = new string[1] { user };
			SPUpdateWorkerProcessGroup sPUpdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(SPFarm.Local.TimerService, loginsToAdd, null);
			sPUpdateWorkerProcessGroup.Update();
		}
	}

	internal void SyncShellAccessRoleToAdminContent(string user)
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		bool flag = false;
		foreach (SPContentDatabase contentDatabase in local.ContentDatabases)
		{
			try
			{
				contentDatabase.AddUserToShellAccessRole(user);
			}
			catch (Exception)
			{
				flag = true;
			}
		}
		if (flag)
		{
			Exception ex2 = new SPException(SPResource.GetString("SyncAdminContentFailed", user));
			ULS.SendTraceTag(1731290742u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, ex2.Message);
			throw ex2;
		}
	}

	internal void RemoveUserFromShellAccessRole(string user)
	{
		if (ExistsRole(SPConstants.ShellAccessRole) && IsRoleMember(user, SPConstants.ShellAccessRole))
		{
			try
			{
				DropRoleMember(user, SPConstants.ShellAccessRole);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718514995u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to remove {0} from Shell_Access_Role of the {1} database.  This may be expected if the caller does not have permisssion to remove these users to the Shell_Access Role in the database or if the database is read-only.  The following information was provided with this error: {3}", user, Name, ex.Message);
				throw;
			}
		}
	}

	public static void CreateFromFilePath(string strDatabaseServer, string strDatabaseName, string strDatabaseUserName, SecureString strDatabasePassword, string strPrebakedPath, bool fCreateNewShare)
	{
		ULS.SendTraceTag(3019084u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating database {0} on {1} from {2}", strDatabaseName, strDatabaseServer, strPrebakedPath);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.DataSource = strDatabaseServer;
		if (string.IsNullOrEmpty(strDatabaseUserName))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = strDatabaseUserName;
			sqlConnectionStringBuilder.Password = ((strDatabasePassword == null) ? string.Empty : SPSecureString.ToString(strDatabasePassword));
		}
		ULS.SendTraceTag(3224845u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Finished building connection string");
		CreateFromFilePath(sqlConnectionStringBuilder, strDatabaseName, strPrebakedPath, fCreateNewShare, null);
	}

	internal static void CreateFromFilePath(SqlConnectionStringBuilder connBuilder, string strDatabaseName, string strPrebakedPath, bool fCreateNewShare, string strPostRestoreAction)
	{
		string dataSource = connBuilder.DataSource;
		ULS.SendTraceTag(3224846u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating database {0} on {1} from {2}", strDatabaseName, dataSource, strPrebakedPath);
		if (string.Compare(connBuilder.InitialCatalog, "master", StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(3224847u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Connection string using {0}. Replacing with master.", connBuilder.InitialCatalog);
			connBuilder = new SqlConnectionStringBuilder(connBuilder.ToString());
			connBuilder.InitialCatalog = "master";
		}
		SqlSession sqlSession = new SqlSession(connBuilder.ToString());
		if (fCreateNewShare)
		{
			strPrebakedPath = CreateRestoreShare(sqlSession, strPrebakedPath, connBuilder.IntegratedSecurity);
			ULS.SendTraceTag(3224848u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Data on new file share at {0}", strPrebakedPath);
		}
		ULS.SendTraceTag(3224849u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Preparing to build restore command...");
		RestoreData restoreData = GetRestoreData(sqlSession, strPrebakedPath, strDatabaseName);
		string renameText = GetRenameText(restoreData, strDatabaseName);
		strPostRestoreAction = GetFixLogicalNameText(restoreData, strDatabaseName) + strPostRestoreAction;
		ULS.SendTraceTag(3224850u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Building restore command with raw post-restore action. Leaving it to caller to lock database if necessary.");
		using (SqlCommand sqlCommand = SPSqlRestoreHelper.BuildCommandBasic(strPrebakedPath, strDatabaseName, renameText, strPostRestoreAction))
		{
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.Text;
			ULS.SendTraceTag(3224851u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Executing SQL to create database {0} from {1}: {2}", strDatabaseName, strPrebakedPath, sqlCommand.CommandText);
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(3224852u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} should now be ready.", strDatabaseName);
	}

	private static string CreateRestoreShare(SqlSession sess, string sourceFile, bool IntegratedSecurity)
	{
		string text = SharePointDataPath + "SharePointDatabaseCreation";
		ULS.SendTraceTag(3224853u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Ensuring directory and permissions at {0}", text);
		SPServer.CreateDirectory(text, SPAclGroupAccessLevel.None);
		GrantSQLAccess(sess, text);
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (!directoryInfo.Exists)
		{
			SPServer.CreateDirectory(text, SPAclGroupAccessLevel.None);
		}
		EnsureDefaultShareAccess(text);
		if (IntegratedSecurity)
		{
			GrantSQLAccess(sess, text);
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo("\\\\" + Environment.MachineName + "\\SharePointDatabaseCreation");
		if (!directoryInfo2.Exists)
		{
			ULS.SendTraceTag(3224854u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating share {0} for SQL restore files at {1}", "SharePointDatabaseCreation", text);
			string sddl = SPNetApi32.CreateShareSecurityDescriptor(null, null, new string[1] { "Everyone" });
			SPNetApi32.CreateFileShareWithSecurity("SharePointDatabaseCreation", null, text, sddl);
		}
		FileInfo fileInfo = new FileInfo(sourceFile);
		string name = fileInfo.Name;
		FileInfo fileInfo2 = new FileInfo(text + "\\" + name);
		if (!fileInfo2.Exists || fileInfo.CreationTime != fileInfo2.CreationTime)
		{
			ULS.SendTraceTag(3224855u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Copying source database file {0} to {1}", fileInfo.FullName, fileInfo2.FullName);
			SPServer.CopyFile(fileInfo, fileInfo2.FullName, overwrite: true);
		}
		return directoryInfo2.FullName + "\\" + name;
	}

	private static string EnsureDefaultShareAccess(string path)
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		string name = current.Name;
		ULS.SendTraceTag(3461394u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Current account {0} needs access to continue processing...", name);
		GrantSharePathAccess(name, path, localMachine: true);
		DirectoryInfo fi = new DirectoryInfo(path);
		ULS.SendTraceTag(3461395u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Appending basic ACL to {0}...", path);
		SPProvisioningAssistant.ResetAcl(fi, SPAclGroupAccessLevel.None, append: true);
		return name;
	}

	private static string GrantSQLAccess(SqlSession sess, string path)
	{
		string text = null;
		text = GetSQLServiceAccount(sess);
		ULS.SendTraceTag(3224857u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL service account {0} should have access to the restore share...", text);
		SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(sess.ConnectionString);
		string text2 = safeSqlConnectionStringBuilder.DataSource;
		string machineName = Environment.MachineName;
		ULS.SendTraceTag(4011779u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Comparing data source {0} and machine name {1}", text2, machineName);
		int num = text2.IndexOf('\\');
		if (0 < num)
		{
			text2 = text2.Substring(0, num);
			ULS.SendTraceTag(4011780u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Instance is on machine {0}", text2);
		}
		bool localMachine = false;
		if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text2, machineName))
		{
			ULS.SendTraceTag(3461396u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL data source {0} from local machine. Allow local test access.", text2);
			localMachine = true;
		}
		GrantSharePathAccess(text, path, localMachine);
		string machineAccount = SPServer.GetMachineAccount(text2);
		ULS.SendTraceTag(4011781u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting access to SQL machine account {0}", machineAccount);
		GrantSharePathAccess(machineAccount, path, localMachine);
		return text;
	}

	private static bool GrantSharePathAccess(string account, string path, bool localMachine)
	{
		TriState triState = TriState.NA;
		if (TriState.NA == triState && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(account, "LocalSystem"))
		{
			ULS.SendTraceTag(3461397u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Default ACL should already have LocalSystem. Not granting share permissions and continue.");
			triState = TriState.False;
		}
		if (TriState.NA == triState && (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(account, "NT AUTHORITY\\NETWORKSERVICE") || Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(account, "NT AUTHORITY\\LocalService")))
		{
			if (localMachine)
			{
				ULS.SendTraceTag(3461398u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Accessing share with a local non-user account {0}. Allowing it for testing.", account);
			}
			else
			{
				ULS.SendTraceTag(3408160u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Accessing share remotely with a non-user account {0}. Not granting share permissions and continue.", account);
				triState = TriState.False;
			}
		}
		if (TriState.NA == triState)
		{
			DirectoryInfo di = new DirectoryInfo(path);
			NTAccount nTAccount = new NTAccount(account);
			SecurityIdentifier si = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			ULS.SendTraceTag(3408161u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting account {0} access to {1}", account, path);
			SPServer.GivePermissions(di, si, FileSystemRights.FullControl, blockParent: true);
			triState = TriState.True;
		}
		return TriState.True == triState;
	}

	private static string GetSQLServiceAccount(SqlSession sess)
	{
		ULS.SendTraceTag(3224859u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Querying SQL for service account: {0}", "SELECT service_account FROM sys.dm_server_services WHERE servicename NOT LIKE '%Agent%' AND servicename NOT LIKE '%Full-text%'");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand("SELECT service_account FROM sys.dm_server_services WHERE servicename NOT LIKE '%Agent%' AND servicename NOT LIKE '%Full-text%'"))
		{
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = sess.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				try
				{
					result = sqlDataReader.GetString(0);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(3224860u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to query for the SQL service account. The error contained the following message: {0}", ex.Message);
					throw;
				}
			}
		}
		return result;
	}

	private static string GetRenameText(RestoreData info, string databaseName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		databaseName = SqlSession.QuoteString(databaseName);
		stringBuilder.AppendFormat(", MOVE '{0}' TO '{1}\\{2}.mdf'", info.DataName, info.MdfPath, databaseName);
		stringBuilder.AppendFormat(", MOVE '{0}' TO '{1}\\{2}_log.ldf'", info.LogName, info.LdfPath, databaseName);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(3291163u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Restore will use the following file paths: {0}", text);
		return text;
	}

	private static string GetFixLogicalNameText(RestoreData info, string databaseName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = SqlSession.QuoteIdentifier(databaseName);
		string format = "\nALTER DATABASE {0} MODIFY FILE (NAME={1}, NEWNAME={2})\n";
		stringBuilder.AppendFormat(format, text, SqlSession.QuoteIdentifier(info.DataName), text);
		stringBuilder.AppendFormat(format, text, SqlSession.QuoteIdentifier(info.LogName), SqlSession.QuoteIdentifier(databaseName + "_log"));
		string text2 = stringBuilder.ToString();
		ULS.SendTraceTag(3291164u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "We'll use the following to fix logcial names: {0}", text2);
		return text2;
	}

	private static RestoreData GetRestoreData(SqlSession sess, string location, string databaseName)
	{
		RestoreData restoreData = new RestoreData();
		StringBuilder stringBuilder = new StringBuilder();
		using SqlCommand sqlCommand = new SqlCommand();
		AddQueryGetLogicalNames(stringBuilder, sqlCommand, location, databaseName);
		AddQueryGetDataDir(stringBuilder);
		sqlCommand.CommandText = stringBuilder.ToString();
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.Text;
		ULS.SendTraceTag(3224861u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting restoration data: {0}", sqlCommand.CommandText);
		using SqlDataReader sqlDataReader = sess.ExecuteReader(sqlCommand);
		try
		{
			sqlDataReader.Read();
			restoreData.DataName = sqlDataReader.GetString(0);
			ULS.SendTraceTag(3224862u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found data name: {0}", restoreData.DataName);
			sqlDataReader.NextResult();
			sqlDataReader.Read();
			restoreData.LogName = sqlDataReader.GetString(0);
			ULS.SendTraceTag(3224863u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found log name: {0}", restoreData.LogName);
			sqlDataReader.NextResult();
			sqlDataReader.Read();
			restoreData.MdfPath = sqlDataReader.GetString(0);
			int length = restoreData.MdfPath.LastIndexOf('\\');
			restoreData.MdfPath = restoreData.MdfPath.Substring(0, length);
			ULS.SendTraceTag(3224864u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found default mdf dir: {0}", restoreData.MdfPath);
			sqlDataReader.NextResult();
			sqlDataReader.Read();
			restoreData.LdfPath = sqlDataReader.GetString(0);
			length = restoreData.LdfPath.LastIndexOf('\\');
			restoreData.LdfPath = restoreData.LdfPath.Substring(0, length);
			ULS.SendTraceTag(3224865u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found default ldf dir: {0}", restoreData.LdfPath);
			return restoreData;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(3224866u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to query restore rename data. The error contained the following message: {0}", ex.Message);
			throw;
		}
	}

	private static void AddQueryGetLogicalNames(StringBuilder build, SqlCommand cmd, string location, string databaseName)
	{
		string arg = SqlSession.QuoteIdentifier("#tmp" + databaseName);
		build.AppendFormat("\r\nCREATE TABLE {0}\r\n(\r\nLogicalName nvarchar(128),\r\nPhysicalName nvarchar(260),\r\nType char(1),\r\nFileGroupName nvarchar(128),\r\nSize numeric(20,0),\r\nMaxSize numeric(20,0),\r\nFileId tinyint,\r\nCreateLSN numeric(25,0),\r\nDropLSN numeric(25, 0),\r\nUniqueID uniqueidentifier,\r\nReadOnlyLSN numeric(25,0),\r\nReadWriteLSN numeric(25,0),\r\nBackupSizeInBytes bigint,\r\nSourceBlockSize int,\r\nFileGroupId int,\r\nLogGroupGUID uniqueidentifier,\r\nDifferentialBaseLSN numeric(25,0),\r\nDifferentialBaseGUID uniqueidentifier,\r\nIsReadOnly bit,\r\nIsPresent bit,\r\nTDEThumbprint varbinary(32)\r\n)\r\nINSERT {0} EXEC sp_executesql N'RESTORE FILELISTONLY FROM DISK=@location', N'@location nvarchar(260)', @location\r\nSELECT LogicalName FROM {0} WHERE Type='D'\r\nSELECT LogicalName FROM {0} WHERE Type='L'\r\nDROP TABLE {0}", arg);
		cmd.Parameters.AddWithValue("@location", location);
	}

	private static void AddQueryGetDataDir(StringBuilder build)
	{
		build.AppendFormat("\r\nIF NOT EXISTS (SELECT 1 FROM master.sys.databases WHERE name = '{0}')\r\nBEGIN\r\n    CREATE DATABASE {0}\r\nEND\r\nSELECT physical_name FROM sys.databases d INNER JOIN sys.master_files m\r\n    ON d.database_id = m.database_id\r\n    WHERE d.name = '{0}' AND type = 0\r\nSELECT physical_name FROM sys.databases d INNER JOIN sys.master_files m\r\n    ON d.database_id = m.database_id\r\n    WHERE d.name = '{0}' AND type = 1\r\nIF EXISTS (SELECT 1 FROM master.sys.databases WHERE name = '{0}')\r\nBEGIN\r\n    DROP DATABASE {0}\r\nEND", "_SPDatabase_GetDataDir_DBName");
	}

	[Obsolete("Use SPDatabase.Provision method that takes Dictionary<SPDatabase.DatabaseOptions, bool> parameter")]
	protected static void Provision(string connectionString, string provisioningScriptPath, Dictionary<string, bool> options)
	{
		Provision(new SqlConnectionStringBuilder(connectionString), provisioningScriptPath, options);
	}

	protected static void Provision(string connectionString, string provisioningScriptPath, Dictionary<DatabaseOptions, bool> options)
	{
		Provision(new SqlConnectionStringBuilder(connectionString), provisioningScriptPath, options);
	}

	[Obsolete("Use SPDatabase.Provision method that takes Dictionary<SPDatabase.DatabaseOptions, bool> parameter")]
	protected static void Provision(SqlConnectionStringBuilder connectionString, string provisioningScriptPath, Dictionary<string, bool> options)
	{
		ULS.SendTraceTag(930362936u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with the script at {1}.", new object[2] { connectionString.InitialCatalog, provisioningScriptPath }));
		Provision(connectionString, new StreamReader(provisioningScriptPath), options);
	}

	protected static void Provision(SqlConnectionStringBuilder connectionString, string provisioningScriptPath, Dictionary<DatabaseOptions, bool> options)
	{
		ULS.SendTraceTag(378512u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with the script at {1}.", new object[2] { connectionString.InitialCatalog, provisioningScriptPath }));
		Provision(connectionString, new StreamReader(provisioningScriptPath), options);
	}

	protected static void Provision(SqlConnectionStringBuilder connectionString, TextReader provisioningScriptStream, Dictionary<DatabaseOptions, bool> options)
	{
		Provision(new SafeSqlConnectionStringBuilder(connectionString), provisioningScriptStream, options);
	}

	[Obsolete("Use SPDatabase.Provision method that takes Dictionary<SPDatabase.DatabaseOptions, bool> parameter")]
	protected static void Provision(SqlConnectionStringBuilder connectionString, TextReader provisioningScriptStream, Dictionary<string, bool> options)
	{
		ULS.SendTraceTag(1635149167u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with a script stream.", new object[1] { connectionString.InitialCatalog }));
		SqlSession sqlSession = SetDatabaseOptions(connectionString.ToString(), options);
		sqlSession.ExecuteScript(provisioningScriptStream, 300);
	}

	private static void Provision(SafeSqlConnectionStringBuilder connectionString, TextReader provisioningScriptStream, Dictionary<DatabaseOptions, bool> options)
	{
		ULS.SendTraceTag(378513u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with a script stream.", new object[1] { connectionString.InitialCatalog }));
		SqlSession sqlSession = SetDatabaseOptions(connectionString.ToString(), options);
		sqlSession.ExecuteScript(provisioningScriptStream, 300);
	}

	private static void EnsureAzureUsersForProvisioning(SqlSession session)
	{
		if (SPKillSwitch.IsActivated(new Guid("eaa18465-54b9-4132-be39-3367f3fcfde6"), "2018/02/05", "force provisioning the farm account and web application account"))
		{
			return;
		}
		SPFarm local = SPFarm.Local;
		if (local != null && session.IsSqlAzure && local.HasFarmLevelAzureCredentials)
		{
			ULS.SendTraceTag(36284421u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Farm is taking ownership of the database because farm level credentials are deployed");
			GrantAccessAndCreateContainedDatabaseUser(local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username, local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password, "db_owner", ensureLogon: true, session);
			if (!ExistsRole("SPDataAccess", session))
			{
				ULS.SendTraceTag(36284422u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The Webapplication role of {0} doesn't exist in the database, so we will create it.", "SPDataAccess");
				AddRole("SPDataAccess", session);
			}
			GrantAccessAndCreateContainedDatabaseUser(local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username, local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password, "SPDataAccess", ensureLogon: true, session);
		}
	}

	private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<string, bool> options)
	{
		return SetDatabaseOptions(connectionString, options, null);
	}

	private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<DatabaseOptions, bool> options, SqlAzureDatabaseSku sqlAzureOptions)
	{
		return SetDatabaseOptions(connectionString, null, options, sqlAzureOptions);
	}

	private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<DatabaseOptions, bool> options)
	{
		return SetDatabaseOptions(connectionString, null, options);
	}

	private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<string, bool> optionsOld, Dictionary<DatabaseOptions, bool> optionsNew)
	{
		return SetDatabaseOptions(connectionString, optionsOld, optionsNew, null);
	}

	private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<string, bool> optionsOld, Dictionary<DatabaseOptions, bool> optionsNew, SqlAzureDatabaseSku sqlAzureOptions)
	{
		SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(connectionString);
		safeSqlConnectionStringBuilder.Pooling = false;
		EnsureSqlDatabase(safeSqlConnectionStringBuilder, sqlAzureOptions);
		SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(safeSqlConnectionStringBuilder);
		string initialCatalog = safeSqlConnectionStringBuilder.InitialCatalog;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(string.Format(CultureInfo.InvariantCulture, "ALTER DATABASE {0} SET COMPATIBILITY_LEVEL = 130", new object[1] { SqlSession.QuoteIdentifier(initialCatalog) }));
			sqlCommand.CommandType = CommandType.Text;
			sessionForProvisioning.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(38343431u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "An error occured while SET COMPATIBILITY_LEVEL = 130 for the database {0}, Exception detail: {1}", initialCatalog, ex.Message);
		}
		if (SPFarm.Local != null)
		{
			SPDatabaseService value = SPFarm.Local.Services.GetValue<SPDatabaseService>();
			sessionForProvisioning.MinimumCommandTimeout = value.CommandTimeout;
		}
		if (!sessionForProvisioning.IsSqlAzure)
		{
			if (optionsNew != null)
			{
				foreach (KeyValuePair<DatabaseOptions, bool> item in optionsNew)
				{
					SetOption(sessionForProvisioning, initialCatalog, item.Key, item.Value);
				}
			}
			else
			{
				foreach (KeyValuePair<string, bool> item2 in optionsOld)
				{
					SetOption(sessionForProvisioning, initialCatalog, item2.Key, item2.Value);
				}
			}
		}
		return sessionForProvisioning;
	}

	private static void SetOption(SqlSession sqlSession, string databaseName, string optionOld, bool valueOld)
	{
		if (!sqlSession.IsSqlAzure && optionOld.StartsWith("SqlAzure", StringComparison.InvariantCultureIgnoreCase))
		{
			ULS.SendTraceTag(24994706u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is a NonSqlAzure session. Skip SqlAzure* database option: {1}", databaseName, optionOld);
			return;
		}
		int i;
		for (i = 0; i < SqlDatabaseOption.Length && string.Compare(optionOld, SqlDatabaseOption[i], StringComparison.OrdinalIgnoreCase) != 0; i++)
		{
		}
		if (i == SqlDatabaseOption.Length)
		{
			ULS.SendTraceTag(345422u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Setting value '{0}' for option '{1}' on the database {2} is invalid.", valueOld.ToString(), optionOld, databaseName);
		}
		else
		{
			SetOption(sqlSession, databaseName, (DatabaseOptions)i, valueOld);
		}
	}

	private static void SetOption(SqlSession sqlSession, string databaseName, DatabaseOptions optionOld, bool valueOld)
	{
		if (!sqlSession.IsSqlAzure && optionOld.ToString().StartsWith("SqlAzure", StringComparison.InvariantCultureIgnoreCase))
		{
			ULS.SendTraceTag(24994707u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is a NonSqlAzure session. Skip SqlAzure* database option: {1}", databaseName, optionOld.ToString());
			return;
		}
		ULS.SendTraceTag(378514u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Setting the {0} option to {1} on the database {2}.", optionOld.ToString(), valueOld.ToString(), databaseName);
		string text = SqlDatabaseOptionNew[(int)optionOld];
		if (sqlSession.IsSqlAzureMI && SqlAzureMIUnmodifiedOption.Contains(text))
		{
			ULS.SendTraceTag(40961502u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is a Sql Managed Instance session and doesn't support to modify this option: {1}", databaseName, optionOld.ToString());
			return;
		}
		string[] array = text.Split(',');
		if (array.Length == 4)
		{
			using (SqlCommand sqlCommand = new SqlCommand("sp_replicationdboption"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
				sqlParameter.Value = databaseName;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@optname", SqlDbType.VarChar, 35);
				sqlParameter2.Value = array[0];
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@value", SqlDbType.VarChar, 10);
				sqlParameter3.Value = valueOld.ToString();
				sqlSession.ExecuteNonQuery(sqlCommand);
				return;
			}
		}
		string text2 = (valueOld ? "on" : "off");
		if (array.Length == 3)
		{
			text2 = (valueOld ? array[1] : array[2]);
			text = array[0];
		}
		else if (array.Length == 2)
		{
			text = (valueOld ? array[0] : array[1]);
			text2 = "";
		}
		else if (array.Length != 1)
		{
			throw new ArgumentException();
		}
		using SqlCommand sqlCommand2 = new SqlCommand();
		sqlCommand2.CommandType = CommandType.Text;
		sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "alter database {0} set {1} {2}", new object[3]
		{
			SqlSession.QuoteIdentifier(databaseName),
			text,
			text2
		});
		sqlSession.ExecuteNonQuery(sqlCommand2);
	}

	[Obsolete("Reserved for internal use only.")]
	public static SqlConnectionStringBuilder GenerateConnectionStringForProvisioning(SqlConnectionStringBuilder connectionString)
	{
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString.ToString());
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.Pooling = false;
		return sqlConnectionStringBuilder;
	}

	internal static void Provision(SPDatabase database, SafeSqlConnectionStringBuilder connectionString, SqlFile sqlFileId, Dictionary<DatabaseOptions, bool> options)
	{
		Provision(database, connectionString, sqlFileId, options, null);
	}

	internal static void Provision(SPDatabase database, SqlConnectionStringBuilder connectionString, SqlFile sqlFileId, Dictionary<DatabaseOptions, bool> options)
	{
		Provision(database, new SafeSqlConnectionStringBuilder(connectionString), sqlFileId, options, null);
	}

	internal static void Provision(SPDatabase database, SafeSqlConnectionStringBuilder connectionString, SqlFile sqlFileId, Dictionary<DatabaseOptions, bool> options, SqlAzureDatabaseSku sqlAzureOptions)
	{
		ULS.SendTraceTag(946108774u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Provisioning the database {0} on the server {1} with the sql file {2}.", connectionString.InitialCatalog, connectionString.DataSource, sqlFileId.ToString());
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Database.Provision ({0} on {1})", new object[2] { connectionString.InitialCatalog, connectionString.DataSource })))
		{
			SqlSession sqlSession = SetDatabaseOptions(connectionString.ToString(), options, sqlAzureOptions);
			try
			{
				Microsoft.SharePoint.Upgrade.SPUtility.ExecuteSqlFile(sqlSession, sqlFileId);
			}
			catch (SqlException ex)
			{
				if (ex.Number == 15247 && ex.Message.Contains("RECONFIGURE"))
				{
					throw new SPException(SPResource.GetString("DatabaseMaxDop"));
				}
				throw;
			}
			SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381525u), ULSCat.msoulscat_WSS_Database, GC.MaxGeneration, GCCollectionMode.Forced);
			ULS.SendTraceTag(930362978u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Completed provisioning the database {0} on the server {1} with the sql file {2}.", connectionString.InitialCatalog, connectionString.DataSource, sqlFileId.ToString());
			FarmAccountTakeOwnership(database);
		}
	}

	public override void Unprovision()
	{
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		try
		{
			ULS.SendTraceTag(17052882u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Ensuring {0} is not in any availability groups.", Name);
			AlwaysOnAG = false;
			SqlSession masterSessionForProvisioning = ServiceInstance.GetMasterSessionForProvisioning();
			ExecuteDrop(masterSessionForProvisioning, Name, IsSqlAzure);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17052883u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to unprovision the database, {0}.  The error contained the following message: {1}", Name, ex.Message);
		}
	}

	internal static void ExecuteDrop(SqlSession session, string dbName, bool isSqlAzure)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(string.Format(CultureInfo.InvariantCulture, isSqlAzure ? "drop database {0}" : "alter database {0} set single_user with rollback immediate; drop database {0}", new object[1] { SqlSession.QuoteIdentifier(dbName) }));
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.Text;
			session.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946824759u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to drop the database, {0}.  Drop the database using SQL tools.  The error contained the following message: {1}", dbName, ex.Message);
		}
	}

	public override void Update()
	{
		if (m_DatabaseParameters != null)
		{
			SPDatabaseServiceInstance sPDatabaseServiceInstance = m_DatabaseParameters.EnsureServiceInstance();
			base.ParentId = sPDatabaseServiceInstance.Id;
			AddFailoverServiceInstance(m_DatabaseParameters.FailoverPartner);
			m_DatabaseParameters = null;
		}
		try
		{
			if (m_dboCredentialSettings != null)
			{
				m_dboCredentialSettings.ParentId = base.Id;
			}
			base.Update();
			ULS.SendTraceTag(3446274u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database.After Update. Id=[{0}]", base.Id);
			if (ServiceInstance.AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth && !ShouldUseFarmLevelCredential && m_dboCredentialSettings != null && m_dboCredentialSettings.NeedUpdate)
			{
				if (string.IsNullOrEmpty(m_dboCredentialSettings.Username))
				{
					throw new InvalidOperationException();
				}
				if (string.IsNullOrEmpty(DBAccessUsername))
				{
					DbaccessSecureDBCredential.ParentId = base.Id;
				}
				if (Exists)
				{
					EnsureAccess(DboSecureDBCredential.Username, "db_owner");
				}
				DbaccessSecureDBCredential.Username = DboSecureDBCredential.Username;
				DbaccessSecureDBCredential.Password = DboSecureDBCredential.Password;
				DbaccessSecureDBCredential.Update(ensure: true);
				DboSecureDBCredential.Update(ensure: true);
				base.Update();
			}
			Invalidate();
		}
		catch (SPDuplicateObjectException)
		{
			throw new SPDuplicateObjectException(SPResource.GetString("DatabaseNameInUse", Name));
		}
		EnsureAvailabilityGroup();
	}

	private bool EnsureAvailabilityGroup()
	{
		if (IsSqlAzure)
		{
			ULS.SendTraceTag(21594629u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Can't add {0} to availability group since its in SQLAzure.", Name);
			return false;
		}
		if (!Exists)
		{
			ULS.SendTraceTag(17052884u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Can't add {0} to availability group until it exists.", Name);
			return false;
		}
		bool result = false;
		SPAvailabilityGroup availabilityGroup = AvailabilityGroup;
		if (null == availabilityGroup)
		{
			ULS.SendTraceTag(17052885u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Not adding {0} to availability group because this feature is not being used.", Name);
		}
		else if (string.IsNullOrEmpty(availabilityGroup.FileShare))
		{
			ULS.SendTraceTag(17052886u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Cannot propagate database {0} before registering the file share of availability group {1}", Name, AvailabilityGroupName);
		}
		else if (availabilityGroup.DatabaseFullyJoined(this))
		{
			ULS.SendTraceTag(17052887u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} appears fine in availability group {1}. Do nothing", Name, AvailabilityGroupName);
			result = true;
		}
		else
		{
			ULS.SendTraceTag(17052888u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Adding database {0} to availability group {1}", Name, AvailabilityGroupName);
			availabilityGroup.AddDatabase(this);
			result = true;
		}
		return result;
	}

	private void PopulateAvailabilityGroupSettings()
	{
		ULS.SendTraceTag(17052889u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "PopulateAvailabilityGroupSettings attempting to configure availability group with default settings");
		ConfigureAvailabilityGroup(null, null, null);
	}

	private void ConfigureAvailabilityGroup(string groupName, string shareName, string backupLoc)
	{
		if (null == SPFarm.Local)
		{
			ULS.SendTraceTag(17052890u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping PopulateAvailabilityGroupSettings until SPFarm object exists");
			return;
		}
		if (null == m_availabilityGroup)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				groupName = SPAvailabilityGroup.GetAvailabilityGroupFromConnection(this);
			}
			if (string.IsNullOrEmpty(groupName))
			{
				groupName = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "AvailabilityGroup");
			}
			if (!string.IsNullOrEmpty(groupName))
			{
				ULS.SendTraceTag(17052891u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ConfigureAvailabilityGroup setting availability group to {0}", groupName);
				AvailabilityGroupName = groupName;
			}
		}
		if (!(null != m_availabilityGroup))
		{
			return;
		}
		if (string.IsNullOrEmpty(shareName))
		{
			shareName = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "AvailabilityShare");
		}
		if (!string.IsNullOrEmpty(shareName))
		{
			ULS.SendTraceTag(17052892u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ConfigureAvailabilityGroup setting availability group file share to {0}", shareName);
			m_availabilityGroup.FileShare = shareName;
		}
		if (m_SqlBackup == null)
		{
			if (string.IsNullOrEmpty(backupLoc))
			{
				backupLoc = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "BackupLocation");
			}
			if (!string.IsNullOrEmpty(backupLoc))
			{
				ULS.SendTraceTag(17052893u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ConfigureAvailabilityGroup setting default backup location to {0}", backupLoc);
				BackupLocation = backupLoc;
			}
		}
	}

	public virtual void Migrate(SPContentDatabase destinationDatabase, ServiceExtensionType serviceType, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
	{
		if (destinationDatabase == null)
		{
			throw new ArgumentNullException("destinationDatabase");
		}
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (this is SPContentDatabase)
		{
			throw new NotSupportedException(SPResource.GetString("ContentDatabaseNotSupportedException"));
		}
		if (Status != SPObjectStatus.Online)
		{
			throw new ArgumentException(SPResource.GetString("SourceDatabaseNotOnline", DisplayName, Status));
		}
		bool isSubscription = true;
		destinationDatabase.ValidateAsMigrationTarget(serviceType, partitionId, migrationOptions, ref isSubscription);
		try
		{
			if (isSubscription)
			{
				SPSiteSubscription sPSiteSubscription = destinationDatabase.SiteSubscriptions[partitionId];
				if (sPSiteSubscription != null)
				{
					sPSiteSubscription.ValidateAsMigrationTarget(serviceType);
					MigrateSiteSubscription(destinationDatabase, sPSiteSubscription, serviceType, migrationOptions);
					return;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("SiteSubscriptionNotFoundInDestinationDatabase"), new object[2] { partitionId, destinationDatabase.DisplayName }));
			}
			using SPSite sPSite = new SPSite(partitionId, SPUserToken.SystemAccount);
			sPSite.ValidateAsMigrationTarget(serviceType);
			MigrateSiteCollection(sPSite, serviceType, migrationOptions);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(5309516u, ULSCat.msoulscat_WSS_Database, ex, "Operation failed for Content Database '{0}', {1} with ID '{2}' and service type '{3}'.", destinationDatabase.DisplayName, isSubscription ? "SPSiteSubscription" : "SPSite", partitionId, serviceType);
			throw;
		}
	}

	internal void MigrateSiteCollection(SPSite targetSite, ServiceExtensionType serviceType, SPDatabaseMigrationOptions migrationOptions)
	{
		MigrateServiceType(targetSite.ContentDatabase, serviceType, targetSite.ID, isSubscription: false, migrationOptions);
	}

	internal void MigrateSiteSubscription(SPContentDatabase targetDatabase, SPSiteSubscription targetSubscription, ServiceExtensionType serviceType, SPDatabaseMigrationOptions migrationOptions)
	{
		SPServiceDataMap.SetServiceDataLock(targetSubscription.Id, serviceType, targetDatabase, setLock: true);
		try
		{
			MigrateServiceType(targetDatabase, serviceType, targetSubscription.Id, isSubscription: true, migrationOptions);
			SPServiceDataMap.SetServiceDataDsn(targetSubscription.Id, serviceType, targetDatabase);
		}
		finally
		{
			try
			{
				SPServiceDataMap.SetServiceDataLock(targetSubscription.Id, serviceType, targetDatabase, setLock: false);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5309517u, ULSCat.msoulscat_WSS_Database, ex, "Failed to unlock SPSiteSubscription with ID = '{0}", targetSubscription.Id);
			}
		}
	}

	private void MigrateServiceType(SPContentDatabase targetDatabase, ServiceExtensionType serviceType, Guid partitionId, bool isSubscription, SPDatabaseMigrationOptions migrationOptions)
	{
		SqlSession session = SqlSession.GetSession(targetDatabase.DatabaseConnectionString);
		bool flag = (migrationOptions & SPDatabaseMigrationOptions.UseLinkedSqlServer) != 0;
		if (SPFarm.CheckFlag((ServerDebugFlags)25020))
		{
			flag = !AreDatabasesOnTheSameServer(this, targetDatabase);
			if (flag && !VerifyLinkedServer(session, NormalizedDataSource))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MissingLinkedServer"), new object[1] { targetDatabase.NormalizedDataSource }));
			}
		}
		SPContentDatabaseExtension extensionFromServiceType = SPServiceDataMap.GetExtensionFromServiceType(targetDatabase, serviceType);
		if (extensionFromServiceType == null)
		{
			throw new InvalidOperationException(SPResource.GetString("ContentDatabaseExtensionNotFound", serviceType, targetDatabase.DisplayName));
		}
		try
		{
			MigrateExtension(targetDatabase, partitionId, isSubscription, migrationOptions, session, flag, extensionFromServiceType);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(5309518u, ULSCat.msoulscat_WSS_Database, ex, "Migration failed for database '{0}', {1} with ID '{2}' and service type '{3}'.", DisplayName, isSubscription ? "SPSiteSubscription" : "SPSite", partitionId, serviceType);
			if ((migrationOptions & SPDatabaseMigrationOptions.CleanupOnFailure) != SPDatabaseMigrationOptions.None)
			{
				try
				{
					ULS.SendTraceTag(5309519u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Deleting partial data from content database '{0}' for {1} with ID '{2}'.", targetDatabase.DisplayName, isSubscription ? "SPSiteSubscription" : "SPSite", partitionId);
					DeletePartitionDataForExtension(partitionId, isSubscription, extensionFromServiceType, session);
				}
				catch (SqlException ex2)
				{
					ULS.SendExceptionTag(5309520u, ULSCat.msoulscat_WSS_Database, ex2, "Unable to delete partition data from the content database '{0}' for {1} with ID '{2}' and service type '{3}'.", DisplayName, isSubscription ? "SPSiteSubscription" : "SPSite", partitionId, serviceType);
				}
			}
			throw;
		}
	}

	internal void MigrateExtension(SPContentDatabase targetDatabase, Guid partitionId, bool isSubscription, SPDatabaseMigrationOptions migrationOptions, SqlSession migrationSession, bool needsLinkedServer, SPContentDatabaseExtension extension)
	{
		SPLog instance = SPLog.GetInstance(GetType());
		SqlPartitionManager sqlPartitionManager = new SqlPartitionManager(extension.SchemasForVersion, instance);
		SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(partitionId);
		sqlPartitionKey.PartitionType = ((!isSubscription) ? SqlPartitionType.SiteId : SqlPartitionType.SiteSubscriptionId);
		using (new SPMonitoredScope("SPDatabase.Migrate - PreDatabaseMigrate"))
		{
			extension.PreDatabaseMigrate(this, targetDatabase, partitionId, migrationOptions);
		}
		if ((migrationOptions & SPDatabaseMigrationOptions.Overwrite) != SPDatabaseMigrationOptions.None)
		{
			try
			{
				ULS.SendTraceTag(5309521u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Deleting partial data from content database '{0}' for {1} with ID '{2}' because Overwrite parameter was specified.", targetDatabase.DisplayName, isSubscription ? "SPSiteSubscription" : "SPSite", partitionId);
				DeletePartitionDataForExtension(partitionId, isSubscription, extension, migrationSession);
			}
			catch (SqlException ex)
			{
				ULS.SendExceptionTag(5309522u, ULSCat.msoulscat_WSS_Database, ex, "Unable to delete partition data from the content database '{0}' for {1} with ID '{2}'.", targetDatabase.DisplayName, isSubscription ? "SPSiteSubscription" : "SPSite", partitionId);
				throw;
			}
		}
		using (new SPMonitoredScope("SPDatabase.Migrate - Migrate"))
		{
			ULS.SendTraceTag(5309523u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Calling SqlPartitioningManager.Migrate with source database '{0}', destination Content database '{1}', partition key '{2}', use linked server '{3}'", DisplayName, targetDatabase.DisplayName, sqlPartitionKey.StartId, needsLinkedServer);
			sqlPartitionManager.Migrate(migrationSession, this, targetDatabase, sqlPartitionKey, useDifferentSchemaNames: true, needsLinkedServer);
		}
		using (new SPMonitoredScope("SPDatabase.Migrate - PostDatabaseMigrate"))
		{
			extension.PostDatabaseMigrate(this, targetDatabase, partitionId);
		}
	}

	internal void InvalidateConnectionString()
	{
		m_nonSnapshotConnectionString = GenerateConnectionStringFromComponents(upgradeSnapshotConnection: false, readOnlyIntent: false);
		m_upgSnapshotConnectionString = null;
		m_readOnlyIntentConnectionString = null;
		InvalidateSqlSession();
	}

	private void InvalidateSqlSession()
	{
		Interlocked.Exchange(ref m_nonSnapshotSqlSession, null)?.ClearPool();
		Interlocked.Exchange(ref m_upgSnapshotSqlSession, null)?.ClearPool();
		Interlocked.Exchange(ref m_readOnlyIntentSqlSession, null)?.ClearPool();
	}

	public override void Invalidate()
	{
		m_VersionsCache = null;
		base.Invalidate();
	}

	internal void OverridePasswordByLocalAdministrator(string password)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin() && !string.IsNullOrEmpty(password))
		{
			DboSecureDBCredential.Password = password;
		}
	}

	private void EnsureDBCredential(bool bDBOwner)
	{
		string text = ((!bDBOwner) ? "DBAccess" : "DBOwner");
		string text2 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(Server.Name));
		string text3 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(Name));
		string name = Server.Name + ":" + text + ":" + Name;
		string name2 = text2 + ":" + text + ":" + text3;
		if (bDBOwner)
		{
			if (!ShouldUseFarmLevelCredential && m_dboCredentialSettings == null)
			{
				m_dboCredentialSettings = GetChild<SPSecureDBCredential>(name);
				if (m_dboCredentialSettings == null)
				{
					m_dboCredentialSettings = GetChild<SPSecureDBCredential>(name2);
				}
			}
		}
		else if (!ShouldUseFarmLevelCredential && m_dbaccessCredentialSettings == null)
		{
			m_dbaccessCredentialSettings = GetChild<SPSecureDBCredential>(name);
			if (m_dbaccessCredentialSettings == null)
			{
				m_dbaccessCredentialSettings = GetChild<SPSecureDBCredential>(name2);
			}
		}
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		CheckThrottleLevelOverride(base.Farm);
		if (!s_DbVersionCache.TryGetValue(base.Id, out var retval) || retval != base.Version)
		{
			s_DbVersionCache[base.Id] = base.Version;
		}
		using (new SPMonitoredScope("SPDatabase.OnDeserialization"))
		{
			if (ServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
			{
				return;
			}
			EnsureDBCredential(bDBOwner: false);
			EnsureDBCredential(bDBOwner: true);
			if (m_Username != null && (m_dboCredentialSettings == null || m_dboCredentialSettings.Username == null) && base.Farm != null)
			{
				DboSecureDBCredential.Username = m_Username;
				if (DboSecureDBCredential.EncryptPassword && m_EncryptedPassword != null)
				{
					DboSecureDBCredential.Password = SPSecureString.ToString(m_EncryptedPassword.SecureStringValue);
				}
				else if (m_Password != null)
				{
					DboSecureDBCredential.Password = m_Password;
				}
				DbaccessSecureDBCredential.Username = m_Username;
				if (DbaccessSecureDBCredential.EncryptPassword && m_EncryptedPassword != null)
				{
					DbaccessSecureDBCredential.Password = SPSecureString.ToString(m_EncryptedPassword.SecureStringValue);
				}
				else if (m_Password != null)
				{
					DbaccessSecureDBCredential.Password = m_Password;
				}
				m_EncryptedPassword = null;
				m_Username = null;
				m_Password = null;
				DboSecureDBCredential.Update(ensure: true);
				DbaccessSecureDBCredential.Update(ensure: true);
			}
		}
	}

	internal static void CheckThrottleLevelOverride(SPFarm farm)
	{
	}

	internal static SqlCommand GetBasicSecurityCommand()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "declare @user_name sysname select @user_name = SUSER_SNAME(@sid) ";
		return sqlCommand;
	}

	internal static SqlParameter BindSidParameter(SqlCommand cmd, SecurityIdentifier sid)
	{
		if (null == sid)
		{
			throw new ArgumentNullException("sid");
		}
		int num = 0;
		if (sid != null)
		{
			num = sid.BinaryLength;
		}
		SqlParameter sqlParameter = cmd.Parameters.Add("@sid", SqlDbType.VarBinary, num);
		byte[] array = new byte[num];
		sid.GetBinaryForm(array, 0);
		sqlParameter.Value = array;
		return sqlParameter;
	}

	internal void ChangeOwner(SecurityIdentifier sid)
	{
		using SqlCommand sqlCommand = GetBasicSecurityCommand();
		sqlCommand.CommandText += "if (@user_name != 'dbo' or @user_name is null) BEGIN if (@user_name is not null) exec sp_revokedbaccess @user_name exec sp_changedbowner @user_name END";
		BindSidParameter(sqlCommand, sid);
		SqlSession.ExecuteNonQuery(sqlCommand);
	}

	protected internal bool IsRoleMember(string user, string role)
	{
		return IsRoleMember(user, role, AdminSqlSession);
	}

	internal static bool IsRoleMember(string user, string role, SqlSession connectionSession)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		if (connectionSession.IsSqlAzure)
		{
			sqlCommand.CommandText = "select @is_member = case when exists ( select null from sys.database_role_members m inner join dbo.sysusers u on u.uid = m.member_principal_id\r\n                        inner join dbo.sysusers r on r.uid = m.role_principal_id where (r.name = @role_name and r.issqlrole = 1) and (u.name = @user_name and u.issqluser = 1)) then 1 else 0 end";
		}
		else
		{
			sqlCommand.CommandText = "select @is_member = case when exists (select null from dbo.sysmembers m inner join dbo.sysusers u on u.uid = m.memberuid\r\n                        inner join dbo.sysusers r on r.uid = m.groupuid where (r.name = @role_name and r.issqlrole = 1) and (u.sid = SUSER_SID(@user_name))) then 1 else 0 end";
		}
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@is_member", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@role_name", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = role;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
		sqlParameter3.Value = user;
		connectionSession.ExecuteNonQuery(sqlCommand);
		return 1 == (int)sqlParameter.Value;
	}

	private bool IsUserExists(string user, out bool IsDbouser)
	{
		bool flag = false;
		IsDbouser = false;
		SqlSession sqlSession = SqlSession;
		flag = IsUserExists(user, sqlSession);
		if (!flag && IsSqlAzure)
		{
			sqlSession = ServiceInstance.GetMasterSession();
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = "select @user_exists = case when exists (select 1 from sys.database_principals p\r\n                            inner join sys.databases d on (p.sid = owner_sid) where d.name = @dbname and p.name = @username) then 1 else 0 end";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_exists", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
			sqlParameter2.Value = Name;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@username", SqlDbType.NVarChar, 128);
			sqlParameter3.Value = user;
			sqlSession.ExecuteNonQuery(sqlCommand);
			flag = 1 == (int)sqlParameter.Value;
			if (flag)
			{
				IsDbouser = true;
			}
		}
		return flag;
	}

	internal static bool IsUserExists(string user, SqlSession connectionSession)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "select @user_exists = case when exists (select 1 from  dbo.sysusers as u  where (u.name = @user_name)) then 1 else 0 end";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_exists", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = user;
		connectionSession.ExecuteNonQuery(sqlCommand);
		return 1 == (int)sqlParameter.Value;
	}

	private void CreateAzureUser(string user)
	{
		SqlSession sqlSession = SqlSession;
		CreateAzureUser(user, sqlSession);
	}

	internal static void CreateAzureUser(string user, SqlSession connectionSession)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "CREATE USER  {0} FOR LOGIN  {0};", new object[1] { SqlSession.QuoteIdentifier(user) });
		try
		{
			connectionSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(960000627u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add  the user {0} access.The following information was provided with this error: {1}", user, ex.Message);
			throw;
		}
	}

	private static void CreateAzureContainedDatabaseUser(string user, string password, SqlSession connectionSession)
	{
		if (string.IsNullOrWhiteSpace(user))
		{
			throw new ArgumentNullException("user");
		}
		if (string.IsNullOrWhiteSpace(password))
		{
			throw new ArgumentNullException("password");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                                                            IF (Exists  (select * from  sys.database_principals roles where name = '{0}' and type ='S' and authentication_type = 1 ))\r\n                                                            Begin\r\n                                                                RETURN -- We should not drop these users because they could inherit schemas. We will keep the user as a instance level user.\r\n                                                            End\r\n\r\n                                                            IF (Not Exists(select * from sys.database_principals roles where name = '{0}' and type = 'S'))\r\n                                                            BEGIN\r\n                                                                CREATE USER [{0}] WITH PASSWORD = '{1}';\r\n                                                            END\r\n                                                            ELSE\r\n                                                            BEGIN\r\n                                                                DECLARE @DatabaseIsContinousCopyTarget bit\r\n                                                                SELECT @DatabaseIsContinousCopyTarget = is_target_role FROM sys.dm_continuous_copy_status\r\n                                                                IF (@DatabaseIsContinousCopyTarget = 1)\r\n                                                                BEGIN\r\n                                                                    -- User has been created in the source database.\r\n                                                                    RETURN\r\n                                                                END\r\n                                                                Alter USER [{0}] With PASSWORD = '{1}';\r\n                                                            END", new object[2] { user, password });
		try
		{
			connectionSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19207824u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the contained user {0} access.The following information was provided with this error: {1}", user, ex.Message);
			throw;
		}
	}

	internal void DropAzureUser(string user)
	{
		SqlSession sqlSession = SqlSession;
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (m_IsSqlAzure)
		{
			if (string.Compare(user, Username, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(user, DBAccessUsername, StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new SPException("this user are still in use.");
			}
			DropAzureUser(user, sqlSession);
		}
	}

	internal static void DropAzureUser(string user, SqlSession connectionSession)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!IsUserExists(user, connectionSession))
		{
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "DROP USER  {0};", new object[1] { SqlSession.QuoteIdentifier(user) });
		try
		{
			connectionSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6907970u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to drop  the user {0}.The following information was provided with this error: {1}", user, ex.Message);
			throw;
		}
	}

	public void AddLogon(string username, SecureString securePassword, string role)
	{
		AddLogon(username, securePassword, role, ensureUserExists: true);
	}

	public void AddLogon(string username, SecureString securePassword, string role, bool ensureUserExists)
	{
		AddLogon(username, securePassword, role, ensureUserExists, ensurePermissions: true);
	}

	public void AddLogon(string username, SecureString securePassword, string role, bool ensureUserExists, bool ensurePermissions)
	{
		bool flag = false;
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (Username == null || !m_IsSqlAzure)
		{
			ULS.SendTraceTag(3446276u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure DBs");
			return;
		}
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		string text = SPSecureString.ToString(securePassword);
		if (string.IsNullOrEmpty(text) && ensureUserExists)
		{
			throw new ArgumentNullException("securePassword");
		}
		ULS.SendTraceTag(3446277u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Add the DB Access User Login to  the database {0} on the server {1} . UserName {2}", Name, Server.Name, username);
		if (ensureUserExists)
		{
			bool asDatabaseAdmin = false;
			if (role == "db_owner")
			{
				asDatabaseAdmin = true;
			}
			ServiceInstance.EnsureSQLAuthUser(username, securePassword, asDatabaseAdmin);
		}
		if (ensurePermissions)
		{
			if (!SPKillSwitch.IsActivated(Guid.Parse("1c73bdc0-8486-419e-a0d8-279faf6dc974"), "03/23/2016", "Move To Contained Logons"))
			{
				GrantAccessAndCreateContainedDatabaseUser(username, text, role, ensureUserExists);
			}
			else if ((!(role == "db_owner") || !(DboSecureDBCredential.Username == username)) && (!(role == "SPDataAccess") || !(DbaccessSecureDBCredential.Username == username)))
			{
				GrantAccess(username, role);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (role == "db_owner" && !ShouldUseFarmLevelCredential)
			{
				DboSecureDBCredential.Username = username;
				DboSecureDBCredential.Password = text;
				DboSecureDBCredential.Update();
				flag = true;
			}
			else if (role == "SPDataAccess" && !ShouldUseFarmLevelCredential)
			{
				DbaccessSecureDBCredential.Username = username;
				DbaccessSecureDBCredential.Password = text;
				DbaccessSecureDBCredential.Update();
				flag = true;
			}
		}
		if (flag)
		{
			base.Update();
			InvalidateConnectionString();
		}
	}

	private void AddAzureUserToRole(string user, string role)
	{
		SqlSession adminSqlSession = AdminSqlSession;
		AddAzureUserToRole(user, role, adminSqlSession);
	}

	internal static void AddAzureUserToRole(string user, string role, SqlSession connectionSession)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (IsRoleMember(user, role, connectionSession))
		{
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "exec sp_addrolemember @role_name, @user_name";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role_name", SqlDbType.NVarChar, 128);
		sqlParameter.Value = role;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = user;
		try
		{
			connectionSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3446279u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the user {0} to role {1}.The following information was provided with this error: {2}", user, role, ex.Message);
			throw;
		}
	}

	internal void EnsureAccess(string user, string role)
	{
		if (!IsRoleMember(user, role))
		{
			GrantAccess(user, role);
		}
	}

	internal static bool IsCurrentUserSqlSecurityAdmin(SqlSession session)
	{
		bool result = true;
		if (session.IsSqlAzure)
		{
			ULS.SendTraceTag(1802057338u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL Azure: responding true to IsCurrentUserSqlSecurityAdmin unconditionally");
			return true;
		}
		using (SqlCommand sqlCommand = new SqlCommand("sp_validatelogins"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			try
			{
				session.ExecuteReader(sqlCommand);
			}
			catch (SqlException)
			{
				result = false;
			}
		}
		return result;
	}

	protected internal void GrantAccess(SecurityIdentifier sid)
	{
		GrantAccess(sid, null);
	}

	internal void GrantAccess(string username, string role)
	{
		if (IsSqlAzure)
		{
			bool IsDbouser = false;
			if (!IsUserExists(username, out IsDbouser))
			{
				CreateAzureUser(username);
			}
			if (!IsDbouser && !IsRoleMember(username, role))
			{
				AddAzureUserToRole(username, role);
			}
		}
		else if (!SqlSession.IsSqlIntegratedSecurity)
		{
			if (!IsUserExists(username, AdminSqlSession))
			{
				CreateAzureUser(username, AdminSqlSession);
			}
			if (!IsRoleMember(username, role))
			{
				AddAzureUserToRole(username, role);
			}
		}
		else
		{
			NTAccount nTAccount = new NTAccount(username);
			SecurityIdentifier sid = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			GrantAccess(sid, role);
		}
	}

	internal void GrantAccessAndCreateContainedDatabaseUser(string username, string password, string role, bool ensureLogon)
	{
		GrantAccessAndCreateContainedDatabaseUser(username, password, role, ensureLogon, AdminSqlSession);
	}

	internal static void GrantAccessAndCreateContainedDatabaseUser(string username, string password, string role, bool ensureLogon, SqlSession sqlSession)
	{
		if (ensureLogon)
		{
			CreateAzureContainedDatabaseUser(username, password, sqlSession);
		}
		else
		{
			ULS.SendTraceTag(18917184u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "We are not creating the user since the password was null.", username);
		}
		if (!IsRoleMember(username, role, sqlSession))
		{
			AddAzureUserToRole(username, role, sqlSession);
		}
	}

	internal void GrantAccess(WellKnownSidType sidType, string role)
	{
		SecurityIdentifier sid = new SecurityIdentifier(sidType, null);
		GrantAccess(sid, role);
	}

	protected internal void GrantAccess(SecurityIdentifier sid, string role)
	{
		ULS.SendTraceTag(959722610u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Adding {0} to the role, {1}, in the database, {2}.", sid.ToString(), role, Name);
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(946108775u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} will not be granted access to the {1} database because the database is configured to use sql authentication.", sid.ToString(), Name);
			return;
		}
		using SqlCommand sqlCommand = GetBasicSecurityCommand();
		sqlCommand.CommandText += "if (@user_name is not null) exec sp_grantlogin @user_name declare @db_user_name sysname select @db_user_name = name from sysusers where sid = @sid if (@db_user_name is null and @user_name is not null) begin exec sp_grantdbaccess @user_name, @db_user_name output if (@db_user_name is not null) begin declare @grant varchar(100) set @grant = 'Grant connect to [' + @db_user_name + ']' exec(@grant) end end ";
		BindSidParameter(sqlCommand, sid);
		if (role != null)
		{
			sqlCommand.CommandText += "if (@db_user_name is not null) AND not user_id(@db_user_name) in (1,0,3,4) AND (IsNull((select is_rolemember(@role,  @db_user_name)),0) = 0) exec sp_addrolemember @role, @db_user_name ";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
		}
		try
		{
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			string value;
			try
			{
				value = sid.Translate(typeof(NTAccount)).Value;
			}
			catch
			{
				value = sid.Value;
			}
			ULS.SendTraceTag(3446280u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant the user {0} access to the {1} database on the SQL server, {2}.  This may be expected if the caller does not have permission to perform this operation in sql server or if the database is read-only.  To ensure that SharePoint functions correctly, manually grant this user access to the database before performing this operation. {3} The following information was provided with this error: {4}", value, Name, ServiceInstance.NormalizedDataSource, string.IsNullOrEmpty(role) ? string.Empty : (" The user must also be granted access to the " + role + " group in the database. "), ex.Message);
		}
	}

	internal void RevokeAccess(SecurityIdentifier sid)
	{
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(946108776u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} access to the {1} database will not be revoked because the database is configured to use sql authentication.", sid, Name);
			return;
		}
		using SqlCommand sqlCommand = GetBasicSecurityCommand();
		sqlCommand.CommandText += "declare @db_user_name sysname select @db_user_name = name from sysusers where sid = SUSER_SID(@user_name) if (@db_user_name is not null and @db_user_name != 'dbo') exec sp_revokedbaccess @db_user_name ";
		BindSidParameter(sqlCommand, sid);
		SqlSession.ExecuteNonQuery(sqlCommand);
	}

	protected internal void DropRoleMember(SecurityIdentifier sid, string role)
	{
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(2158936u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} will not be removed from the role, {1}, in the database, {2}, because the database is configured to use sql authentication.", sid.ToString(), role, Name);
			return;
		}
		using SqlCommand sqlCommand = GetBasicSecurityCommand();
		if (role != null)
		{
			sqlCommand.CommandText += "declare @db_user_name sysname, @userId int, @roleId int select @db_user_name = name from sysusers where sid = SUSER_SID(@user_name) if (@db_user_name is not null) select top 1 @userId = principal_id from sys.database_principals where name = @db_user_name if (@role is not null) select top 1 @roleId = principal_id from sys.database_principals where name = @role if (@userId is not null and @roleId is not null and exists(select top 1 1 from sys.database_role_members where role_principal_id = @roleId and member_principal_id = @userId) and not exists(select top 1 1 where @userId = 1 and @roleId = 16384)) exec sp_droprolemember @role, @db_user_name ";
			BindSidParameter(sqlCommand, sid);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static List<string> ListShellAccessRoleMembers(SPDatabase database)
	{
		List<string> list = new List<string>();
		if (null != database)
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = "select u.name from dbo.sysmembers m\r\n                    inner join dbo.sysusers u\r\n                    on u.uid = m.memberuid\r\n                    inner join dbo.sysusers r on r.uid = m.groupuid\r\n                    where (r.name = @role_name and r.issqlrole = 1)";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role_name", SqlDbType.NVarChar, 128);
			sqlParameter.Value = SPConstants.ShellAccessRole;
			using SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				object obj = sqlDataReader["name"];
				if (DBNull.Value != obj)
				{
					string text = obj as string;
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
			}
		}
		return list;
	}

	internal void GrantRolePermissions(string role, string roleMember)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (roleMember == null)
		{
			throw new ArgumentNullException("roleMember");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "exec @add_result = sp_addrolemember @role,@roleMember";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@roleMember", SqlDbType.NVarChar, 128);
		sqlParameter.Value = roleMember;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = role;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@add_result", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Output;
		SqlSession.ExecuteNonQuery(sqlCommand);
		if (DBNull.Value != sqlParameter3.Value && (int)sqlParameter3.Value != 0)
		{
			ULS.SendTraceTag(1718514996u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the role member {0} to role '{1}' in database '{2}'.", sqlParameter.Value, sqlParameter2.Value, Name);
		}
	}

	internal void DropRoleMember(string user, string role)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		ULS.SendTraceTag(1718514997u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Dropping user '{0}' from role '{1}' in database '{2}'.", user, role, Name);
		if (IsSqlAzure)
		{
			bool IsDbouser = false;
			if (IsUserExists(user, out IsDbouser) && !IsDbouser)
			{
				using SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "exec sp_droprolemember {0}, {1};", new object[2]
				{
					SqlSession.QuoteIdentifier(role),
					SqlSession.QuoteIdentifier(user)
				});
				try
				{
					SqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3699271u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to remove  the user {0}  from role {1} in the {2} database on the SQL server, {3}.The following information was provided with this error: {4}", user, role, Name, ServiceInstance.NormalizedDataSource, ex.Message);
					throw;
				}
			}
		}
		user = AdvApi.GetNT4AccountName(user);
		using SqlCommand sqlCommand2 = new SqlCommand();
		sqlCommand2.CommandType = CommandType.Text;
		sqlCommand2.CommandText = "declare @db_user_name sysname\r\n                                            select @db_user_name = name from dbo.sysusers where sid = SUSER_SID(@user_name)\r\n                                            if not user_id(@db_user_name) in (1,0,3,4)\r\n                                            exec @drop_result = sp_droprolemember @role, @db_user_name";
		SqlParameter sqlParameter = sqlCommand2.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
		sqlParameter.Value = user;
		SqlParameter sqlParameter2 = sqlCommand2.Parameters.Add("@role", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = role;
		SqlParameter sqlParameter3 = sqlCommand2.Parameters.Add("@drop_result", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Output;
		SqlSession.ExecuteNonQuery(sqlCommand2);
		if (DBNull.Value != sqlParameter3.Value && (int)sqlParameter3.Value != 0)
		{
			ULS.SendTraceTag(1718514998u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to drop the user {0} from role '{1}' in database '{2}'.", role, Name);
		}
	}

	internal void GrantServerAccess(SecurityIdentifier sid, string role)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(946108777u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} will not be granted access to the {1} database because the database is configured to use sql authentication.", sid, Name);
			return;
		}
		ExecuteGrantServerAccess(SqlSession, sid, role);
		SPAvailabilityGroup availabilityGroup = AvailabilityGroup;
		if (null != availabilityGroup)
		{
			availabilityGroup.GrantReplicasAccess(sid, role);
		}
	}

	internal static void ExecuteGrantServerAccess(SqlSession sess, SecurityIdentifier sid, string role)
	{
		using SqlCommand sqlCommand = GetBasicSecurityCommand();
		sqlCommand.CommandText += "if (@user_name is not null) exec sp_addsrvrolemember @user_name, @role ";
		BindSidParameter(sqlCommand, sid);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
		sqlParameter.Value = role;
		try
		{
			sess.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			string value;
			try
			{
				value = sid.Translate(typeof(NTAccount)).Value;
			}
			catch
			{
				value = sid.Value;
			}
			string connectionStringForLogging = SqlSession.GetConnectionStringForLogging(sess.ConnectionString);
			ULS.SendTraceTag(960000628u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the user {0} to the {1} role on the sql connection, {2}.  This may be expected if the caller does not have permission to perform this operation in sql server.  Some features such as content database creation and credential management may not work until this user is manually added to these roles.   The following information was provided with this error: {3}", value, role, connectionStringForLogging, ex.Message);
		}
	}

	internal void GrantTableAccess(string user, string table, string operation)
	{
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(946108778u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "{0} will not be granted {1} access to table {2} in the {3} database because the database is configured to use sql authentication.", user, operation, table, Name));
			return;
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("GRANT ");
		sPSqlCommand.AppendQuery(operation);
		sPSqlCommand.AppendQuery(" ON ");
		sPSqlCommand.AppendQuotedIdentifier(table);
		sPSqlCommand.AppendQuery(" TO ");
		sPSqlCommand.AppendQuotedIdentifier(user);
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal void GrantStoredProcedureAccess(string role, string storedProcedure)
	{
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(930362982u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "{0} will not be granted access to the stored procedure {1} in the {2} database because the database is configured to use sql authentication.", new object[3] { role, storedProcedure, Name }));
		}
		else
		{
			GrantStoredProcedureAccess(role, storedProcedure, SqlSession);
		}
	}

	internal void GrantExecuteAccess(string userName)
	{
		GrantExecuteAccess(userName, SqlSession);
	}

	internal void GrantTableValuedParameterAccess(string role, string tvp)
	{
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(591382u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "{0} will not be granted access to the table valued parameter {1} in the {2} database because the database is configured to use sql authentication.", new object[3] { role, tvp, Name }));
		}
		else
		{
			GrantTableValuedParameterAccess(role, tvp, SqlSession);
		}
	}

	internal void GrantTableSelectAccess(string role, string table)
	{
		if (!string.IsNullOrEmpty(Username))
		{
			ULS.SendTraceTag(1633773106u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "{0} will not be granted access to SELECT from TABLE {1} in the {2} database because the database is configured to use sql authentication.", new object[3] { role, table, Name }));
		}
		else
		{
			GrantTableSelectAccess(role, table, SqlSession);
		}
	}

	internal bool HasServerPermission(SecurityIdentifier sid, string permission)
	{
		bool flag = false;
		if (sid == null)
		{
			throw new ArgumentNullException("Sid is null");
		}
		if (permission == null)
		{
			throw new ArgumentNullException("Permission is null");
		}
		NTAccount nTAccount = (NTAccount)sid.Translate(typeof(NTAccount));
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("BEGIN TRAN ;");
		sPSqlCommand.AppendQuery("EXECUTE AS LOGIN=");
		sPSqlCommand.AppendLiteral(nTAccount.Value);
		sPSqlCommand.AppendQuery("; SELECT @has_permission=Has_Perms_By_Name(NULL, NULL,");
		sPSqlCommand.AppendLiteral(permission);
		sPSqlCommand.AppendQuery("); REVERT;");
		sPSqlCommand.AppendQuery("COMMIT");
		SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@has_permission", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlSession.ExecuteNonQuery(sPSqlCommand);
		return 1 == (int)sqlParameter.Value;
	}

	internal bool IsBeingBackedUp()
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("\r\n                    SELECT\r\n                        COUNT(*)\r\n                    FROM\r\n                        sys.dm_exec_requests as ER\r\n                    WHERE\r\n                       ER.database_id = DB_ID() AND\r\n                       ER.command like N'backup%' collate Latin1_General_100_CI_AS_KS_WS");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read() && sqlDataReader.GetInt32(0) > 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static bool GetDatabaseSpaceInMB(SPDatabase database, out double dbSize, out double unusedSpace)
	{
		return GetDatabaseSpaceInMB(database.SqlSession, database.ConnectionString, out dbSize, out unusedSpace);
	}

	internal static bool GetDatabaseSpaceInMB(SqlSession session, SqlConnectionStringBuilder connectionString, out double dbSize, out double unusedSpace)
	{
		return GetDatabaseSpaceInMB(session, connectionString.ToString(), out dbSize, out unusedSpace);
	}

	internal static bool GetDatabaseSpaceInMB(SqlSession session, SafeSqlConnectionStringBuilder connectionString, out double dbSize, out double unusedSpace)
	{
		return GetDatabaseSpaceInMB(session, connectionString.ToString(), out dbSize, out unusedSpace);
	}

	private static bool GetDatabaseSpaceInMB(SqlSession session, string connectionString, out double dbSize, out double unusedSpace)
	{
		dbSize = 0.0;
		unusedSpace = 0.0;
		using (SqlCommand sqlCommand = new SqlCommand(session.IsSqlAzure ? "\r\n            select\r\n                   convert(float,sum(reserved_page_count) * 8.0 / 1024.0),\r\n                   convert(float,(sum(reserved_page_count) - sum(used_Page_count))*8.0/1024.0)\r\n            from\r\n                  sys.dm_db_partition_stats" : "\r\n            declare @pages bigint\r\n                    ,@dbsize bigint\r\n                    ,@logsize bigint\r\n                    ,@reservedpages  bigint\r\n                    ,@usedpages  bigint\r\n\r\n            select @dbsize = sum(convert(bigint,case when status & 64 = 0 then size else 0 end))\r\n            , @logsize = sum(convert(bigint,case when status & 64 <> 0 then size else 0 end))\r\n            from dbo.sysfiles\r\n\r\n            select @reservedpages = sum(a.total_pages),\r\n                   @usedpages = sum(a.used_pages),\r\n                   @pages = sum(\r\n                   CASE\r\n                        When it.internal_type IN (202,204) Then 0\r\n                        When a.type <> 1 Then a.used_pages\r\n                        When p.index_id < 2 Then a.data_pages\r\n                        Else 0\r\n                   END\r\n                )\r\n            from sys.partitions p join sys.allocation_units a on p.partition_id = a.container_id\r\n            left join sys.internal_tables it on p.object_id = it.object_id\r\n\r\n            select\r\n                 convert(float,(@dbsize + @logsize)* 8192.0 / 1048576.0),\r\n                 convert(float, case when @dbsize >= @reservedpages then\r\n                (@dbsize - @reservedpages) * 8192.0 / 1048576 else 0 end)"))
		{
			sqlCommand.CommandType = CommandType.Text;
			try
			{
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						dbSize = sqlDataReader.GetDouble(0);
						unusedSpace = sqlDataReader.GetDouble(1);
					}
				}
				return true;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1698259572u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "An error occured while checking the space used by the database, {0}. The size of this database will not be checked at this time.  Exception detail: {1}", SqlSession.GetConnectionStringForLogging(connectionString), ex.Message);
			}
		}
		return false;
	}

	internal static bool GetAutoGrowthSizeInMB(SPDatabase database, out double growthSize)
	{
		growthSize = 0.0;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT IS_PERCENT_GROWTH, SIZE, GROWTH FROM sys.database_files");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				bool boolean = sqlDataReader.GetBoolean(0);
				double num = sqlDataReader.GetInt32(1);
				num = num * 8.0 / 1024.0;
				double num2 = sqlDataReader.GetInt32(2);
				if (boolean)
				{
					growthSize += num * num2 / 100.0;
				}
				else
				{
					growthSize += num2 * 8.0 / 1024.0;
				}
			}
			return true;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1698259573u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "An error occured while getting the autogrowth size, {0}. Exception detail: {1}", SqlSession.GetConnectionStringForLogging(database.ConnectionString.ToString()), ex.Message);
		}
		return false;
	}

	internal static void GrantStoredProcedureAccess(string role, string storedProcedure, SqlSession session)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("GRANT EXECUTE ON ");
		sPSqlCommand.AppendQuotedIdentifier(storedProcedure);
		sPSqlCommand.AppendQuery(" TO ");
		sPSqlCommand.AppendQuotedIdentifier(role);
		session.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void GrantExecuteAccess(string userName, SqlSession session)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("GRANT EXECUTE ");
		sPSqlCommand.AppendQuery(" TO ");
		sPSqlCommand.AppendQuotedIdentifier(userName);
		session.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void GrantTableValuedParameterAccess(string role, string tvp, SqlSession session)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("GRANT EXECUTE ON TYPE::");
		sPSqlCommand.AppendQuotedIdentifier(tvp);
		sPSqlCommand.AppendQuery(" TO ");
		sPSqlCommand.AppendQuotedIdentifier(role);
		session.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void GrantTableSelectAccess(string role, string table, SqlSession session)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("GRANT SELECT ON ");
		sPSqlCommand.AppendQuery(table);
		sPSqlCommand.AppendQuery(" TO ");
		sPSqlCommand.AppendQuery(role);
		session.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void GrantTableFullAccess(string role, string table, SqlSession session)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery("GRANT ALL ON ");
		sPSqlCommand.AppendQuery(table);
		sPSqlCommand.AppendQuery(" TO ");
		sPSqlCommand.AppendQuery(role);
		session.ExecuteNonQuery(sPSqlCommand);
	}

	internal void AddRole(string role)
	{
		AddRole(role, SqlSession);
	}

	internal static void AddRole(string role, SqlSession session)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		if (session.IsSqlAzure)
		{
			ULS.SendTraceTag(1802057520u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL Azure: calling CREATE ROLE instead of sp_addrole");
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "CREATE ROLE {0}", new object[1] { SqlSession.QuoteIdentifier(role) });
		}
		else
		{
			sqlCommand.CommandText = "exec sp_addrole @role";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
		}
		session.ExecuteNonQuery(sqlCommand);
	}

	internal bool ExistsRole(string role)
	{
		return ExistsRole(role, SqlSession);
	}

	internal static bool ExistsRole(string role, SqlSession session)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "\r\n                                    select TOP 1 1\r\n                                    from sys.database_principals\r\n                                    where (type = 'R' or type = 'A')\r\n                                    and name = @role\r\n                                    ";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
		sqlParameter.Value = role;
		using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
		{
			if (sqlDataReader.Read())
			{
				return true;
			}
		}
		return false;
	}

	internal static bool ExistsView(string view, SqlSession session)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "\r\n                                    SELECT TOP 1 1 FROM sys.objects WHERE name = @view\r\n                                         AND OBJECTPROPERTY(object_id, N'IsView') = 1\r\n                                    ";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@view", SqlDbType.NVarChar, 128);
		sqlParameter.Value = view;
		using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
		{
			if (sqlDataReader.Read())
			{
				return true;
			}
		}
		return false;
	}

	internal static bool GetExists(SqlConnectionStringBuilder connectionString)
	{
		return GetExists(connectionString.InitialCatalog, connectionString.ToString());
	}

	internal static bool GetExists(SafeSqlConnectionStringBuilder connectionString)
	{
		return GetExists(connectionString.InitialCatalog, connectionString.ToString());
	}

	private static bool GetExists(string initialCatalog, string connectionString)
	{
		using SqlCommand sqlCommand = new SqlCommand("select @dbid = database_id from sys.databases where name=@DatabaseName");
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = initialCatalog;
		SqlSession masterSessionForProvisioning = SPDatabaseServiceInstance.GetMasterSessionForProvisioning(connectionString);
		masterSessionForProvisioning.ExecuteNonQuery(sqlCommand);
		return DBNull.Value != sqlParameter.Value;
	}

	internal void ConfigurationDatabaseBootstrap(SafeSqlConnectionStringBuilder connectionString)
	{
		m_nonSnapshotConnectionString = connectionString;
		m_nonSnapshotConnectionString.Enlist = false;
		if (!connectionString.IntegratedSecurity)
		{
			Username = connectionString.UserID;
			Password = connectionString.Password;
		}
		m_nonSnapshotSqlSession = SPDatabaseServiceInstance.GetSessionForProvisioning(connectionString.ToString());
	}

	public static void GenerateRandomName(ref SqlConnectionStringBuilder suggestedConnectionString)
	{
		if (GetExists(suggestedConnectionString))
		{
			suggestedConnectionString.InitialCatalog = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				suggestedConnectionString.InitialCatalog,
				Guid.NewGuid().ToString("N")
			});
		}
	}

	protected bool WarnAboutRemoteBlobStorageSettings()
	{
		SPContentDatabase sPContentDatabase = this as SPContentDatabase;
		if (null != sPContentDatabase)
		{
			return sPContentDatabase.RemoteBlobStorageSettings.Installed();
		}
		return false;
	}

	internal static void GetSqlVersion(SqlSession session, out Version version, out bool edition64, out bool sqlexpress, out bool isAzure, out bool isAzureMI)
	{
		version = null;
		edition64 = false;
		sqlexpress = false;
		isAzure = false;
		isAzureMI = false;
		using SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('Edition'), SERVERPROPERTY('EngineEdition')");
		using SqlDataReader sqlDataReader = session.ExecuteReader(command);
		if (sqlDataReader.Read())
		{
			version = new Version(sqlDataReader.GetString(0));
			string text = sqlDataReader.GetString(1);
			int @int = sqlDataReader.GetInt32(2);
			if (@int == 8)
			{
				isAzureMI = true;
				edition64 = true;
			}
			else if (@int == 5 || text == SPConstant.SqlAzureProductName)
			{
				isAzure = true;
				edition64 = true;
			}
			else
			{
				edition64 = text.IndexOf("64-bit", StringComparison.OrdinalIgnoreCase) != -1;
			}
			sqlexpress = text.IndexOf("Express Edition", StringComparison.OrdinalIgnoreCase) != -1;
		}
	}

	internal ulong GetSizeInMB()
	{
		double dbSize = 0.0;
		double unusedSpace = 0.0;
		GetDatabaseSpaceInMB(this, out dbSize, out unusedSpace);
		return Convert.ToUInt64(dbSize - unusedSpace);
	}

	internal static RefreshPerformanceMetricsResult RefreshPerformanceMetrics(ref DateTime lastRefresh, ref double utilization, ref int inRefresh, TimeSpan refreshInterval, SqlSession sqlSession, MetricsLevel metricsLevel)
	{
		string text = string.Empty;
		if (lastRefresh > DateTime.UtcNow.Subtract(refreshInterval))
		{
			return RefreshPerformanceMetricsResult.RefreshTooSoon;
		}
		if (Interlocked.CompareExchange(ref inRefresh, 1, inRefresh) == 1)
		{
			return RefreshPerformanceMetricsResult.RefreshInProgress;
		}
		if (SPKillSwitch.IsActivated(SPDatabaseServiceInstance.SQLAzurePoolUtilizationKillSwitch, "2018/06/06", "SQLAzurePoolUtilizationKillSwitch"))
		{
			return RefreshPerformanceMetricsResult.Success;
		}
		try
		{
			text = SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString);
			ULS.SendTraceTag(24700042u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Refreshing Database performance metrics for {0}.", text);
			using SqlCommand sqlCommand = new SqlCommand("select top 1 end_time,  avg_cpu_percent,  avg_data_io_percent,  avg_log_write_percent,  max_worker_percent,  max_session_percent from " + ((metricsLevel == MetricsLevel.Database) ? "sys.dm_db_resource_stats" : "sys.elastic_pool_resource_stats") + " order by end_time desc");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				DateTime dateTime = sqlDataReader.GetDateTime(0);
				if (dateTime < DateTime.UtcNow.AddMinutes(-10.0))
				{
					return RefreshPerformanceMetricsResult.DatabaseIsStale;
				}
				double num = (double)sqlDataReader.GetDecimal(1);
				double num2 = (double)sqlDataReader.GetDecimal(2);
				double num3 = (double)sqlDataReader.GetDecimal(3);
				double num4 = (double)sqlDataReader.GetDecimal(4);
				double num5 = (double)sqlDataReader.GetDecimal(5);
				utilization = Math.Max(num3, Math.Max(num, num2));
				ULSTraceLevel level = ((utilization > 50.0) ? ULSTraceLevel.High : ULSTraceLevel.Medium);
				ULS.SendTraceTag(24700043u, ULSCat.msoulscat_WSS_Database, level, "Database utilization for {0}: CPU={1}% IO={2}% LogWrites={3}% Worker={4}%  Session={5}% of capacity.", text, num, num2, num3, num4, num5);
			}
			else
			{
				utilization = 0.0;
			}
			lastRefresh = DateTime.UtcNow;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24700044u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to refresh database utilization for {0}. {1}", text, ex.Message);
			utilization = 0.0;
			lastRefresh = DateTime.UtcNow;
			return RefreshPerformanceMetricsResult.Failure;
		}
		finally
		{
			inRefresh = 0;
		}
		return RefreshPerformanceMetricsResult.Success;
	}

	private static void EnsureSqlDatabase(SafeSqlConnectionStringBuilder connectionString, SqlAzureDatabaseSku sqlAzureOptions)
	{
		ULS.SendTraceTag(930362983u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Ensuring that the {0} database exists . . .", new object[1] { connectionString.InitialCatalog }));
		SqlSession masterSessionForProvisioning = SPDatabaseServiceInstance.GetMasterSessionForProvisioning(connectionString.ToString());
		if (SPFarm.Local != null)
		{
			SPDatabaseService value = SPFarm.Local.Services.GetValue<SPDatabaseService>();
			masterSessionForProvisioning.MinimumCommandTimeout = value.CommandTimeout;
		}
		if (!SPManager.SqlServerMinimumVersion(masterSessionForProvisioning, out var _, out var _, out var _, out var _, out var isAzure, out var message))
		{
			ULSEvent.eventWSSUnsupportedSQLVersion.Send(message);
			throw new SPException(message);
		}
		using (SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('collation')"))
		{
			using SqlDataReader sqlDataReader = masterSessionForProvisioning.ExecuteReader(command, CommandBehavior.CloseConnection);
			sqlDataReader.Read();
			string text = sqlDataReader.GetString(0);
			if (Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(text, SPConstants.ServerCollationPart1) != -1)
			{
				Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(text, SPConstants.ServerCollationPart2);
				_ = -1;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(text, "_CS") != -1 || Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(text, "_BIN") != -1)
			{
				ULSEvent.eventWSSWrongCollation.Send(connectionString.DataSource, SPConstants.ServerCollationPart1 + "_*_" + SPConstants.ServerCollationPart2);
				throw new SPException(SPResource.GetString("InvalidServerCollation", text));
			}
		}
		if (GetExists(connectionString))
		{
			ULS.SendTraceTag(930362987u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The {0} database exists.  Now ensuring that it is ready for provisioning.", new object[1] { connectionString.InitialCatalog }));
			using SqlCommand sqlCommand = new SqlCommand("SELECT DATABASEPROPERTYEX( @database, 'Collation' ) AS Database_Default_Collation");
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@database", SqlDbType.NVarChar, 128).Value = connectionString.InitialCatalog;
			SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(connectionString);
			using SqlDataReader sqlDataReader2 = sessionForProvisioning.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (IsEmpty(sessionForProvisioning))
			{
				ULS.SendTraceTag(930362988u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "{0} is a clean, existing database.", new object[1] { connectionString.InitialCatalog }));
				sqlDataReader2.Read();
				string str = sqlDataReader2.GetString(0);
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(str, SPConstants.DatabaseCollation))
				{
					ULSEvent.eventWSSWrongCollation.Send(connectionString.DataSource + "\\" + connectionString.InitialCatalog, SPConstants.DatabaseCollation);
					throw new SPInvalidCollationException(SPConstants.DatabaseCollation);
				}
				return;
			}
			ULSEvent.eventWSSUncleanDatabase.Send(connectionString.InitialCatalog, connectionString.DataSource);
			throw new SPUncleanDatabaseException(connectionString.InitialCatalog, connectionString.DataSource);
		}
		ULS.SendTraceTag(930362991u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The {0} database does not exist.  It will now be created.", new object[1] { connectionString.InitialCatalog }));
		string text2 = string.Format(CultureInfo.InvariantCulture, "create database {0} COLLATE {1} ", new object[2]
		{
			SqlSession.QuoteIdentifier(connectionString.InitialCatalog),
			SPConstants.DatabaseCollation
		});
		string text3 = text2;
		bool flag = false;
		if (isAzure)
		{
			text3 += "(MAXSIZE  = 150GB) ";
			text2 = ((sqlAzureOptions != null && !SPKillSwitch.IsActivated(DontUseSqlAzureDbOptions, "9/20/2017", "Don't use SqlAzure DB options")) ? (text2 + string.Format(CultureInfo.InvariantCulture, "(MAXSIZE  = {0}GB, EDITION='{1}', SERVICE_OBJECTIVE= '{2}') ", new object[3] { sqlAzureOptions.MaxGBSize, sqlAzureOptions.Edition, sqlAzureOptions.SLO })) : (text2 + "(MAXSIZE  = 400GB, EDITION='Premium') "));
		}
		using (SqlCommand sqlCommand2 = new SqlCommand(text2))
		{
			int num = 0;
			sqlCommand2.CommandType = CommandType.Text;
			while (true)
			{
				try
				{
					masterSessionForProvisioning.ExecuteNonQuery(sqlCommand2);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 1807 && num++ < MaxRetryCountForDatabaseCreation && !GetExists(connectionString))
					{
						ULS.SendTraceTag(5833537u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to create {0} database. Exception detail: {1}. Start to retry [RetryCount={2}]", new object[3] { connectionString.InitialCatalog, ex.Message, num }));
						continue;
					}
					if (isAzure)
					{
						flag = true;
						ULS.SendTraceTag(7383067u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to create {0} database as Premium azure db. Exception detail: {1}. Need to retry with basic Azure", new object[2] { connectionString.InitialCatalog, ex.Message }));
						break;
					}
					throw;
				}
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		using SqlCommand sqlCommand3 = new SqlCommand(text3);
		int num2 = 0;
		sqlCommand3.CommandType = CommandType.Text;
		while (true)
		{
			try
			{
				masterSessionForProvisioning.ExecuteNonQuery(sqlCommand3);
				break;
			}
			catch (SqlException ex2)
			{
				if (ex2.Number == 1807 && num2++ < MaxRetryCountForDatabaseCreation && !GetExists(connectionString))
				{
					ULS.SendTraceTag(7383068u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to create {0} database. Exception detail: {1}. Start to retry [RetryCount={2}]", new object[3] { connectionString.InitialCatalog, ex2.Message, num2 }));
					continue;
				}
				throw;
			}
		}
	}

	internal bool TableExists(string name)
	{
		return TableExists(name, SqlSession);
	}

	internal static bool TableExists(string name, SqlSession session)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (session == null)
		{
			throw new ArgumentNullException("session");
		}
		bool result = false;
		string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(*) FROM dbo.sysobjects WHERE id = object_id(N'[dbo].{0}') AND OBJECTPROPERTY(id, N'IsTable') = 1", new object[1] { SqlSession.QuoteIdentifier(name) });
		using (SqlCommand command = new SqlCommand(cmdText))
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				result = 1 == sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	private double UpdateUtilization(SqlSession sqlSession)
	{
		if (m_IsSqlAzure && EnablePerformanceMonitoring)
		{
			RefreshPerformanceMetrics(ref m_LastBusyRefresh, ref m_Utilization, ref m_InUtilizationRefresh, PerformanceMetricsRefreshInterval, sqlSession, MetricsLevel.Database);
			m_Utilization = Math.Max(m_Utilization, ServiceInstance.Utilization);
		}
		else
		{
			m_Utilization = 0.0;
		}
		return m_Utilization;
	}

	internal void SetIsSqlAzure(bool flag)
	{
		m_IsSqlAzure = flag;
		m_IsSqlAzureSet = true;
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		bool result = true;
		if (m_SqlBackup != null)
		{
			result = m_SqlBackup.Abort();
		}
		return result;
	}

	public virtual bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		m_SqlBackup = new SPSqlBackupHelper(info, ConnectionString.DataSource, ConnectionString.InitialCatalog, ConnectionString.UserID, ConnectionString.Password);
		if (!BackupTimeoutOverride.HasValue)
		{
			m_SqlBackup.CalculateTimeout((int)GetSizeInMB());
		}
		else
		{
			m_SqlBackup.CalculateTimeout((int)BackupTimeoutOverride.Value.TotalSeconds);
		}
		info.SetParameter("ServerId", Server.Id);
		info.SetParameter("InstanceId", ServiceInstance.Id);
		return true;
	}

	public virtual bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (WarnAboutRemoteBlobStorageSettings())
		{
			info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RemoteBlobStorageProviderConfigured"));
		}
		bool flag = true;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				return m_SqlBackup.Run(info);
			}
		}
		catch
		{
			throw;
		}
	}

	public virtual bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (info.CurrentProgress != 100 && !info.IsFailure)
		{
			info.CurrentProgress = 100;
		}
		return true;
	}

	public virtual bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (info.Initializing)
		{
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPServer");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = SPResource.GetString("RestoreNewDatabaseServerName");
				parameterObject.ForceInputLtr = true;
			}
			parameterObject = info.GetParameterObject("SPName");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = SPResource.GetString("RestoreNewDatabaseName");
			}
			parameterObject = info.GetParameterObject("SPInternalLogLocation");
			if (parameterObject != null)
			{
				parameterObject.InputDescription = SPResource.GetString("RestoreNewLogFileLocation");
				parameterObject.ForceInputLtr = true;
			}
			parameterObject = info.GetParameterObject("SqlFilegroups");
			if (parameterObject != null)
			{
				int num = int.Parse(parameterObject.Value, CultureInfo.InvariantCulture);
				if (num > 0 && num < 20)
				{
					for (int i = 0; i < num; i++)
					{
						parameterObject = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlPhysicalFile{0}", new object[1] { i }));
						if (parameterObject != null)
						{
							parameterObject.InputDescription = SPResource.GetString("RestoreNewFileGroupLocation");
							parameterObject.ForceInputLtr = true;
						}
					}
				}
			}
			parameterObject = info.GetParameterObject("SqlFileStreams");
			if (parameterObject != null)
			{
				int num2 = int.Parse(parameterObject.Value, CultureInfo.InvariantCulture);
				if (num2 > 0 && num2 < 20)
				{
					for (int j = 0; j < num2; j++)
					{
						parameterObject = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamPhysicalFile{0}", new object[1] { j }));
						if (parameterObject != null)
						{
							parameterObject.InputDescription = SPResource.GetString("RestoreNewFileStreamLocation");
							parameterObject.ForceInputLtr = true;
						}
					}
				}
			}
		}
		m_SqlBackup = new SPSqlRestoreHelper(info);
		return true;
	}

	internal SPDatabaseServiceInstance EnsureServerandServiceInstance(string serverName, string username, string password, bool bSetDB)
	{
		bool bIsSQLAzure = false;
		SPDatabaseServiceInstance.ValidateDatabaseServer(serverName, username, password, out bIsSQLAzure);
		return EnsureServerandServiceInstance(serverName, username, password, bSetDB, bIsSQLAzure, bEnsureInstance: true);
	}

	internal SPDatabaseServiceInstance EnsureServerandServiceInstance(string serverName, string username, string password, bool bSetDB, bool bIsSqlAzure, bool bEnsureInstance)
	{
		SPSqlConnectionString.SplitServerAndInstance(serverName, out var server, out var instance);
		SPServer sPServer = base.Farm.Servers[server];
		if (sPServer == null)
		{
			sPServer = new SPServer(server);
			sPServer.IsSqlAzure = bIsSqlAzure;
			base.Farm.Servers.Ensure(sPServer);
		}
		SPDatabaseServiceInstance sPDatabaseServiceInstance = sPServer.ServiceInstances.GetValue<SPDatabaseServiceInstance>(instance);
		if (sPDatabaseServiceInstance == null)
		{
			sPDatabaseServiceInstance = new SPDatabaseServiceInstance(instance, sPServer, base.Farm.Services.GetValue<SPDatabaseService>());
			if (!string.IsNullOrEmpty(username))
			{
				if (sPDatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
				{
					sPDatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
					sPDatabaseServiceInstance.EnsurePermissionsOnUpdate = bEnsureInstance;
					sPDatabaseServiceInstance.Update();
				}
				sPDatabaseServiceInstance.SecureDBCredential.Username = username;
				sPDatabaseServiceInstance.SecureDBCredential.Password = (string.IsNullOrEmpty(password) ? string.Empty : password);
			}
			sPDatabaseServiceInstance.EnsurePermissionsOnUpdate = bEnsureInstance;
			sPDatabaseServiceInstance = (SPDatabaseServiceInstance)sPServer.ServiceInstances.Ensure(sPDatabaseServiceInstance);
		}
		if (bSetDB)
		{
			base.ParentId = sPDatabaseServiceInstance.Id;
			if (!string.IsNullOrEmpty(username))
			{
				if ((!string.IsNullOrEmpty(Username) || !string.IsNullOrEmpty(username)) && !string.Equals(Username, username))
				{
					Username = username;
				}
				if (!string.IsNullOrEmpty(Username) && (!string.IsNullOrEmpty(Password) || !string.IsNullOrEmpty(password)) && !string.Equals(Password, password))
				{
					Password = password;
				}
			}
		}
		sPDatabaseServiceInstance.EnsurePermissionsOnUpdate = bEnsureInstance;
		return sPDatabaseServiceInstance;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		bool result = true;
		SqlConnection.ClearAllPools();
		string parameter = info.GetParameter("IsAdministrationContentDatabase");
		if (string.IsNullOrEmpty(parameter) || parameter != "true")
		{
			result = m_SqlBackup.Run(info);
		}
		if (info.RestoreMethod == SPRestoreMethodType.New)
		{
			info.Rename();
		}
		try
		{
			Update(ensure: true);
		}
		catch
		{
			SPContentDatabase sPContentDatabase = SPFarm.Local.GetObject(base.Id) as SPContentDatabase;
			if (sPContentDatabase != null)
			{
				SetVersion(sPContentDatabase.Version);
			}
			Update(ensure: true);
		}
		VerifyRestoreStatus(info);
		if (info.BackupRestore is SPRestore { RestoreMethod: SPRestoreMethodType.New } sPRestore && sPRestore.RestoreSettings.RestoreEntireFarm)
		{
			SPRestore.UpdatePersistedObjectParentId(SPFarm.Local, this);
		}
		return result;
	}

	internal bool VerifyRestoreStatus(SPBackupRestoreInformation info)
	{
		string parameter = info.GetParameter("IsRestoreVerified");
		if (parameter != null && parameter.Length > 0 && parameter.Equals("true"))
		{
			return true;
		}
		SPSqlRestoreHelper sPSqlRestoreHelper = SqlBackupRestoreHelper as SPSqlRestoreHelper;
		info.Log(DeploymentLogSeverity.Verbose, SPResource.GetString("RestoreVerifyDatabase"));
		bool flag = sPSqlRestoreHelper.IsRestoreComplete();
		for (int i = 1; i < 5; i++)
		{
			if (flag)
			{
				break;
			}
			info.Log(DeploymentLogSeverity.Debug, "Connection " + (i + 1) + ".");
			Thread.Sleep(15000);
			flag = sPSqlRestoreHelper.IsRestoreComplete();
		}
		if (!flag)
		{
			info.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RestoreCannotVerifyDatabase"));
			info.SetParameter("IsRestoreVerified", "false");
		}
		else
		{
			info.Log(DeploymentLogSeverity.Verbose, SPResource.GetString("RestoreDatabaseVerified"));
			info.SetParameter("IsRestoreVerified", "true");
		}
		return flag;
	}

	public virtual bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (VerifyRestoreStatus(info) && info.CurrentProgress != 100)
		{
			info.CurrentProgress = 100;
		}
		if (WarnAboutRemoteBlobStorageSettings())
		{
			info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RemoteBlobStorageProviderConfigured"));
		}
		return true;
	}

	public virtual void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", TypeName);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
	}

	internal void DropRoleMemberOfDBOwner(string schemaName)
	{
		SPDatabaseSequence.DropRoleMemberOfDBOwner(SqlSession, SPLog.GetInstance(GetType()), schemaName);
	}

	protected internal virtual void CleanupAfterMount()
	{
		if (!IsReadOnly)
		{
			DropRoleMemberOfDBOwner("dbo");
		}
	}

	internal virtual void CleanupAfterMount(string schemaName)
	{
		if (!IsReadOnly)
		{
			DropRoleMemberOfDBOwner(schemaName);
		}
		if (m_AzureDBProvUsername != null)
		{
			m_AzureDBProvUsername = null;
			m_AzureDBProvPassword = null;
			InvalidateConnectionString();
		}
	}

	private void DeletePartitionDataForExtension(Guid partitionId, bool isSubscription, SPContentDatabaseExtension extension, SqlSession cleanupSession)
	{
		if (extension == null)
		{
			throw new ArgumentNullException("extension");
		}
		if (cleanupSession == null)
		{
			throw new ArgumentNullException("cleanupSession");
		}
		using (new SPMonitoredScope("DeletePartitionDataForExtension: Cleaning up partially migrated data"))
		{
			string text = (isSubscription ? extension.SiteSubscriptionDeletionStoredProcedureName : extension.SiteDeletionStoredProcedureName);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(5779806u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "No deletion stored procedure defined for extension {0}", extension.ToString());
				return;
			}
			string parameterName = (isSubscription ? "SiteSubscriptionId" : "SiteID");
			using SqlCommand sqlCommand = new SqlCommand(text);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter(parameterName, partitionId));
			cleanupSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public static bool AreDatabasesOnTheSameServer(SPDatabase sourceDatabase, SPDatabase targetDatabase)
	{
		List<Guid> list = new List<Guid>();
		list.Add(sourceDatabase.ServiceInstance.Id);
		if (sourceDatabase.FailoverServiceInstance != null)
		{
			list.Add(sourceDatabase.FailoverServiceInstance.Id);
		}
		Guid id = targetDatabase.ServiceInstance.Id;
		if (targetDatabase.FailoverServiceInstance != null)
		{
			id = targetDatabase.FailoverServiceInstance.Id;
		}
		if (!list.Contains(targetDatabase.ServiceInstance.Id) && !list.Contains(id))
		{
			return false;
		}
		return true;
	}

	private bool VerifyLinkedServer(SqlSession targetSqlSession, string sourceServerInstance)
	{
		ULS.SendTraceTag(5309524u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Testing linked server existence for server instance '{0}'.", sourceServerInstance);
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "sp_testlinkedserver";
				sqlCommand.Parameters.AddWithValue("servername", sourceServerInstance);
				targetSqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(5309525u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Linked server check passed for server instance '{0}'.", sourceServerInstance);
			return true;
		}
		catch (SqlException ex)
		{
			if (ex.Number == 7202 || ex.Number == 7411)
			{
				ULS.SendTraceTag(5309526u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Linked server check failed for server instance '{0}'.", sourceServerInstance);
				return false;
			}
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(5309527u, ULSCat.msoulscat_WSS_Database, ex2, "Linked server check failed for server instance '{0}'.", sourceServerInstance);
			throw;
		}
	}

	internal static void ValidateAzureDatabaseConnection(SPDatabase db, string strDatabaseUsername, string securepassword)
	{
		bool flag = false;
		if (db == null || !db.IsSqlAzure)
		{
			throw new SPException("Only Support SQL Azure");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.InitialCatalog = db.Name;
		sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(db.Server.Name, db.ServiceInstance.Name);
		if (!string.IsNullOrEmpty(strDatabaseUsername) && !string.IsNullOrEmpty(securepassword))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = strDatabaseUsername;
			sqlConnectionStringBuilder.Password = securepassword;
			try
			{
				SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(sqlConnectionStringBuilder);
				using (SqlCommand command = new SqlCommand("select 1"))
				{
					using SqlDataReader sqlDataReader = sessionForProvisioning.ExecuteReader(command);
					if (sqlDataReader.Read())
					{
						flag = 1 == sqlDataReader.GetInt32(0);
					}
				}
				if (!flag)
				{
					throw new SPException("Cannot read from db,something is wrong");
				}
				return;
			}
			catch (Exception ex)
			{
				string strMessage = SPResource.GetString("InvalidDatabaseServerWithUser", db.Server.Name + "/" + db.Name, strDatabaseUsername, ex.Message);
				throw new SPException(strMessage);
			}
		}
		throw new SPException("need to provide and password");
	}

	internal void Copy(string targetDatabaseConnectionString, bool useParallelCopy, bool validateChecksumOOB)
	{
		if (!IsReadOnly)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "source database {0} is not readonly.", new object[1] { Name });
			ULS.SendTraceTag(8180230u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SqlSession.ConnectionString);
		sqlConnectionStringBuilder.PacketSize = 32767;
		SqlSession session = new SqlSession(sqlConnectionStringBuilder.ConnectionString);
		ISPDatabaseCopyDBHelper sourceDBHelper = SPDatabaseCopy.CreateCopyDBHelper(session);
		SqlSession session2 = new SqlSession(targetDatabaseConnectionString);
		ISPDatabaseCopyDBHelper targetDBHelper = SPDatabaseCopy.CreateCopyDBHelper(session2);
		SPDatabaseCopy sPDatabaseCopy = new SPDatabaseCopy(sourceDBHelper, targetDBHelper, compareDatabaseObjects: false);
		using (new SPMonitoredScope("SPDatabase.Copy"))
		{
			sPDatabaseCopy.CopyDatabase(useParallelCopy, validateChecksumOOB);
		}
	}

	internal IEnumerable<ISchemaComparisonResult> CompareSchema(SPDatabase other, bool compareDatabaseObjects)
	{
		ISPDatabaseCopyDBHelper sourceDBHelper = SPDatabaseCopy.CreateCopyDBHelper(SqlSession);
		ISPDatabaseCopyDBHelper targetDBHelper = SPDatabaseCopy.CreateCopyDBHelper(other.SqlSession);
		SPDatabaseCopy sPDatabaseCopy = new SPDatabaseCopy(sourceDBHelper, targetDBHelper, compareDatabaseObjects);
		using (new SPMonitoredScope("SPDatabase.CompareSchema"))
		{
			return sPDatabaseCopy.CompareSchema();
		}
	}
}
