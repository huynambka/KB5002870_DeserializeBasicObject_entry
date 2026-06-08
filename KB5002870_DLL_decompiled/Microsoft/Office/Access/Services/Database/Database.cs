using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class Database : IDatabase, ILockable, IDisposable
{
	internal enum DatabaseOperationType
	{
		Lock,
		Unlock,
		SetRecursiveTriggers,
		SetReadWrite,
		UpdateCapacity,
		UpdateCollation,
		GetSize,
		GetCapacity,
		GetCollation,
		IsReadOnly,
		SetEncryption,
		MoveToElasticPool
	}

	internal abstract class DatabaseTableCollection : ITableCollection
	{
		internal enum TableOperationType
		{
			Create,
			Delete,
			Exists,
			Count
		}

		protected abstract IDatabase Database { get; }

		public abstract ITable Get(string tableName);

		public void Create(string tableName, IDictionary<string, ColumnDataType> definition)
		{
			ExecuteTableOperation(delegate
			{
				CreateInternal(tableName, definition);
			}, TableOperationType.Create, tableName);
		}

		public void Delete(string tableName)
		{
			ExecuteTableOperation(delegate
			{
				DeleteInternal(tableName);
			}, TableOperationType.Delete, tableName);
		}

		public bool Exists(string tableName)
		{
			bool exists = false;
			ExecuteTableOperation(delegate
			{
				exists = CountInternal(tableName) > 0;
			}, TableOperationType.Exists, tableName);
			ULS.SendTraceTag(7868742u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Tables.Exists: TableName='{0}'; Exists='{1}'.", tableName, exists);
			return exists;
		}

		public int Count(string pattern = null)
		{
			int count = -1;
			ExecuteTableOperation(delegate
			{
				count = CountInternal(pattern);
			}, TableOperationType.Count, string.Empty);
			ULS.SendTraceTag(7868743u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Tables.Count: Pattern='{0}', Count='{1}'.", pattern, count);
			return count;
		}

		internal void DeleteInternal(string tableName)
		{
			if (Exists(tableName))
			{
				Drop(tableName);
			}
		}

		protected abstract void CreateInternal(string tableName, IDictionary<string, ColumnDataType> definition);

		protected abstract void Drop(string tableName);

		protected abstract int CountInternal(string pattern);

		private void ExecuteTableOperation(Action operation, TableOperationType operationType, string tableName)
		{
			ULS.SendTraceTag(7868744u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Tables.{0}: DatabaseName='{1}'; TableName='{2}'. Start", operationType, Database.Name, tableName);
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseServer, "Tables." + operationType))
			{
				monitoredScopeToLogResponseData.AppendNote("TableName", tableName);
				monitoredScopeToLogResponseData.UsageData.DatabaseName = Database.Name;
				try
				{
					operation();
				}
				catch (Exception ex)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					ULS.SendTraceTag(7868745u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Database.Tables.{0}: DatabaseName='{1}'; TableName='{2}'. Failed with exception: {3}", operationType, Database.Name, tableName, ex);
					throw;
				}
			}
			ULS.SendTraceTag(7868746u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Tables.{0}: DatabaseName='{1}'; TableName='{2}'. End", operationType, Database.Name, tableName);
		}
	}

	internal abstract class DatabaseUserCollection : IUserCollection
	{
		internal enum UserOperationType
		{
			Count,
			Exists,
			Delete,
			Update,
			Create,
			GrantPermission,
			ConfigureProxy,
			GetLoginIdentifier
		}

		internal abstract IDatabase Database { get; }

		public int Count(string pattern)
		{
			int userCount = 0;
			ExecuteUserOperation(delegate
			{
				userCount = CountInternal(pattern);
			}, UserOperationType.Count, string.Empty);
			ULS.SendTraceTag(7382050u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Users.Count: DatabaseName='{0}'; Pattern='{1}'; Count='{2}'.", Database.Name, pattern, userCount);
			return userCount;
		}

		public bool Exists(string userName)
		{
			bool exists = false;
			ExecuteUserOperation(delegate
			{
				exists = CountInternal(userName) > 0;
			}, UserOperationType.Exists, userName);
			ULS.SendTraceTag(7382051u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Users.Exists: DatabaseName='{0}'; UserName='{1}'; Exists='{2}'.", Database.Name, userName, exists);
			return exists;
		}

		public void Delete(string userName)
		{
			ExecuteUserOperation(delegate
			{
				DeleteInternal(userName);
			}, UserOperationType.Delete, userName);
		}

		public void Update(string loginName, string userName)
		{
			ExecuteUserOperation(delegate
			{
				UpdateInternal(loginName, userName);
			}, UserOperationType.Update, userName);
		}

		public void Create(string userName, string loginName, string schema = null)
		{
			ExecuteUserOperation(delegate
			{
				CreateInternal(userName, loginName, schema);
			}, UserOperationType.Create, userName);
		}

		public void GrantPermission(string userName, string permissionLevel)
		{
			ExecuteUserOperation(delegate
			{
				GrantPermissionInternal(userName, permissionLevel);
			}, UserOperationType.GrantPermission, userName);
		}

		public void ConfigureProxy()
		{
			ExecuteUserOperation(ConfigureProxyInternal, UserOperationType.ConfigureProxy, string.Empty);
		}

		public byte[] GetLoginIdentifier(string userName)
		{
			byte[] identifier = null;
			ExecuteUserOperation(delegate
			{
				identifier = GetLoginIdentifierInternal(userName);
			}, UserOperationType.GetLoginIdentifier, userName);
			return identifier;
		}

		public void Recreate(string userName, string loginName)
		{
			Delete(userName);
			Create(userName, loginName);
		}

		internal void UpdateInternal(string loginName, string userName)
		{
			if (Exists(userName))
			{
				Alter(loginName, userName);
			}
			else
			{
				Create(userName, loginName);
			}
		}

		protected abstract int CountInternal(string pattern);

		protected abstract void DeleteInternal(string userName);

		protected abstract void Alter(string loginName, string userName);

		protected abstract void GrantPermissionInternal(string userName, string permissionLevel);

		protected abstract void CreateInternal(string userName, string loginName, string schema = null);

		protected abstract void ConfigureProxyInternal();

		protected abstract byte[] GetLoginIdentifierInternal(string userName);

		private void ExecuteUserOperation(Action operation, UserOperationType operationType, string userName)
		{
			ULS.SendTraceTag(7382080u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Users.{0}: ServerName='{1}'; DatabaseName='{2}'; UserName='{3}'. Start", operationType, Database.ServerName, Database.Name, userName);
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.Database, "Users." + operationType))
			{
				monitoredScopeToLogResponseData.AppendNote("ServerName", Database.ServerName);
				monitoredScopeToLogResponseData.AppendNote("UserName", userName);
				monitoredScopeToLogResponseData.UsageData.DatabaseName = Database.Name;
				try
				{
					operation();
				}
				catch (Exception ex)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					ULS.SendTraceTag(7382081u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Database.Users.{0}: ServerName='{1}'; DatabaseName='{2}'; UserName='{3}'. Failed with exception: {4}", operationType, Database.ServerName, Database.Name, userName, ex);
					throw;
				}
			}
			ULS.SendTraceTag(7382082u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.Users.{0}: ServerName='{1}'; DatabaseName='{2}'; UserName='{3}'. End", operationType, Database.ServerName, Database.Name, userName);
		}
	}

	private readonly IDatabaseConfiguration m_configuration;

	public IDatabaseConfiguration Configuration => m_configuration;

	public string Name => Configuration.DatabaseName;

	public string ServerName => Configuration.ServerName;

	public abstract IUserCollection Users { get; }

	public abstract ITableCollection Tables { get; }

	internal Database(IDatabaseConfiguration configuration)
	{
		m_configuration = configuration;
	}

	public void Lock()
	{
		ExecuteDatabaseOperation(LockInternal, DatabaseOperationType.Lock);
	}

	public void Unlock()
	{
		ExecuteDatabaseOperation(UnlockInternal, DatabaseOperationType.Unlock);
	}

	public void SetRecursiveTriggers()
	{
		ExecuteDatabaseOperation(SetRecursiveTriggersInternal, DatabaseOperationType.SetRecursiveTriggers);
	}

	public void SetReadWrite(DatabaseReadWriteState state)
	{
		ExecuteDatabaseOperation(delegate
		{
			SetReadWriteInternal(state);
		}, DatabaseOperationType.SetReadWrite);
	}

	public void UpdateCapacity(int capacityGB)
	{
		ExecuteDatabaseOperation(delegate
		{
			UpdateCapacityInternal(capacityGB);
		}, DatabaseOperationType.UpdateCapacity);
		ULS.SendTraceTag(7889878u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.UpdateCapacity: DatabaseName='{0}'; CapacityGB='{1}'.", Name, capacityGB);
	}

	public void UpdateCollation(string collation)
	{
		ExecuteDatabaseOperation(delegate
		{
			UpdateCollationInternal(collation);
		}, DatabaseOperationType.UpdateCollation);
		ULS.SendTraceTag(7889879u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.UpdateCollation: DatabaseName='{0}'; Collation='{1}'.", Name, collation);
	}

	public decimal GetSizeMB()
	{
		decimal size = -1m;
		ExecuteDatabaseOperation(delegate
		{
			size = GetSizeMBInternal();
		}, DatabaseOperationType.GetSize);
		ULS.SendTraceTag(7382045u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.GetSize: DatabaseName='{0}'; Size='{1}'.", Name, size);
		return size;
	}

	public decimal GetCapacityMB()
	{
		decimal capacity = -1m;
		ExecuteDatabaseOperation(delegate
		{
			capacity = GetCapacityMBInternal();
		}, DatabaseOperationType.GetCapacity);
		ULS.SendTraceTag(7382046u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.GetCapacity: DatabaseName='{0}'; Capacity='{1}'.", Name, capacity);
		return capacity;
	}

	public string GetCollation()
	{
		string collation = null;
		ExecuteDatabaseOperation(delegate
		{
			collation = GetCollationInternal();
		}, DatabaseOperationType.GetCollation);
		ULS.SendTraceTag(7889880u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.GetCollation: DatabaseName='{0}'; Collation='{1}'.", Name, collation);
		return collation;
	}

	public bool IsReadOnly()
	{
		bool readOnly = false;
		ExecuteDatabaseOperation(delegate
		{
			readOnly = IsReadOnlyInternal();
		}, DatabaseOperationType.IsReadOnly);
		ULS.SendTraceTag(7889881u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.IsReadOnly: DatabaseName='{0}'; IsReadOnly='{1}'.", Name, readOnly);
		return readOnly;
	}

	public void SetEncryption(bool off)
	{
		ExecuteDatabaseOperation(delegate
		{
			SetEncryptionInternal(off);
		}, DatabaseOperationType.SetEncryption);
		ULS.SendTraceTag(22397785u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.SetEncryption: DatabaseName='{0}'; On='{1}'.", Name, !off);
	}

	public void MoveToElasticPool(string elasticPoolName)
	{
		ExecuteDatabaseOperation(delegate
		{
			MoveToElasticPoolInternal(elasticPoolName);
		}, DatabaseOperationType.MoveToElasticPool);
		ULS.SendTraceTag(22397903u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.MoveToElasticPool: DatabaseName='{0}'; SterlingElasticPool='{1}'.", Name, elasticPoolName);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected abstract void LockInternal();

	protected abstract void UnlockInternal();

	protected abstract void SetRecursiveTriggersInternal();

	protected abstract void SetReadWriteInternal(DatabaseReadWriteState state);

	protected abstract void UpdateCapacityInternal(int capacityGB);

	protected abstract void UpdateCollationInternal(string collation);

	protected abstract decimal GetSizeMBInternal();

	protected abstract decimal GetCapacityMBInternal();

	protected abstract string GetCollationInternal();

	protected abstract bool IsReadOnlyInternal();

	protected abstract void Dispose(bool disposing);

	protected abstract void SetEncryptionInternal(bool off);

	protected abstract void MoveToElasticPoolInternal(string elasticPoolName);

	private void ExecuteDatabaseOperation(Action operation, DatabaseOperationType operationType)
	{
		ULS.SendTraceTag(7382047u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.{0}: ServerName='{1}'; DatabaseName='{2}'. Start", operationType, ServerName, Name);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.Database, operationType.ToString()))
		{
			monitoredScopeToLogResponseData.AppendNote("ServerName", ServerName);
			monitoredScopeToLogResponseData.UsageData.DatabaseName = Name;
			try
			{
				operation();
			}
			catch (Exception ex)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				ULS.SendTraceTag(7382048u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Database.{0}: ServerName='{1}'; DatabaseName='{2}'. Failed with exception: {3}", operationType, ServerName, Name, ex);
				throw;
			}
		}
		ULS.SendTraceTag(7382049u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Database.{0}: ServerName='{1}'; DatabaseName='{2}'. End", operationType, ServerName, Name);
	}
}
