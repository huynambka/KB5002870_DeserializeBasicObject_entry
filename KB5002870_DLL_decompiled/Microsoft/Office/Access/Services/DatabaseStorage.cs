using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class DatabaseStorage : IDatabaseStorage
{
	internal const int RecycledTimeSpanInDays = 90;

	internal const int MaxOrphanTestDatabasesAllowed = 5;

	internal const string BackupContainerSuffix = "backup";

	internal const string DeletedContainerSuffix = "deleted";

	internal const string DatabaseContainerSuffix = "databases";

	internal const string StorageSanityTestDatabaseSuffix = "AccessColdStorage";

	private readonly IBlobStorage m_blobStorage;

	private readonly string m_containerName;

	private readonly string m_backupContainerName;

	private readonly string m_deletedContainerName;

	private IBlobStorage BlobStorage => m_blobStorage;

	internal string ContainerName => m_containerName;

	internal static DateTime RecycleCutoffDate => DateTime.UtcNow.AddDays(-90.0);

	internal string BackupContainerName => m_backupContainerName;

	internal string DeletedContainerName => m_deletedContainerName;

	internal static bool Enabled
	{
		get
		{
			if (ApplicationHost.GetSecureStoreManager(LoginType.StorageAccountLogon).LoginExists(StorageAccountKey.Primary.ToString()))
			{
				return ApplicationHost.GetSecureStoreManager(LoginType.StorageAccountLogon).LoginExists(StorageAccountKey.Secondary.ToString());
			}
			return false;
		}
	}

	internal DatabaseStorage(IBlobStorage blobStorage, string containerName)
	{
		m_blobStorage = blobStorage;
		m_containerName = GetDatabaseContainerName(containerName);
		m_backupContainerName = GetDatabaseContainerName(containerName + "backup");
		m_deletedContainerName = GetDatabaseContainerName(containerName + "deleted");
	}

	public void Import(IDatabaseConfiguration databaseConfiguration)
	{
		Import(databaseConfiguration, GetStorageId(databaseConfiguration), ExtractDatabaseProperties(databaseConfiguration));
	}

	public void Import(IDatabaseConfiguration databaseConfiguration, string storageId, DatabaseBlobProperties properties)
	{
		Execute(databaseConfiguration.DatabaseName, databaseConfiguration.ServerReferenceId, storageId, DatabaseStorageOperationType.Import, delegate
		{
			using IServer server = ServerFactory.Create(databaseConfiguration);
			Import(databaseConfiguration.DatabaseName, databaseConfiguration.LocaleId, server, storageId, properties);
		});
	}

	public void Export(IDatabaseConfiguration databaseConfiguration)
	{
		Export(databaseConfiguration, GetStorageId(databaseConfiguration));
	}

	public void Export(IDatabaseConfiguration databaseConfiguration, string storageId)
	{
		Execute(databaseConfiguration.DatabaseName, databaseConfiguration.ServerReferenceId, storageId, DatabaseStorageOperationType.Export, delegate
		{
			using IServer server = ServerFactory.Create(databaseConfiguration);
			Export(databaseConfiguration.DatabaseName, databaseConfiguration.LocaleId, server, storageId);
		});
	}

	public void ValidateStorageSanity(string databaseName, int localeId, IServer server, string storageId)
	{
		Execute(databaseName, server.ReferenceId, storageId, DatabaseStorageOperationType.ValidateStorageSanity, delegate
		{
			ValidateStorageSanityInternal(databaseName, localeId, server, storageId);
		});
	}

	public void Delete(string storageId)
	{
		BlobStorage.Delete(storageId, ContainerName);
	}

	public bool Exists(string storageId)
	{
		return BlobStorage.BlobExists(ContainerName, storageId);
	}

	public void Backup(string storageId)
	{
		BlobStorage.Copy(storageId, storageId, ContainerName, BackupContainerName);
	}

	internal void DeleteBackup(string storageId)
	{
		BlobStorage.Delete(storageId, BackupContainerName);
	}

	public bool BackupExists(string storageId)
	{
		return BlobStorage.BlobExists(BackupContainerName, storageId);
	}

	public void Recycle(string storageId)
	{
		if (Exists(storageId))
		{
			Transfer(storageId, ContainerName, DeletedContainerName);
			DeleteBackup(storageId);
		}
		else if (BackupExists(storageId))
		{
			Transfer(storageId, BackupContainerName, DeletedContainerName);
		}
	}

	public bool IsRecycled(string storageId)
	{
		return BlobStorage.BlobExists(DeletedContainerName, storageId);
	}

	public IEnumerable<DatabaseBlobProperties> GetDatabaseProperties()
	{
		return GetDatabaseProperties(ContainerName);
	}

	public void Cleanup()
	{
		foreach (DatabaseBlobProperties databaseProperty in GetDatabaseProperties(DeletedContainerName))
		{
			if (((IBlobProperties)databaseProperty).LastModifiedUtc < RecycleCutoffDate)
			{
				BlobStorage.Delete(((IBlobProperties)databaseProperty).Name, DeletedContainerName);
			}
		}
	}

	internal void Import(string databaseName, int localeId, IServer server, string storageId, DatabaseBlobProperties properties)
	{
		Add(databaseName, localeId, server, storageId, properties);
		try
		{
			ValidateStorageSanity(databaseName, localeId, server, storageId);
		}
		catch
		{
			Delete(storageId);
			throw;
		}
	}

	internal virtual void Export(string databaseName, int localeId, IServer server, string storageId)
	{
		Get(databaseName, localeId, server, storageId);
	}

	internal void Add(string databaseName, int localeId, IServer server, string storageId, DatabaseBlobProperties databaseProperties)
	{
		using Stream stream = new MemoryStream();
		server.Databases.Export(databaseName, localeId, stream);
		BlobStorage.Add(stream, storageId, ContainerName, databaseProperties.Properties);
	}

	internal void Get(string databaseName, int localeId, IServer server, string storageId)
	{
		using Stream stream = new MemoryStream();
		BlobStorage.Get(stream, storageId, ContainerName);
		server.Databases.Import(databaseName, localeId, stream);
	}

	internal IEnumerable<DatabaseBlobProperties> GetDatabaseProperties(string containerName)
	{
		ULS.SendTraceTag(6635867u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.GetDatabaseProperties: ContainerName='{0}'. Start", containerName);
		List<IBlobProperties> list = new List<IBlobProperties>();
		if (BlobStorage.ContainerExists(containerName))
		{
			ULS.SendTraceTag(6635868u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.GetDatabaseProperties: ContainerName='{0}'. Container exists in storage.", containerName);
			list.AddRange(BlobStorage.GetAllBlobProperties(containerName));
		}
		ULS.SendTraceTag(6635869u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.GetDatabaseProperties: ContainerName='{0}'. End", containerName);
		return list.Select((IBlobProperties blob) => new DatabaseBlobProperties(blob));
	}

	internal void ValidateStorageSanityInternal(string databaseName, int localeId, IServer server, string storageId)
	{
		string storageSanityTestDatabaseName = GetStorageSanityTestDatabaseName(databaseName);
		ULS.SendTraceTag(6635870u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.ValidateStorageDatabaseSanity: DatabaseName='{0}'; TestDatabaseName='{1}'. Start", databaseName, storageSanityTestDatabaseName);
		DeleteTestDatabaseOrphans(server);
		try
		{
			Get(storageSanityTestDatabaseName, localeId, server, storageId);
		}
		finally
		{
			server.Databases.DeleteAll(storageSanityTestDatabaseName);
		}
		ULS.SendTraceTag(6635871u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.ValidateStorageDatabaseSanity: AppDatabaseName='{0}'; TestDatabaseName='{1}'. End", databaseName, storageSanityTestDatabaseName);
	}

	internal static void DeleteTestDatabaseOrphans(IServer server)
	{
		ULS.SendTraceTag(6635872u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.DeleteTestDatabaseOrphans: ServerName='{0}'. Start", server.Name);
		IList<string> list = server.Databases.List(GetStorageSanityTestDatabaseName("%"));
		int count = list.Count;
		ULS.SendTraceTag(6635873u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.DeleteTestDatabaseOrphans: ServerName='{0}'. Detected '{1}' test database orphans ", server.Name, count);
		if (count > 5)
		{
			ULS.SendTraceTag(6635874u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.DeleteTestDatabaseOrphans: ServerName='{0}'. test database orphans count '{1}' has exceeded set limit of orphans '{2}'", server.Name, count, 5);
			foreach (string item in list)
			{
				ULS.SendTraceTag(6635875u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.DeleteTestDatabaseOrphans: Deleting cold storage test database '{0}'", item);
				server.Databases.DeleteAll(item);
			}
		}
		ULS.SendTraceTag(6635904u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseStorage.DeleteTestDatabaseOrphans: ServerName='{0}'. End", server.Name);
	}

	internal void Transfer(string storageId, string sourceContainerName, string targetContainerName)
	{
		BlobStorage.Copy(storageId, storageId, sourceContainerName, targetContainerName);
		BlobStorage.Delete(storageId, sourceContainerName);
	}

	private static string GetStorageSanityTestDatabaseName(string databaseName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { databaseName, "AccessColdStorage" });
	}

	private static string GetDatabaseContainerName(string containerName)
	{
		return containerName + "databases";
	}

	internal static string GetStorageId(IDatabaseConfiguration databaseConfiguration)
	{
		return string.Format(CultureInfo.InvariantCulture, "ServerId_{0};DatabaseName_{1}", new object[2] { databaseConfiguration.ServerReferenceId, databaseConfiguration.DatabaseName });
	}

	internal static string GetStorageId(DatabaseContext databaseContext)
	{
		return GetStorageId(databaseContext.SiteId, databaseContext.AppInstanceId, databaseContext.DatabaseName);
	}

	internal static string GetStorageId(Guid siteId, Guid appInstanceId, string databaseName)
	{
		return string.Format(CultureInfo.InvariantCulture, "SiteId_{0};AppInstanceId_{1};DatabaseName_{2}", new object[3] { siteId, appInstanceId, databaseName });
	}

	private static DatabaseBlobProperties ExtractDatabaseProperties(IDatabaseConfiguration databaseConfiguration)
	{
		return new DatabaseBlobProperties("None", "Blank", databaseConfiguration.LocaleId, databaseConfiguration.DatabaseName, Guid.Empty, Guid.Empty, databaseConfiguration.ServerReferenceId, DateTime.MinValue);
	}

	protected virtual void Execute(string databaseName, Guid serverReferenceId, string storageId, DatabaseStorageOperationType operationType, Action operation)
	{
		ULS.SendTraceTag(6635905u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorage.{0}: DatabaseName='{1}'; ServerId='{2}'; StorageId='{3}'. Start.", operationType, databaseName, serverReferenceId, storageId);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseStorage, operationType))
		{
			try
			{
				monitoredScopeToLogResponseData.AppendNote("ServerId", serverReferenceId.ToString());
				monitoredScopeToLogResponseData.AppendNote("StorageId", storageId);
				monitoredScopeToLogResponseData.UsageData.DatabaseName = databaseName;
				operation();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6635906u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseStorage.{0}: Failed with Exception: {{{1}}}", operationType, ex);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				throw new DatabaseStorageException(AccessServerMessageId.InternalError, ex);
			}
		}
		ULS.SendTraceTag(6635907u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorage.{0}: DatabaseName='{1}'; ServerId='{2}'; StorageId='{3}'. End.", operationType, databaseName, serverReferenceId, storageId);
	}
}
