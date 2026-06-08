using System;
using System.Globalization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal abstract class DatabaseStorageHost : IDatabaseStorageHost, IDisposable, ICloneable
{
	protected IDatabaseStorage m_storage;

	protected bool storageChecked;

	protected readonly DatabaseStorageType m_storageType;

	internal static readonly int TimeSpanToColdInDays = 10;

	internal static readonly int TestTimeSpanToColdInDays = 2;

	internal static readonly int RestoredTimeSpanToColdInDays = 20;

	internal static readonly decimal MaxDatabaseSizeToArchiveMB = 10485760m;

	protected IServer m_server;

	protected abstract DatabaseStorageHostType Type { get; }

	private IServer Server
	{
		get
		{
			if (m_server == null)
			{
				m_server = ServerFactory.Create(DatabaseConfiguration);
			}
			return m_server;
		}
	}

	private IDatabaseStorage Storage
	{
		get
		{
			try
			{
				if (!storageChecked)
				{
					storageChecked = true;
					if (m_storage == null)
					{
						m_storage = DatabaseStorageFactory.Create(m_storageType);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24385616u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.Storage: Failed with Exception: {{{0}}}", ex);
				m_storage = null;
			}
			return m_storage;
		}
	}

	protected static DateTime Today => DateTime.UtcNow;

	public DateTime ColdDate
	{
		get
		{
			if (!IsTest)
			{
				return GetColdDate();
			}
			return GetTestColdDate();
		}
	}

	public abstract bool IsTest { get; }

	public abstract bool Archivable { get; }

	public abstract string DatabaseName { get; }

	public abstract IDatabaseConfiguration DatabaseConfiguration { get; }

	public abstract DateTime LastAccessedDate { get; }

	public abstract DatabaseStorageState StorageState { get; }

	public abstract string StorageId { get; }

	public abstract DatabaseBlobProperties StorageProperties { get; }

	internal DatabaseStorageHost(IDatabaseStorage storage)
	{
		m_storage = storage;
	}

	internal DatabaseStorageHost(DatabaseStorageType storageType)
	{
		m_storageType = storageType;
	}

	public abstract object Clone();

	public void Archive()
	{
		Execute(DatabaseStorageOperationType.Archive, ArchiveInternal);
	}

	public void Restore()
	{
		Execute(DatabaseStorageOperationType.Restore, RestoreInternal);
	}

	public void Activate(bool asyncRestore)
	{
		RepairStorageState();
		Execute(DatabaseStorageOperationType.Activate, delegate
		{
			ActivateInternal(asyncRestore);
		});
	}

	public void UpdateStorageState()
	{
		RepairStorageState();
		Execute(DatabaseStorageOperationType.UpdateStorageState, UpdateStorageStateInternal);
	}

	public void RepairStorageState()
	{
		Execute(DatabaseStorageOperationType.RepairStorageState, RepairStorageStateInternal);
	}

	public void SetStorageState(DatabaseStorageState expectedState, DatabaseStorageState newState)
	{
		Execute(DatabaseStorageOperationType.SetStorageState, delegate
		{
			SetStorageStateInternal(expectedState, newState);
		});
	}

	public void UpdateAccessedDate()
	{
		Execute(DatabaseStorageOperationType.UpdateAccessedDate, UpdateAccessedDateInternal);
	}

	internal abstract void UpdateAccessedDateInternal();

	internal abstract bool TrySetStorageState(DatabaseStorageState expectedState, DatabaseStorageState newState);

	internal void SetStorageStateInternal(DatabaseStorageState expectedState, DatabaseStorageState newState)
	{
		if (!TrySetStorageState(expectedState, newState))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to set database '{0}' storage state from '{1}' to '{2}'. Current storage state is '{3}'", DatabaseName, expectedState, newState, StorageState));
		}
	}

	internal void Restore(bool async)
	{
		if (async)
		{
			RestoreAsync();
		}
		else
		{
			Restore();
		}
	}

	internal void RestoreAsync()
	{
		DatabaseStorageHost databaseStorageHost = (DatabaseStorageHost)Clone();
		ApplicationHost.QueueUserWorkItem(delegate
		{
			try
			{
				using (databaseStorageHost)
				{
					databaseStorageHost.Restore();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6635908u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.RestoreAsync: Operation failed. Suppressing exception: {{{0}}}.", ex);
			}
		}, null);
		throw new DatabaseStorageException(AccessServerMessageId.DatabaseStorage_RestoreInProgress);
	}

	internal void ActivateInternal(bool asyncRestore)
	{
		DatabaseStorageState storageState = StorageState;
		switch (storageState)
		{
		case DatabaseStorageState.Archived:
			Restore(asyncRestore);
			break;
		case DatabaseStorageState.Cold:
		case DatabaseStorageState.Archiving:
			SetStorageState(storageState, DatabaseStorageState.Active);
			break;
		case DatabaseStorageState.Restoring:
			throw new DatabaseStorageException(AccessServerMessageId.DatabaseStorage_RestoreInProgress);
		case DatabaseStorageState.Deleting:
			break;
		}
	}

	internal static bool IsActive(DatabaseStorageState storageState)
	{
		if (storageState != DatabaseStorageState.Active && storageState != DatabaseStorageState.ExcludedFromArchiving && storageState != DatabaseStorageState.ArchivalSizeLimitExceeded && storageState != DatabaseStorageState.ExternalConnectivityEnabled && storageState != DatabaseStorageState.NonArchivableAppType)
		{
			return storageState == DatabaseStorageState.Restored;
		}
		return true;
	}

	internal DateTime GetColdDate()
	{
		DatabaseStorageState storageState = StorageState;
		if (storageState == DatabaseStorageState.Active)
		{
			return LastAccessedDate.AddDays(TimeSpanToColdInDays);
		}
		return Today.AddDays(TimeSpanToColdInDays);
	}

	internal DateTime GetTestColdDate()
	{
		DatabaseStorageState storageState = StorageState;
		if (storageState == DatabaseStorageState.Active || storageState == DatabaseStorageState.Restored)
		{
			return LastAccessedDate.AddDays(TestTimeSpanToColdInDays);
		}
		return Today.AddDays(TestTimeSpanToColdInDays);
	}

	internal void ArchiveInternal()
	{
		try
		{
			if (Storage == null)
			{
				ULS.SendTraceTag(24385617u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.ArchiveInternal: No Cold Storage available. Unable to archive database into cold storage");
				return;
			}
			SetStorageState(DatabaseStorageState.Cold, DatabaseStorageState.Archiving);
			try
			{
				Storage.Import(DatabaseConfiguration, StorageId, StorageProperties);
			}
			catch
			{
				SetStorageState(DatabaseStorageState.Archiving, DatabaseStorageState.Cold);
				throw;
			}
			try
			{
				Storage.Backup(StorageId);
				SetStorageState(DatabaseStorageState.Archiving, DatabaseStorageState.Deleting);
			}
			catch
			{
				Storage.Delete(StorageId);
				TrySetStorageState(DatabaseStorageState.Archiving, DatabaseStorageState.Cold);
				throw;
			}
			Server.Databases.DeleteAll(DatabaseName);
			SetStorageState(DatabaseStorageState.Deleting, DatabaseStorageState.Archived);
		}
		catch (Exception ex)
		{
			ULSEvent.eventAccSrvFailedToArchiveAppDatabaseToColdStorage.Send(ToString(), ex.ToString());
			throw;
		}
	}

	internal void RestoreInternal()
	{
		try
		{
			if (Storage == null)
			{
				ULS.SendTraceTag(24385618u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.RestoreInternal: No Cold Storage available. Unable to restore database from cold storage");
				return;
			}
			bool flag = false;
			bool flag2 = false;
			Exception ex = null;
			Exception ex2 = null;
			try
			{
				ULS.SendTraceTag(23978948u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorageHost.RestoreInternal: Set Storage State from Archived to Restoring.");
				SetStorageState(DatabaseStorageState.Archived, DatabaseStorageState.Restoring);
			}
			catch (Exception ex3)
			{
				flag = true;
				ex = ex3;
				ULS.SendTraceTag(23978949u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.RestoreInternal: Failed to set Storage State from Archived to Restoring. Exception: {{{0}}}.", ex3);
			}
			try
			{
				ULS.SendTraceTag(23978950u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorageHost.RestoreInternal: Exporting Database.");
				Storage.Export(DatabaseConfiguration, StorageId);
			}
			catch (Exception ex4)
			{
				flag2 = true;
				ex2 = ex4;
				ULS.SendTraceTag(23978951u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.RestoreInternal: Failed to export Database. Exception: {{{0}}}.", ex4);
			}
			if (!flag && flag2)
			{
				try
				{
					ULS.SendTraceTag(23978952u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorageHost.RestoreInternal: Try to revert Storage State from Restoring to Archived.");
					SetStorageState(DatabaseStorageState.Restoring, DatabaseStorageState.Archived);
				}
				catch (Exception ex5)
				{
					flag = true;
					ex = ex5;
					ULS.SendTraceTag(23978953u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseStorageHost.RestoreInternal: Failed to revert Storage State from Restoring to Archived. Exception: {{{0}}}.", ex5);
				}
			}
			if (!flag2)
			{
				try
				{
					ULS.SendTraceTag(23978954u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseStorageHost.RestoreInternal: Deleting database from storage.");
					Storage.Delete(StorageId);
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(23978955u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseStorageHost.RestoreInternal: Failed to delete database from storage. Suppressing exception: {{{0}}}.", ex6);
				}
				if (!flag)
				{
					try
					{
						ULS.SendTraceTag(23978956u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorageHost.RestoreInternal: Set Storage State from Restoring to Restored.");
						SetStorageState(DatabaseStorageState.Restoring, DatabaseStorageState.Restored);
					}
					catch (Exception ex7)
					{
						flag = true;
						ex = ex7;
						ULS.SendTraceTag(23978957u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseStorageHost.RestoreInternal: Failed to set Storage State from Restoring to Restored. Exception: {{{0}}}.", ex7);
					}
				}
			}
			if (flag2)
			{
				throw ex2;
			}
			if (!flag)
			{
				return;
			}
			throw ex;
		}
		catch (Exception ex8)
		{
			ULSEvent.eventAccSrvFailedToRestoreAppDatabaseFromColdStorage.Send(ToString(), ex8.ToString());
			throw;
		}
	}

	internal void UpdateStorageStateInternal()
	{
		DatabaseStorageState storageState = StorageState;
		if (storageState != DatabaseStorageState.Active && storageState != DatabaseStorageState.Restored)
		{
			return;
		}
		if (!Archivable)
		{
			SetStorageState(storageState, DatabaseStorageState.NonArchivableAppType);
			return;
		}
		decimal sizeMB;
		using (IDatabase database = Server.Databases.Get(DatabaseConfiguration))
		{
			sizeMB = database.GetSizeMB();
		}
		if (sizeMB >= MaxDatabaseSizeToArchiveMB)
		{
			SetStorageState(storageState, DatabaseStorageState.ArchivalSizeLimitExceeded);
			return;
		}
		int num = Server.Logins.Count(DatabaseName + "_External%", enabledOnly: true);
		if (num > 0)
		{
			SetStorageState(storageState, DatabaseStorageState.ExternalConnectivityEnabled);
		}
		else if (sizeMB >= 0m && num == 0 && ColdDate <= Today)
		{
			SetStorageState(storageState, DatabaseStorageState.Cold);
		}
	}

	internal void RepairStorageStateInternal()
	{
		DatabaseStorageState storageState = StorageState;
		bool flag = ExistsInStorage();
		switch (storageState)
		{
		case DatabaseStorageState.Active:
		case DatabaseStorageState.Cold:
		case DatabaseStorageState.Restored:
			if (flag)
			{
				if (Server.Databases.Exists(DatabaseName))
				{
					Storage.Delete(StorageId);
				}
				else
				{
					SetStorageState(storageState, DatabaseStorageState.Archived);
				}
			}
			break;
		case DatabaseStorageState.Archived:
			if (Server.Databases.Exists(DatabaseName))
			{
				SetStorageState(storageState, DatabaseStorageState.Restored);
				if (flag)
				{
					Storage.Delete(StorageId);
				}
			}
			break;
		case DatabaseStorageState.Deleting:
			if (flag)
			{
				Server.Databases.DeleteAll(DatabaseName);
				SetStorageState(storageState, DatabaseStorageState.Archived);
			}
			break;
		case DatabaseStorageState.Archiving:
		case DatabaseStorageState.Restoring:
			break;
		}
	}

	public bool IsCold()
	{
		return StorageState == DatabaseStorageState.Cold;
	}

	public bool ShouldNotArchive()
	{
		DatabaseStorageState storageState = StorageState;
		if (storageState != DatabaseStorageState.ExcludedFromArchiving && storageState != DatabaseStorageState.NonArchivableAppType)
		{
			return storageState == DatabaseStorageState.Restored;
		}
		return true;
	}

	public bool ExistsInStorage()
	{
		bool result = false;
		try
		{
			if (Storage != null)
			{
				result = Storage.Exists(StorageId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24380948u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseStorageHost.ExistsInStorage: Failed with Exception: {{{0}}}", ex);
			result = false;
		}
		return result;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && m_server != null)
		{
			m_server.Dispose();
		}
	}

	protected virtual void Execute(DatabaseStorageOperationType operationType, Action operation)
	{
		ULS.SendTraceTag(6635909u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorageHost.{0}: DatabaseName='{1}'; StorageState='{2}'; LastAccessedDate = '{3}'; StorageId = '{4}'; DatabaseHostType = '{5}'. Start.", operationType, DatabaseName, StorageState, LastAccessedDate, StorageId, Type);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseStorage, operationType))
		{
			try
			{
				monitoredScopeToLogResponseData.AppendNote("DatabaseHostType", Type.ToString());
				monitoredScopeToLogResponseData.AppendNote("LastAccessedDate", LastAccessedDate.ToString());
				monitoredScopeToLogResponseData.AppendNote("StorageState", StorageState.ToString());
				monitoredScopeToLogResponseData.AppendNote("Archivable", Archivable.ToString());
				monitoredScopeToLogResponseData.AppendNote("ColdDate", ColdDate.ToString());
				monitoredScopeToLogResponseData.AppendNote("IsTest", IsTest.ToString());
				monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
				operation();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6635910u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseStorageHost.{0}: Failed with Exception: {{{1}}}", operationType, ex);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				throw;
			}
			finally
			{
				monitoredScopeToLogResponseData.AppendNote("NewStorageState", StorageState.ToString());
			}
		}
		ULS.SendTraceTag(6635911u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseStorageHost.{0}: DatabaseName='{1}'; StorageState='{2}'; LastAccessedDate = '{3}'; StorageId = '{4}'; DatabaseHostType = '{5}'. End.", operationType, DatabaseName, StorageState, LastAccessedDate, StorageId, Type);
	}

	public void SetAsCold()
	{
		if (!IsCold())
		{
			SetStorageState(StorageState, DatabaseStorageState.Cold);
		}
	}
}
