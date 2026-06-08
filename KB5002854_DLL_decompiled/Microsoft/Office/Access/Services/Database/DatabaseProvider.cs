using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using Microsoft.Office.Access.Services.Database.GeoReplication;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class DatabaseProvider
{
	internal class DatabaseProviderWithStorage : DatabaseProvider
	{
		private DatabaseProvider m_hostDatabaseProvider;

		private IDatabaseStorage m_databaseStorage;

		internal IDatabaseStorage Storage
		{
			get
			{
				if (m_databaseStorage == null)
				{
					m_databaseStorage = DatabaseStorageFactory.Create(DatabaseStorageType.Cold);
				}
				return m_databaseStorage;
			}
		}

		internal string StorageId => DatabaseStorage.GetStorageId(m_databaseContext);

		public DatabaseProviderWithStorage(DatabaseProvider databaseProvider, IDatabaseStorage storage = null)
			: base(databaseProvider.m_databaseContext, databaseProvider.m_databaseConfiguration)
		{
			m_hostDatabaseProvider = databaseProvider;
			m_databaseStorage = storage;
		}

		public override ProvisionedDatabaseContext ProvisionDatabase(Stream dacStream)
		{
			return m_hostDatabaseProvider.ProvisionDatabase(dacStream);
		}

		public override void UnprovisionDatabase(bool dropLogin, DateTime? cutoffDate)
		{
			m_hostDatabaseProvider.UnprovisionDatabase(dropLogin, cutoffDate);
			Storage.Recycle(StorageId);
		}

		protected override void RecycleDatabaseInternal(string recycledDatabaseName)
		{
			m_hostDatabaseProvider.RecycleDatabaseInternal(recycledDatabaseName);
			ApplicationHost.QueueUserWorkItem(delegate
			{
				try
				{
					IDatabaseConfiguration databaseConfiguration = new DatabaseConfiguration(m_databaseConfiguration, recycledDatabaseName, m_databaseConfiguration.LocaleId);
					using IDatabaseStorageHost databaseStorageHost = BlankDatabaseHost.Create(Storage, databaseConfiguration, m_databaseContext);
					databaseStorageHost.UpdateStorageState();
					if (databaseStorageHost.StorageState == DatabaseStorageState.Active)
					{
						databaseStorageHost.SetAsCold();
					}
					if (databaseStorageHost.IsCold())
					{
						ULS.SendTraceTag(23978563u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProviderWithStorage.RecycleDatabase: Recycled database is no longer archived into cold storage.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6821145u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseProviderWithStorage.RecycleDatabase: Failed to archive recycled database. Exception: {{{0}}}.", ex);
				}
			}, null);
		}

		public override void RestoreDatabase()
		{
			try
			{
				m_hostDatabaseProvider.RestoreDatabase();
			}
			catch (DatabaseProviderException)
			{
				if (Storage.Exists(StorageId))
				{
					ULS.SendTraceTag(4760274u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProviderWithColdStorage.RestoreDatabase: Restoring the database from storage");
					RestoreDatabaseFromStorage();
					return;
				}
				throw;
			}
		}

		public override byte CheckCopyStatus(DatabaseContext destinationDatabase)
		{
			return m_hostDatabaseProvider.CheckCopyStatus(destinationDatabase);
		}

		public override void RenameDatabase(string newDatabaseName)
		{
			m_hostDatabaseProvider.RenameDatabase(newDatabaseName);
		}

		public override void SetReadWrite(DatabaseReadWriteState readWrite)
		{
			RestoreDatabaseFromStorage();
			m_hostDatabaseProvider.SetReadWrite(readWrite);
		}

		public override bool DatabaseExists()
		{
			return m_hostDatabaseProvider.DatabaseExists();
		}

		public override void UpdateDatabaseConfiguration(string databaseSize)
		{
			RestoreDatabaseFromStorage();
			m_hostDatabaseProvider.UpdateDatabaseConfiguration(databaseSize);
		}

		public override void ExecuteDacIncrementalUpgrade(string loginName, Stream dacStream)
		{
			RestoreDatabaseFromStorage();
			m_hostDatabaseProvider.ExecuteDacIncrementalUpgrade(loginName, dacStream);
		}

		protected override ProvisionedDatabaseContext CopyDatabaseInternal(DatabaseContext originalDatabaseContext, string copyDatabaseName)
		{
			RestoreDatabaseFromStorage();
			return m_hostDatabaseProvider.CopyDatabaseInternal(originalDatabaseContext, copyDatabaseName);
		}

		private void RestoreDatabaseFromStorage()
		{
			using IDatabaseStorageHost databaseStorageHost = BlankDatabaseHost.Create(Storage, m_databaseConfiguration, m_databaseContext);
			databaseStorageHost.Activate(asyncRestore: false);
		}
	}

	private class SqlAzureDatabaseProvider : DatabaseProvider
	{
		private static readonly string CopyDatabaseScript = SqlUtil.ReadSqlScript("SqlAzureCopyDatabase.sql");

		private static readonly string CheckCopyStatusScript = SqlUtil.ReadSqlScript("SqlAzureCheckCopyStatus.sql");

		internal SqlAzureDatabaseProvider(DatabaseContext databaseContext, DatabaseConfiguration databaseConfiguration)
			: base(databaseContext, databaseConfiguration)
		{
		}

		public override byte CheckCopyStatus(DatabaseContext destinationDatabase)
		{
			ULS.SendTraceTag(4002524u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabaseProvider.CheckCopyStatus: Begin. Source: {0}; Destination: {1}.", m_databaseContext.DatabaseName, destinationDatabase.DatabaseName);
			ValidateDatabaseContext(destinationDatabase);
			int num = 0;
			using (ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnectionForDatabaseManagement(destinationDatabase))
			{
				using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Format(CheckCopyStatusScript, SqlString.Value(destinationDatabase.DatabaseName));
				num = (int)secureSqlCommand.ExecuteScalarLogged();
			}
			ULS.SendTraceTag(4002525u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabaseProvider.CheckCopyStatus: End. Source: {0}; Destination: {1}; CopyStatus: {2}.", m_databaseContext.DatabaseName, destinationDatabase.DatabaseName, num);
			return (byte)num;
		}

		protected override ProvisionedDatabaseContext CopyDatabaseInternal(DatabaseContext originalDatabaseContext, string copyDatabaseName)
		{
			ULS.SendTraceTag(4002531u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabaseProvider.CopyDatabaseInternal: Database: {0}; CopyDatabaseName: {1}.", originalDatabaseContext.DatabaseName, copyDatabaseName);
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnectionForDatabaseManagement(originalDatabaseContext);
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(elevatedSqlConnectionScope.Connection);
			SqlString script = SqlString.Format(CopyDatabaseScript, SqlString.Identifier(copyDatabaseName), SqlString.Identifier(originalDatabaseContext.DatabaseName));
			sqlScriptBatcher.ExecuteScript(script);
			DatabaseContext databaseContext = new DatabaseContext(originalDatabaseContext.Server, copyDatabaseName, originalDatabaseContext.PackageSource, originalDatabaseContext.PackageType, null, originalDatabaseContext.InstallationLocaleId, Guid.Empty, Guid.Empty, Guid.Empty, null, originalDatabaseContext.DatabaseSize);
			return new ProvisionedDatabaseContext(databaseContext, null, null, AccessAccount);
		}
	}

	private class SqlAzureWithGeoReplicaDatabaseProvider : SqlAzureDatabaseProvider
	{
		internal SqlAzureWithGeoReplicaDatabaseProvider(DatabaseContext databaseContext, DatabaseConfiguration databaseConfiguration)
			: base(databaseContext, databaseConfiguration)
		{
		}

		internal override void ProvisionDatabase(IServer server, Stream dacStream, NetworkCredential dboCredential, NetworkCredential customCredential)
		{
			base.ProvisionDatabase(server, dacStream, dboCredential, customCredential);
			EnsureLoginsOnSecondaryServer(server, dboCredential, customCredential);
			ApplicationHost.QueueUserWorkItem(Manager.TryStartReplicatingExistingDatabaseAsync, new Manager.DatabaseConfigurationParametersForAsyncOperation(m_databaseConfiguration, "ProvisionDatabase"));
		}

		public void FinishDatabaseSync(DateTime? cutoffDate)
		{
			ULS.SendTraceTag(7169377u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.FinishDatabaseSync: Begin. Database: {0}; CutoffDate: {1}.", m_databaseConfiguration.DatabaseName, cutoffDate);
			using IServer server = ServerFactory.Create(m_databaseConfiguration);
			if (GetAllDatabases(server.SecondaryServer, base.DatabaseName, cutoffDate).Count > 0)
			{
				ULS.SendTraceTag(7169378u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.FinishDatabaseSync: Found recovery database for {0}. Wait for copy to complete.", m_databaseConfiguration.DatabaseName);
				foreach (DatabaseConfiguration allDatabase in GetAllDatabases(server, base.DatabaseName, cutoffDate))
				{
					Manager.WaitForReplicaSync(allDatabase, ApplicationHost.SessionHost.Settings.RecoveryPointObjective);
				}
			}
			else
			{
				ULS.SendTraceTag(7169379u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.FinishDatabaseSync: No recovery database for {0}. Do not wait for copy to complete.", m_databaseConfiguration.DatabaseName);
			}
			ULS.SendTraceTag(7169408u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.FinishDatabaseSync: End. Database: {0}; CutoffDate: {1}.", m_databaseConfiguration.DatabaseName, cutoffDate);
		}

		public override void UnprovisionDatabase(bool dropLogin, DateTime? cutoffDate)
		{
			ULS.SendTraceTag(4002560u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.UnprovisionDatabase: Begin. Database: {0}; DropLogin: {1}; CutoffDate: {2}.", m_databaseContext.DatabaseName, dropLogin, cutoffDate);
			if (new AccessFeature(AccessFeatureId.AccessDRWaitBeforeDelete).IsFeatureFlighted())
			{
				FinishDatabaseSync(cutoffDate);
			}
			base.UnprovisionDatabase(dropLogin, cutoffDate);
			UnprovisionDatabaseInternal(m_databaseConfiguration.GetSecondaryDatabaseConfiguration(), dropLogin, cutoffDate);
			ULS.SendTraceTag(4002561u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.UnprovisionDatabase: End. Database: {0}; DropLogin: {1}; CutoffDate: {2}.", m_databaseContext.DatabaseName, dropLogin, cutoffDate);
		}

		public override byte CheckCopyStatus(DatabaseContext destinationDatabase)
		{
			ULS.SendTraceTag(4002562u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.CheckCopyStatus: Begin. Source: {0}; Destination: {1}.", m_databaseContext.DatabaseName, destinationDatabase.DatabaseName);
			int num = base.CheckCopyStatus(destinationDatabase);
			if (num == 100)
			{
				IDatabaseConfiguration configuration = new DatabaseConfiguration(destinationDatabase);
				Manager.StartReplicatingExistingDatabase(configuration);
				Manager.WaitForReplicaSync(configuration, ApplicationHost.SessionHost.Settings.RecoveryPointObjective);
			}
			ULS.SendTraceTag(4002563u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.CheckCopyStatus: End. Source: {0}; Destination: {1}; CopyStatus.", m_databaseContext.DatabaseName, destinationDatabase.DatabaseName, num);
			return (byte)num;
		}

		public override void RenameDatabase(string newDatabaseName)
		{
			ULS.SendTraceTag(4002564u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.RenameDatabase: Begin. Database: {0}; NewDatabaseName: {1}.", m_databaseContext.DatabaseName, newDatabaseName);
			ULS.SendTraceTag(4002565u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Dropping replica for rename.");
			if (new AccessFeature(AccessFeatureId.AccessDRWaitBeforeDelete).IsFeatureFlighted())
			{
				FinishDatabaseSync(null);
			}
			Manager.StopReplication(m_databaseConfiguration, forcedTermination: true);
			IDatabaseConfiguration secondaryDatabaseConfiguration = m_databaseConfiguration.GetSecondaryDatabaseConfiguration();
			using (IServer server = ServerFactory.Create(secondaryDatabaseConfiguration))
			{
				server.Databases.Delete(secondaryDatabaseConfiguration.DatabaseName);
			}
			base.RenameDatabase(newDatabaseName);
			if (newDatabaseName.StartsWith("db_", StringComparison.Ordinal))
			{
				ULS.SendTraceTag(4002566u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Creating replica after database '{0}' was renamed to the original name '{1}'.", m_databaseContext.DatabaseName, newDatabaseName);
				DatabaseContext databaseContext = new DatabaseContext(m_databaseContext.Server, newDatabaseName, m_databaseContext.PackageSource, m_databaseContext.PackageType, m_databaseContext.Collation, m_databaseContext.InstallationLocaleId, m_databaseContext.SiteId, m_databaseContext.SiteSubscriptionId, m_databaseContext.AppInstanceId, m_databaseContext.TimeZone, m_databaseContext.DatabaseSize);
				DatabaseConfiguration configuration = new DatabaseConfiguration(databaseContext);
				Manager.StartReplicatingExistingDatabase(configuration);
				Manager.WaitForReplicaSync(configuration, ApplicationHost.SessionHost.Settings.RecoveryPointObjective);
			}
			ULS.SendTraceTag(4002567u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.RenameDatabase: End. Database: {0}; NewDatabaseName: {1}.", m_databaseContext.DatabaseName, newDatabaseName);
		}

		public override bool DatabaseExists()
		{
			ULS.SendTraceTag(4002568u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.DatabaseExists: Database='{0}'. Start.", m_databaseContext.DatabaseName);
			bool flag = base.DatabaseExists();
			if (!flag)
			{
				ULS.SendTraceTag(4002569u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.DatabaseExists: Database='{0}' was not found in the primary server. Checking in the secondary server", m_databaseContext.DatabaseName);
				IDatabaseConfiguration secondaryDatabaseConfiguration = m_databaseConfiguration.GetSecondaryDatabaseConfiguration();
				using IServer server = ServerFactory.Create(secondaryDatabaseConfiguration);
				flag = server.Databases.Exists(secondaryDatabaseConfiguration.DatabaseName);
			}
			ULS.SendTraceTag(4002570u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureWithGeoReplicaDatabaseProvider.DatabaseExists: Database='{0}'; Exists='{1}'.", m_databaseContext.DatabaseName, flag);
			return flag;
		}

		private static void EnsureLoginsOnSecondaryServer(IServer server, params NetworkCredential[] credentials)
		{
			IDictionary<string, byte[]> identifiers = server.Logins.GetIdentifiers(credentials.Select((NetworkCredential credential) => credential.UserName));
			using IServer server2 = server.SecondaryServer;
			server2.Logins.Recreate(credentials, identifiers);
		}
	}

	private class SqlServerDatabaseProvider : DatabaseProvider
	{
		private class CopyDatabaseParameters : AsyncRequestState
		{
			public DatabaseContext OriginalDatabaseContext { get; set; }

			public string CopyDatabaseName { get; set; }

			public CopyDatabaseParameters(DatabaseContext originalDatabaseContext, string copyDatabaseName, string webMethodName)
				: base(webMethodName)
			{
				OriginalDatabaseContext = originalDatabaseContext;
				CopyDatabaseName = copyDatabaseName;
			}
		}

		private static readonly string SqlServerPrepareForUpgradeScript = SqlUtil.ReadSqlScript("SqlServerPrepareForUpgrade.sql");

		private static readonly string CheckCopyStatusScript = SqlUtil.ReadSqlScript("SqlServerCheckCopyStatus.sql");

		private static readonly string BackupDatabaseScript = SqlUtil.ReadSqlScript("SqlServerBackupDatabase.sql");

		private static readonly string BackupInfoScript = SqlUtil.ReadSqlScript("SqlServerBackupInfo.sql");

		private static readonly string RestoreDatabaseScript = SqlUtil.ReadSqlScript("SqlServerRestoreDatabase.sql");

		internal SqlServerDatabaseProvider(DatabaseContext databaseContext, DatabaseConfiguration databaseConfiguration)
			: base(databaseContext, databaseConfiguration)
		{
		}

		public override void ExecuteDacIncrementalUpgrade(string loginName, Stream dacStream)
		{
			ULS.SendTraceTag(4002571u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlServerDatabaseProvider.ExecuteDacIncrementalUpgrade: Begin. Database: {0}.", m_databaseContext.DatabaseName);
			using (ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenDatabaseLevelElevatedConnection(m_databaseContext))
			{
				using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Format(SqlServerPrepareForUpgradeScript, SqlString.Identifier(m_databaseContext.DatabaseName));
				secureSqlCommand.ExecuteNonQueryLogged();
			}
			base.ExecuteDacIncrementalUpgrade(loginName, dacStream);
			ULS.SendTraceTag(4002572u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlServerDatabaseProvider.ExecuteDacIncrementalUpgrade: End. Database: {0}.", m_databaseContext.DatabaseName);
		}

		public override byte CheckCopyStatus(DatabaseContext destinationDatabase)
		{
			ULS.SendTraceTag(4002573u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlServerDatabaseProvider.CheckCopyStatus: Begin. Source: {0}; Destination: {1}", m_databaseContext.DatabaseName, destinationDatabase.DatabaseName);
			ValidateDatabaseContext(destinationDatabase);
			int num;
			using (ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnectionForDatabaseManagement(m_databaseContext))
			{
				using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Format(CheckCopyStatusScript, SqlString.Value(m_databaseContext.DatabaseName), SqlString.Value(destinationDatabase.DatabaseName));
				num = (int)secureSqlCommand.ExecuteScalarLogged();
			}
			ULS.SendTraceTag(4002574u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlServerDatabaseProvider.CheckCopyStatus: End. Source: {0}; Destination: {1}; CopyStatus: {2}.", m_databaseContext.DatabaseName, destinationDatabase.DatabaseName, num);
			return (byte)num;
		}

		protected override ProvisionedDatabaseContext CopyDatabaseInternal(DatabaseContext originalDatabaseContext, string copyDatabaseName)
		{
			ULS.SendTraceTag(4002580u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlServerDatabaseProvider.CopyDatabaseInternal: Database: {0}; CopyDatabaseName: {1}.", originalDatabaseContext.DatabaseName, copyDatabaseName);
			ApplicationHost.QueueUserWorkItem(ExecuteCopyDatabase, new CopyDatabaseParameters(originalDatabaseContext, copyDatabaseName, "CopyDatabase"));
			DatabaseContext databaseContext = new DatabaseContext(originalDatabaseContext.Server, copyDatabaseName, originalDatabaseContext.PackageSource, originalDatabaseContext.PackageType, null, originalDatabaseContext.InstallationLocaleId, Guid.Empty, Guid.Empty, Guid.Empty, null, originalDatabaseContext.DatabaseSize);
			return new ProvisionedDatabaseContext(databaseContext, null, null, AccessAccount);
		}

		private static void ExecuteCopyDatabase(object parameters)
		{
			CopyDatabaseParameters copyDatabaseParameters = parameters as CopyDatabaseParameters;
			using (new AsyncRequestStateScope(copyDatabaseParameters))
			{
				DatabaseContext originalDatabaseContext = copyDatabaseParameters.OriginalDatabaseContext;
				string copyDatabaseName = copyDatabaseParameters.CopyDatabaseName;
				try
				{
					string text = CreateDatabaseCopyName();
					string value = text + ".bak";
					using ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnectionForDatabaseManagement(originalDatabaseContext);
					using (SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand())
					{
						secureSqlCommand.CommandText = SqlString.Format(BackupDatabaseScript, SqlString.Identifier(originalDatabaseContext.DatabaseName), SqlString.Value(value));
						secureSqlCommand.ExecuteNonQueryLogged();
					}
					string value2 = "";
					string value3 = "";
					string path = "";
					string path2 = "";
					using (SecureSqlCommand secureSqlCommand2 = elevatedSqlConnectionScope.Connection.CreateCommand())
					{
						secureSqlCommand2.CommandText = SqlString.Format(BackupInfoScript, SqlString.Value(value));
						using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ExecuteCopyDatabase");
						monitoredScopeToLogResponseData.AppendNote(secureSqlCommand2);
						using SqlDataReader sqlDataReader = secureSqlCommand2.ExecuteReaderLogged();
						while (sqlDataReader.Read())
						{
							if ((string)sqlDataReader["Type"] == "D")
							{
								value2 = (string)sqlDataReader["LogicalName"];
								path = (string)sqlDataReader["PhysicalName"];
							}
							if ((string)sqlDataReader["Type"] == "L")
							{
								value3 = (string)sqlDataReader["LogicalName"];
								path2 = (string)sqlDataReader["PhysicalName"];
							}
						}
					}
					string value4 = Path.GetDirectoryName(path) + "\\" + text + Path.GetExtension(path);
					string value5 = Path.GetDirectoryName(path2) + "\\" + text + Path.GetExtension(path2);
					using SecureSqlCommand secureSqlCommand3 = elevatedSqlConnectionScope.Connection.CreateCommand();
					secureSqlCommand3.CommandText = SqlString.Format(RestoreDatabaseScript, SqlString.Identifier(copyDatabaseName), SqlString.Value(value), SqlString.Value(value2), SqlString.Value(value4), SqlString.Value(value3), SqlString.Value(value5));
					secureSqlCommand3.ExecuteNonQueryLogged();
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1376897u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlServerDatabaseProvider.HandleDatabaseBackupCallback: Restore operation failed for database {0}: {1}", originalDatabaseContext.DatabaseName, ex);
				}
			}
		}

		private static string CreateDatabaseCopyName()
		{
			return "ACCCOPY_" + Guid.NewGuid().ToString("N").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	internal const string DatabaseProviderUser = "DatabaseProvider";

	internal const string ExternalReaderUser = "AccessExternalReader";

	internal const string DbTimestampSuffixPattern = "_yyyy_MM_dd_HH_mm_ss";

	protected static readonly string AccessAccount = ApplicationHost.GetApplicationPoolAccountName();

	protected DatabaseConfiguration m_databaseConfiguration;

	private readonly DatabaseContext m_databaseContext;

	internal bool AccessApp => AppManifestManager.IsTypeAccessApp(m_databaseContext.PackageType);

	internal TimeZoneInfo TimeZone => TimeZoneInfo.FindSystemTimeZoneById(m_databaseContext.TimeZone);

	protected string DatabaseName => m_databaseConfiguration.DatabaseName;

	protected DatabaseProvider(DatabaseContext dbContext, DatabaseConfiguration dbConfiguration)
	{
		m_databaseConfiguration = dbConfiguration;
		m_databaseContext = dbContext;
	}

	internal static DatabaseProvider GetInstance(DatabaseContext databaseContext)
	{
		ValidateDatabaseContext(databaseContext);
		ULS.SendTraceTag(4002516u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetInstance: SiteId:{0}; SiteSubscriptionId:{1}; Database:{2}; Server={3}; PackageType={4}; PackageSource={5}; AppInstanceId={6}; Collation={7}; TimeZone={8}.", databaseContext.SiteId, databaseContext.SiteSubscriptionId, databaseContext.DatabaseName, databaseContext.Server, databaseContext.PackageType, databaseContext.PackageSource, databaseContext.AppInstanceId, databaseContext.Collation, databaseContext.TimeZone);
		DatabaseConfiguration databaseConfiguration = new DatabaseConfiguration(databaseContext);
		DatabaseProvider databaseProvider;
		if (ServerIsSQLAzure(databaseContext))
		{
			if (Manager.ReplicationAvailable(databaseConfiguration))
			{
				ULS.SendTraceTag(4002517u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetInstance: Instantiating SqlAzureWithGeoReplicaDatabaseProvider.");
				databaseProvider = new SqlAzureWithGeoReplicaDatabaseProvider(databaseContext, databaseConfiguration);
			}
			else
			{
				ULS.SendTraceTag(4002518u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetInstance: Instantiating SqlAzureDatabaseProvider.");
				databaseProvider = new SqlAzureDatabaseProvider(databaseContext, databaseConfiguration);
			}
			if (DatabaseStorage.Enabled)
			{
				ULS.SendTraceTag(4760273u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetInstance: Using DatabaseProviderWithStorage.");
				databaseProvider = new DatabaseProviderWithStorage(databaseProvider);
			}
		}
		else
		{
			ULS.SendTraceTag(4002519u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetInstance: Instantiating SqlServerDatabaseProvider.");
			databaseProvider = new SqlServerDatabaseProvider(databaseContext, databaseConfiguration);
		}
		return databaseProvider;
	}

	public static ServerContext GetAvailableServer(SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		ULS.SendTraceTag(1376856u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.GetAvailableServer: Begin. Finding server available with {0} authentication. Package Source: {1}.", authMode, packageSource);
		IDatabaseServerConfiguration newDatabaseServerConfiguration = ServiceDatabase.Current.GetNewDatabaseServerConfiguration(packageSource, authMode, loginConfigurationNeeded: false);
		ServerContext result = new ServerContext(newDatabaseServerConfiguration.ServerReferenceId, newDatabaseServerConfiguration.ServerCredential);
		ULS.SendTraceTag(2176017u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.GetAvailableServer: Finished.");
		return result;
	}

	public static DatabaseContext GetReservedDatabase(SqlAuthenticationMode authMode, PackageSource packageSource)
	{
		ULS.SendTraceTag(7889756u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.GetReservedDatabase: AuthenticationMode='{0}'; PackageSource='{1}'. This method has not been implemented yet. Aborting.", authMode, packageSource);
		throw new NotImplementedException();
	}

	public static string GetServerName(Guid serverReferenceId)
	{
		ULS.SendTraceTag(1431521u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.GetServerName: Begin. Retrieving server name for reference: {0}", serverReferenceId);
		IDatabaseServer serverConfiguration = ApplicationHost.SessionHostInstance.GetServerConfiguration(serverReferenceId);
		ULS.SendTraceTag(2176018u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.GetServerName: Finished. Server name = '{0}'.", serverConfiguration.ServerName);
		return serverConfiguration.ServerName;
	}

	public virtual ProvisionedDatabaseContext ProvisionDatabase(Stream dacStream)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.Database, "ProvisionDatabase");
		try
		{
			ULS.SendTraceTag(1376858u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ProvisionDatabase: Database='{0}'. Start", m_databaseContext.DatabaseName);
			monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
			if (AccessApp && !ApplicationHost.IsAccessServicesEnabled(m_databaseContext.SiteId))
			{
				throw new UnauthorizedAccessException();
			}
			NetworkCredential networkCredential = new NetworkCredential(LoginConfiguration.DboLoginNameFromDatabaseName(m_databaseContext.DatabaseName), PasswordManager.GeneratePassword());
			NetworkCredential networkCredential2 = new NetworkCredential(LoginConfiguration.CustomLoginNameFromDatabaseName(m_databaseContext.DatabaseName), PasswordManager.GeneratePassword());
			using (IServer server = ServerFactory.Create(m_databaseConfiguration))
			{
				ProvisionDatabase(server, dacStream, networkCredential, networkCredential2);
			}
			IDatabaseServer serverConfiguration = ApplicationHost.SessionHostInstance.GetServerConfiguration(m_databaseContext.Server.ServerReferenceId);
			if (!string.IsNullOrEmpty(serverConfiguration.UserDomain))
			{
				networkCredential.UserName = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[2] { networkCredential.UserName, serverConfiguration.UserDomain });
				networkCredential2.UserName = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[2] { networkCredential2.UserName, serverConfiguration.UserDomain });
			}
			ULS.SendTraceTag(2176019u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ProvisionDatabase: Database='{0}'. End.", m_databaseContext.DatabaseName);
			return new ProvisionedDatabaseContext(m_databaseContext, networkCredential, networkCredential2, AccessAccount);
		}
		catch (Exception ex)
		{
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			ULS.SendTraceTag(1376859u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ProvisionDatabase: Database='{0}'. Failed with Exception: {{{1}}}", m_databaseContext.DatabaseName, ex);
			throw;
		}
	}

	internal virtual void ProvisionDatabase(IServer server, Stream dacStream, NetworkCredential dboCredential, NetworkCredential customCredential)
	{
		using SqlDatabase database = (SqlDatabase)server.Databases.Get(m_databaseConfiguration);
		IApplicationDatabase appDatabase = ApplicationDatabaseFactory.Create(database, m_databaseContext);
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessDatabasePreCreation);
		if (accessFeature.IsFeatureFlighted() && AccessApp && m_databaseContext.Reserved)
		{
			ULS.SendTraceTag(7889757u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ProvisionReservedDatabase: This functionality has not been implemented yet. Aborting.");
			throw new NotImplementedException();
		}
		ProvisionDatabaseInternal(server, database, appDatabase, dacStream, dboCredential, customCredential);
	}

	internal static void ProvisionDatabaseInternal(IServer server, IDatabase database, IApplicationDatabase appDatabase, Stream dacStream, NetworkCredential dboCredential, NetworkCredential customCredential)
	{
		bool flag = dacStream != null && dacStream.Length > 0;
		if (server.Databases.Exists(database.Name))
		{
			throw new ProvisioningException(AccessServerMessageId.ProvisioningApplicationAlreadyExists, database.Name);
		}
		server.Databases.Create(database.Configuration);
		server.Logins.Create(dboCredential);
		server.Logins.Create(customCredential);
		database.Users.Create("DatabaseProvider", dboCredential.UserName);
		database.Users.Create("AccessExternalReader", customCredential.UserName);
		if (flag)
		{
			DacManager dacManager = new DacManager(database.Configuration);
			dacManager.Install(dacStream);
			database.Users.Update(dboCredential.UserName, "DatabaseProvider");
			database.Users.Update(customCredential.UserName, "AccessExternalReader");
		}
		appDatabase.Provision(flag);
	}

	public virtual void UnprovisionDatabase(bool dropLogin, DateTime? cutoffDate)
	{
		ULS.SendTraceTag(1376862u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.UnprovisionDatabase: Begin. Unprovisioning database: {0}; cutoffDate: {1}.", m_databaseContext.DatabaseName, cutoffDate);
		UnprovisionDatabaseInternal(m_databaseConfiguration, dropLogin, cutoffDate);
		ULS.SendTraceTag(2176020u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.UnprovisionDatabase: Finished. Successfully unprovisioned database: {0}", m_databaseContext.DatabaseName);
	}

	public void RecycleDatabase()
	{
		ULS.SendTraceTag(3547414u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.RecycleDatabase: Begin. Recycling database: {0}.", m_databaseContext.DatabaseName);
		if (!DatabaseExists())
		{
			ULS.SendTraceTag(3547415u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.RecycleDatabase: Finished. No database found to recycle. Database: {0}", m_databaseContext.DatabaseName);
			return;
		}
		string recycledDatabaseName = m_databaseContext.DatabaseName + DateTime.UtcNow.ToString("_yyyy_MM_dd_HH_mm_ss", CultureInfo.InvariantCulture);
		RecycleDatabaseInternal(recycledDatabaseName);
		ULS.SendTraceTag(3547416u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.RecycleDatabase: Finished. Successfully recycled database: {0}", m_databaseContext.DatabaseName);
	}

	protected virtual void RecycleDatabaseInternal(string recycledDatabaseName)
	{
		RenameDatabase(recycledDatabaseName);
	}

	public virtual void RestoreDatabase()
	{
		ULS.SendTraceTag(3547417u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.RestoreDatabase: Begin. Restoring database: {0}.", m_databaseContext.DatabaseName);
		string databaseName = m_databaseContext.DatabaseName;
		string latestDatabaseSnapshot = GetLatestDatabaseSnapshot();
		if (string.IsNullOrEmpty(latestDatabaseSnapshot) || string.Equals(latestDatabaseSnapshot, databaseName, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(3547418u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "DatabaseProvider.RestoreDatabase: Could not restore database. RestoreDatabaseName: {0}; NewDatabaseName: {1}.", latestDatabaseSnapshot, databaseName);
			throw new DatabaseProviderException(DatabaseProviderError.InvalidArgument);
		}
		m_databaseContext.DatabaseName = latestDatabaseSnapshot;
		m_databaseConfiguration = new DatabaseConfiguration(m_databaseContext);
		RenameDatabase(databaseName);
		m_databaseContext.DatabaseName = databaseName;
		m_databaseConfiguration = new DatabaseConfiguration(m_databaseContext);
		SetReadWrite(DatabaseReadWriteState.ReadWrite);
		ULS.SendTraceTag(3547419u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.RestoreDatabase: Finished. Successfully restored database: {0}", m_databaseContext.DatabaseName);
	}

	internal virtual string GetLatestDatabaseSnapshot()
	{
		using IServer server = ServerFactory.Create(m_databaseConfiguration);
		return GetLatestDatabaseSnapshot(server, m_databaseContext.DatabaseName);
	}

	internal static string GetLatestDatabaseSnapshot(IServer server, string databaseName)
	{
		return server.Databases.List(GetAllDatabaseNamesPattern(databaseName), null, orderByDate: true).FirstOrDefault();
	}

	public virtual void ExecuteDacIncrementalUpgrade(string loginName, Stream dacStream)
	{
		ULS.SendTraceTag(1376863u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ExecuteIncrementalUpgrade: Begin. Upgrading database '{0}' with login '{1}'.", m_databaseContext, loginName);
		using (SqlServer sqlServer = new SqlServer(m_databaseConfiguration))
		{
			using SqlDatabase database = (SqlDatabase)sqlServer.Databases.Get(m_databaseConfiguration);
			IApplicationDatabase appDatabase = ApplicationDatabaseFactory.Create(database, m_databaseContext);
			ExecuteDacIncrementalUpgradeInternal(sqlServer, database, appDatabase, loginName, dacStream);
		}
		ULS.SendTraceTag(2176021u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ExecuteIncrementalUpgrade: Finished. Successfully upgraded database '{0}' with login '{1}'.", m_databaseContext, loginName);
	}

	internal static void ExecuteDacIncrementalUpgradeInternal(IServer server, IDatabase database, IApplicationDatabase appDatabase, string loginName, Stream dacStream)
	{
		appDatabase.Upgrade(dacStream);
		if (!string.IsNullOrEmpty(loginName))
		{
			database.Users.Update(loginName, "DatabaseProvider");
			string text = LoginPrefixFromDboLogin(loginName);
			if (!string.IsNullOrEmpty(text))
			{
				EnableDisableLogins(server, DatabaseEnableDisableState.Enable, text);
			}
		}
	}

	public virtual ProvisionedDatabaseContext CopyDatabase(string copyDatabaseName)
	{
		ULS.SendTraceTag(1376864u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.CopyDatabase: Begin. Copying database {0} to database {1}.", m_databaseContext.DatabaseName, copyDatabaseName);
		ValidateNoFailover(m_databaseContext);
		ProvisionedDatabaseContext result = CopyDatabaseInternal(m_databaseContext, copyDatabaseName);
		ULS.SendTraceTag(2176022u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.CopyDatabase: Finished. Copied database {0} to database {1}.", m_databaseContext.DatabaseName, copyDatabaseName);
		return result;
	}

	public abstract byte CheckCopyStatus(DatabaseContext destinationDatabase);

	public virtual void RenameDatabase(string newDatabaseName)
	{
		ULS.SendTraceTag(7608475u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.RenameDatabase: DatabaseName='{0}'; NewDatabaseName='{1}'. Start.", m_databaseContext.DatabaseName, newDatabaseName);
		using (IServer server = ServerFactory.Create(m_databaseConfiguration))
		{
			server.Databases.Rename(m_databaseContext.DatabaseName, newDatabaseName);
		}
		ULS.SendTraceTag(7608476u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.RenameDatabase: DatabaseName='{0}'; NewDatabaseName='{1}'. End.", m_databaseContext.DatabaseName, newDatabaseName);
	}

	public virtual bool DatabaseExists()
	{
		ULS.SendTraceTag(1376867u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.DatabaseExists: Begin. Checking if database {0} exists.", m_databaseContext.DatabaseName);
		using IServer server = ServerFactory.Create(m_databaseConfiguration);
		return server.Databases.Exists(DatabaseName);
	}

	public virtual void SetReadWrite(DatabaseReadWriteState readWriteState)
	{
		ULS.SendTraceTag(7608477u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.SetReadWrite: DatabaseName='{0}'; ReadWriteState='{1}'. Start.", m_databaseContext.DatabaseName, readWriteState);
		if (!DataHost.IsSterlingServer(m_databaseConfiguration.PrimaryServerName))
		{
			using IServer server = ServerFactory.Create(m_databaseConfiguration);
			using IDatabase database = server.Databases.Get(m_databaseContext.DatabaseName);
			database.SetReadWrite(readWriteState);
		}
		else
		{
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenDatabaseLevelElevatedConnection(m_databaseContext);
			using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET {1} WITH ROLLBACK IMMEDIATE", SqlString.Identifier(m_databaseContext.DatabaseName), SqlDatabase.GetSqlReadWriteState(readWriteState));
			secureSqlCommand.ExecuteNonQueryLogged();
		}
		ULS.SendTraceTag(7608478u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.SetReadWrite: End. DatabaseName='{0}'; ReadWriteState='{1}'. End.", m_databaseContext.DatabaseName, readWriteState);
	}

	public void SetEnableDisableDatabase(DatabaseEnableDisableState enableDisableFlag)
	{
		ULS.SendTraceTag(2359435u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.SetEnableDisableDatabase: Begin. Setting state {0} for database{1}", enableDisableFlag.ToString(), m_databaseContext.DatabaseName);
		using (IServer server = ServerFactory.Create(m_databaseContext))
		{
			EnableDisableLogins(server, enableDisableFlag, m_databaseContext.DatabaseName);
		}
		ULS.SendTraceTag(2359436u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.SetEnableDisableDatabase: Finished");
	}

	public virtual void UpdateDatabaseConfiguration(string databaseSize)
	{
		ULS.SendTraceTag(7889875u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.UpdateDatabaseConfiguration: Begin. Database: {0}; DatabaseSize: {1}.", m_databaseContext.DatabaseName, databaseSize);
		int capacityGB = DatabaseServer.ServerDatabaseCollection.ValidateSize(databaseSize);
		using (IServer server = ServerFactory.Create(m_databaseContext.Server.ServerReferenceId))
		{
			using IDatabase database = server.Databases.Get(m_databaseContext.DatabaseName);
			database.UpdateCapacity(capacityGB);
		}
		ULS.SendTraceTag(7889876u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.UpdateDatabaseConfiguration: End. Database: {0}; DatabaseSize: {1}.", m_databaseContext.DatabaseName, databaseSize);
	}

	protected static void UnprovisionDatabaseInternal(IDatabaseConfiguration databaseConfiguration, bool dropLogin, DateTime? cutoffDate)
	{
		using IServer server = ServerFactory.Create(databaseConfiguration);
		UnprovisionDatabaseInternal(server, databaseConfiguration.DatabaseName, dropLogin, cutoffDate);
	}

	internal static void UnprovisionDatabaseInternal(IServer server, string databaseName, bool dropLogin, DateTime? cutoffDate)
	{
		if (dropLogin)
		{
			ULS.SendTraceTag(3547420u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.UnprovisionDatabase: Dropping logins.");
			server.Logins.Delete(LoginConfiguration.DboLoginNameFromDatabaseName(databaseName));
			server.Logins.Delete(LoginConfiguration.CustomLoginNameFromDatabaseName(databaseName));
		}
		foreach (DatabaseConfiguration allDatabase in GetAllDatabases(server, databaseName, cutoffDate))
		{
			ULS.SendTraceTag(3547422u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.UnprovisionDatabase: Dropping database {0}.", allDatabase.DatabaseName);
			server.Databases.Delete(allDatabase.DatabaseName);
		}
	}

	protected abstract ProvisionedDatabaseContext CopyDatabaseInternal(DatabaseContext originalDatabaseContext, string copyDatabaseName);

	internal static void EnableDisableLogins(IServer server, DatabaseEnableDisableState enableDisableFlag, string loginPrefix)
	{
		IList<string> list = server.Logins.List(loginPrefix + "_%");
		switch (enableDisableFlag)
		{
		case DatabaseEnableDisableState.Enable:
		{
			foreach (string item in list.Where((string login) => !login.Contains("_External")))
			{
				server.Logins.Enable(item);
			}
			break;
		}
		case DatabaseEnableDisableState.Disable:
		{
			foreach (string item2 in list)
			{
				server.Logins.Disable(item2);
			}
			break;
		}
		}
	}

	internal static ElevatedSqlConnectionScope OpenDatabaseLevelElevatedConnection(DatabaseContext databaseContext)
	{
		return DataHost.OpenConnectionForDatabaseProvisioning(new DatabaseConfiguration(databaseContext));
	}

	internal static ElevatedSqlConnectionScope OpenConnectionForDatabaseManagement(DatabaseContext databaseContext)
	{
		return DataHost.OpenConnectionForDatabaseManagement(new DatabaseConfiguration(databaseContext));
	}

	private static bool ServerIsSQLAzure(DatabaseContext databaseContext)
	{
		using ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnectionForDatabaseManagement(databaseContext);
		return DataHost.ServerIsSQLAzure(elevatedSqlConnectionScope.Connection);
	}

	internal static string GetAllDatabaseNamesPattern(string databaseName)
	{
		return databaseName + "%";
	}

	internal static string GetDatabaseNamesWithTimestampPattern(string databaseName)
	{
		return databaseName + "[_]%";
	}

	internal static List<DatabaseConfiguration> GetAllDatabases(IServer server, string databaseName, DateTime? cutoffDate)
	{
		ULS.SendTraceTag(7169374u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetAllDatabases: Begin. Server: {0}; DatabaseName: {1}; CutoffDate: {2}.", server.Name, databaseName, cutoffDate);
		List<DatabaseConfiguration> list = new List<DatabaseConfiguration>();
		string pattern = (cutoffDate.HasValue ? GetDatabaseNamesWithTimestampPattern(databaseName) : GetAllDatabaseNamesPattern(databaseName));
		List<string> list2 = server.Databases.List(pattern, cutoffDate);
		foreach (string item in list2)
		{
			ULS.SendTraceTag(7169375u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetAllDatabases: Adding DatabaseConfiguration for database {0}", item);
			list.Add(new DatabaseConfiguration(server.Configuration, item, 0));
		}
		ULS.SendTraceTag(7169376u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseProvider.GetAllDatabases: End. Server: {0}; DatabaseName: {1}; CutoffDate: {2}.", server.Name, databaseName, cutoffDate);
		return list;
	}

	private static string LoginPrefixFromDboLogin(string loginName)
	{
		string[] array = loginName.Split(new string[1] { "_dbo" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.GetLength(0) == 1)
		{
			return array[0];
		}
		return string.Empty;
	}

	protected static void ValidateDatabaseContext(DatabaseContext databaseContext)
	{
		if (databaseContext == null)
		{
			ULS.SendTraceTag(1889951u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ValidateDatabaseContext: Validation failed, DatabaseContext is null.");
			throw new DatabaseProviderException(DatabaseProviderError.InvalidArgument);
		}
		if (databaseContext.Server == null || string.IsNullOrEmpty(databaseContext.DatabaseName))
		{
			ULS.SendTraceTag(1889952u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ValidateDatabaseContext: Validation failed, a DatabaseContext property is null. Server: {0}. DatabaseName: {1}.", databaseContext.Server, databaseContext.DatabaseName);
			throw new DatabaseProviderException(DatabaseProviderError.InvalidArgument);
		}
		ULS.SendTraceTag(2176028u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ValidateDatabaseContext: Validation succeeded. Server: {0}. DatabaseName: {1}.", databaseContext.Server, databaseContext.DatabaseName);
	}

	private static void ValidateNoFailover(DatabaseContext databaseContext)
	{
		IDatabaseServer serverConfiguration = ApplicationHost.SessionHostInstance.GetServerConfiguration(databaseContext.Server.ServerReferenceId);
		if (serverConfiguration.Failover)
		{
			ULS.SendTraceTag(2410700u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseProvider.ValidateNoFailover: Validation failed. The database server with refID='{0}' has failed over.", databaseContext.Server.ServerReferenceId);
			throw new DatabaseProviderException(DatabaseProviderError.InvalidArgument);
		}
	}
}
