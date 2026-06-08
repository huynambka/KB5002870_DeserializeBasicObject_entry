using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public class SPAvailabilityGroup : SPPersistedObject
{
	private const string SelectAvailabilityMode = "\r\n            SELECT availability_mode_desc FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON r.group_id = g.group_id\r\n                WHERE replica_server_name = '{0}'\r\n                    AND name ='{1}'\r\n            ";

	private const string SynchronousDescription = "SYNCHRONOUS_COMMIT";

	private const string AsynchronousDescription = "ASYNCHRONOUS_COMMIT";

	private const string SelectSuspendedDatabases = "\r\n            SELECT database_name FROM sys.availability_databases_cluster d\r\n                JOIN sys.dm_hadr_database_replica_states s ON d.group_database_id = s.group_database_id\r\n                JOIN sys.availability_replicas r ON s.replica_id = r.replica_id\r\n                WHERE is_suspended = 1 AND replica_server_name = '{0}'\r\n            ";

	[Persisted]
	private string m_fileShare;

	[Persisted]
	private string m_connectionString;

	internal string FileShare
	{
		get
		{
			return m_fileShare;
		}
		set
		{
			m_fileShare = value;
		}
	}

	private string ConnectionString
	{
		get
		{
			return m_connectionString;
		}
		set
		{
			m_connectionString = value;
		}
	}

	public string Listener
	{
		get
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionString);
			return sqlConnectionStringBuilder.DataSource;
		}
	}

	private SqlSession Session
	{
		get
		{
			if (string.IsNullOrEmpty(ConnectionString))
			{
				string strMessage = SPResource.GetString("ArgumentNullExceptionMessage", "ConnectionString");
				throw new SPException(strMessage);
			}
			ULS.SendTraceTag(17053004u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating session from {0}", ConnectionString);
			return new SqlSession(ConnectionString);
		}
	}

	public List<SPReplica> Replicas
	{
		get
		{
			List<SPReplica> list = new List<SPReplica>();
			StringCollection replicas = GetReplicas(includePrimary: true);
			StringEnumerator enumerator = replicas.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					SPReplica item = new SPReplica(current, this);
					list.Add(item);
				}
				return list;
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
	}

	public SPAvailabilityGroup()
	{
	}

	public SPAvailabilityGroup(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	internal static SPAvailabilityGroup EnsureInFarm(string name, SPFarm farm)
	{
		SPAvailabilityGroup sPAvailabilityGroup = GetFromFarm(name, farm);
		if (null == sPAvailabilityGroup)
		{
			sPAvailabilityGroup = new SPAvailabilityGroup(name, farm);
			sPAvailabilityGroup.Update();
		}
		return sPAvailabilityGroup;
	}

	internal static SPAvailabilityGroup GetFromFarm(string name, SPFarm farm)
	{
		return farm.GetChild<SPAvailabilityGroup>(name);
	}

	private string GetBackupLocation(SPDatabase db)
	{
		string text = db.BackupLocation;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(17052899u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0} backup location not registered. Defaulting to availability group share {0}", db.Name, FileShare);
			text = FileShare;
		}
		return text;
	}

	internal StringCollection GetDatabases()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT database_name FROM sys.availability_databases_cluster c\r\n                JOIN sys.availability_groups g ON g.group_id = c.group_id\r\n                WHERE name = '{0}'\r\n                ", new object[1] { Name });
		StringCollection stringCollection = new StringCollection();
		using SqlCommand command = new SqlCommand(text);
		ULS.SendTraceTag(17052928u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting databases in availability group: {0}", text);
		using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text2 = sqlDataReader.GetString(0);
			ULS.SendTraceTag(17052929u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetDatabases found database: {0}", text2);
			stringCollection.Add(text2);
		}
		return stringCollection;
	}

	internal StringCollection GetReplicaDatabases(string replica)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT database_name FROM sys.dm_hadr_database_replica_cluster_states d\r\n                JOIN sys.availability_replicas r ON r.replica_id = d.replica_id\r\n                WHERE is_database_joined = 1 AND replica_server_name = '{0}'\r\n                ", new object[1] { replica });
		StringCollection stringCollection = new StringCollection();
		using SqlCommand command = new SqlCommand(text);
		ULS.SendTraceTag(17052930u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting databases joined to replica: {0}", text);
		using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text2 = sqlDataReader.GetString(0);
			ULS.SendTraceTag(17052931u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetReplicaDatabases found database: {0}", text2);
			stringCollection.Add(text2);
		}
		return stringCollection;
	}

	internal StringCollection GetListeners()
	{
		return GetListeners(Session);
	}

	private StringCollection GetListeners(SqlSession session)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT dns_name, port FROM sys.availability_group_listeners l\r\n                JOIN sys.availability_groups g ON g.group_id = l.group_id\r\n                WHERE name = '{0}'\r\n                ", new object[1] { Name });
		StringCollection stringCollection = new StringCollection();
		using SqlCommand command = new SqlCommand(text);
		ULS.SendTraceTag(17052932u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting listeners for availability group: {0}", text);
		using SqlDataReader sqlDataReader = session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text2 = sqlDataReader.GetString(0);
			int @int = sqlDataReader.GetInt32(1);
			ULS.SendTraceTag(17052933u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetListeners found dns_name {0}, port {1}", text2, @int);
			stringCollection.Add(text2 + "," + @int);
		}
		return stringCollection;
	}

	internal static bool UsesAvailabilityConnection(SPDatabase db)
	{
		string name = db.Name;
		if (!SupportsAvailabilityGroups(db))
		{
			ULS.SendTraceTag(17052934u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} does not support availability group connections", name);
			return false;
		}
		string dataSource = db.ConnectionString.DataSource;
		ULS.SendTraceTag(17052935u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} uses datasource {1}", name, dataSource);
		string text = string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(*) FROM sys.availability_group_listeners WHERE dns_name = '{0}'", new object[1] { dataSource });
		int num = 0;
		using (SqlCommand command = new SqlCommand(text))
		{
			ULS.SendTraceTag(17052936u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Looking for DataSource among availability group listeners: {0}", text);
			SqlSession sessionFromDatabase = GetSessionFromDatabase(db);
			using SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				num = sqlDataReader.GetInt32(0);
				ULS.SendTraceTag(17052937u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Found {0} availability group listener(s) named {1}", num, dataSource);
			}
		}
		return 0 < num;
	}

	internal static string GetAvailabilityGroupFromConnection(SPDatabase db)
	{
		if (!UsesAvailabilityConnection(db))
		{
			return null;
		}
		string dataSource = db.ConnectionString.DataSource;
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT name FROM sys.availability_groups g\r\n                JOIN sys.availability_group_listeners l ON g.group_id = l.group_id\r\n                WHERE dns_name = '{0}'\r\n                ", new object[1] { dataSource });
		string text2 = null;
		using SqlCommand command = new SqlCommand(text);
		ULS.SendTraceTag(17052938u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Looking up availability group for listener: {0}", text);
		SqlSession sessionFromDatabase = GetSessionFromDatabase(db);
		using SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			text2 = sqlDataReader.GetString(0);
			ULS.SendTraceTag(17052939u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found group {0} for listener {1}", text2, dataSource);
		}
		return text2;
	}

	internal bool DatabaseUsingOtherHADR(SPDatabase db)
	{
		string name = db.Name;
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                DECLARE @group sysname\r\n                    , @mirror int\r\n\r\n                SELECT @group = COUNT(*) FROM sys.availability_groups g\r\n                JOIN sys.availability_databases_cluster c ON g.group_id = c.group_id\r\n                WHERE database_name = '{0}' AND\r\n                    name <> '{1}'\r\n\r\n                SELECT @mirror = COUNT(*) FROM sys.database_mirroring_witnesses\r\n                WHERE database_name = '{0}'\r\n\r\n                SELECT @group + @mirror\r\n                ", new object[2] { name, Name });
		bool result = false;
		using (SqlCommand command = new SqlCommand(text))
		{
			ULS.SendTraceTag(17052940u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Looking up HADR for database: {0}", text);
			SqlSession sessionFromDatabase = GetSessionFromDatabase(db);
			using SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				if (sqlDataReader.GetInt32(0) != 0)
				{
					ULS.SendTraceTag(17052941u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is already mirrored or in another availability group.", name);
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static bool SupportsAvailabilityGroups(SPDatabase db)
	{
		string name = db.Name;
		try
		{
			string text = "\r\n                    SELECT CASE WHEN SERVERPROPERTY('IsHadrEnabled') = 1\r\n                        THEN 1\r\n                        ELSE 0\r\n                    END\r\n                    ";
			using SqlCommand command = new SqlCommand(text);
			ULS.SendTraceTag(17052942u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Checking database {0} for availability group support: {1}", name, text);
			SqlSession sessionFromDatabase = GetSessionFromDatabase(db);
			using SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				ULS.SendTraceTag(17052943u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} has IsHadrEnabled set to {1}", name, @int);
				return 1 == @int;
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(17052944u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "SupportsAvailabilityGroups failed on database {0} - it may not be ready: {1}", name, ex.Message);
		}
		return false;
	}

	public void AddDatabase(SPDatabase db)
	{
		EnsureConnectionString(db);
		if (EnsureReplicaPermissions())
		{
			EnsureAvailabilityGroupPrerequisites(db);
			RegisterInAvailabilityGroup(db);
			ReplicateDatabase(db);
			UpdateObjectModel(db);
		}
	}

	internal void RemoveDatabase(string dbName, bool deleteSecondaries)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 <> (SELECT COUNT(*) FROM sys.availability_databases_cluster c\r\n                    JOIN sys.availability_groups g ON g.group_id = c.group_id\r\n                    WHERE name = '{0}' AND database_name = '{1}')\r\n                BEGIN\r\n                    ALTER AVAILABILITY GROUP [{0}]\r\n                    REMOVE DATABASE [{1}];\r\n                END\r\n                ", new object[2] { Name, dbName });
		ULS.SendTraceTag(17052945u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing database {0} from availability group {1}", dbName, Name);
		ExecuteAvailabilityGroupSql(text);
		if (!deleteSecondaries)
		{
			return;
		}
		StringCollection replicas = GetReplicas(includePrimary: false);
		StringEnumerator enumerator = replicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				ULS.SendTraceTag(17052946u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing database {0} from secondary {1}", dbName, current);
				SqlSession replicaSession = GetReplicaSession(current);
				text = string.Format(CultureInfo.InvariantCulture, "EXEC msdb.dbo.sp_delete_database_backuphistory @database_name = N'{0}'", new object[1] { dbName });
				ExecuteSqlHelper(replicaSession, text);
				SPDatabase.ExecuteDrop(replicaSession, dbName, isSqlAzure: false);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	public void RemoveDatabase(SPDatabase db, bool deleteSecondaries)
	{
		string name = db.Name;
		string primary = GetPrimary();
		ULS.SendTraceTag(17052947u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "RemoveDatabase updating database {0} connection string to use former primary {1}", name, primary);
		db.ChangeDatabaseInstance(primary);
		ULS.SendTraceTag(17052948u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering core removal of database {0} from {1}", name, Name);
		RemoveDatabase(name, deleteSecondaries);
		db.AvailabilityGroup = null;
		if (db.MultiSubnetFailover)
		{
			ULS.SendTraceTag(17052949u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing MultiSubnetFailover from database {0}.", name);
			db.MultiSubnetFailover = false;
		}
		db.Update();
	}

	public void ForceFailover(string newPrimary, string newSyncReplicas)
	{
		char[] separator = new char[1] { ',' };
		string[] array = newSyncReplicas.Split(separator);
		StringCollection stringCollection = new StringCollection();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17052950u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ForceFailover: Ignoring empty replica name.");
				continue;
			}
			ULS.SendTraceTag(17052951u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Found replica {0} in newSyncReplicas", text);
			stringCollection.Add(text);
		}
		ForceFailover(newPrimary, stringCollection);
	}

	public void ForceFailover(string newPrimary, StringCollection newSyncReplicas)
	{
		ULS.SendTraceTag(17052952u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Failing over to new primary {0}", newPrimary);
		StringCollection replicas = GetReplicas(includePrimary: true);
		if (!ContainsCaseInsensitive(replicas, newPrimary))
		{
			ULS.SendTraceTag(17052953u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ForceFailover: New primary {0} not found in list of replicas", newPrimary);
			throw new ArgumentException(SPResource.GetString("ValueNotFound", newPrimary));
		}
		StringEnumerator enumerator = newSyncReplicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!ContainsCaseInsensitive(replicas, current))
				{
					ULS.SendTraceTag(17052954u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ForceFailover: New sync replica {0} not found in list of replicas", current);
					throw new ArgumentException(SPResource.GetString("ValueNotFound", current));
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		SqlSession replicaSession = GetReplicaSession(newPrimary);
		string text = string.Format(CultureInfo.InvariantCulture, "ALTER AVAILABILITY GROUP [{0}] FORCE_FAILOVER_ALLOW_DATA_LOSS", new object[1] { Name });
		ExecuteSqlHelper(replicaSession, text);
		EnsureDatabasesResumed(replicas);
		StringEnumerator enumerator2 = replicas.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current2 = enumerator2.Current;
				bool synchronous;
				if (SPUtility.StsCompareStrings(current2, newPrimary))
				{
					ULS.SendTraceTag(17052955u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Updating settings on new primary {0}", current2);
					synchronous = true;
				}
				else if (ContainsCaseInsensitive(newSyncReplicas, current2))
				{
					ULS.SendTraceTag(17052956u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Updating settings on new sync replica {0}", current2);
					synchronous = true;
				}
				else
				{
					ULS.SendTraceTag(17052957u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Updating settings on new async replica {0}", current2);
					synchronous = false;
				}
				SetReplicaAvailabilityMode(current2, synchronous);
			}
		}
		finally
		{
			if (enumerator2 is IDisposable disposable2)
			{
				disposable2.Dispose();
			}
		}
	}

	internal bool ReplicaIsSynchronous(string replica)
	{
		string cmdText = string.Format(CultureInfo.InvariantCulture, "\r\n            SELECT availability_mode_desc FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON r.group_id = g.group_id\r\n                WHERE replica_server_name = '{0}'\r\n                    AND name ='{1}'\r\n            ", new object[2] { replica, Name });
		string text = null;
		using (SqlCommand command = new SqlCommand(cmdText))
		{
			ULS.SendTraceTag(17052958u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Look up availability mode of replica: {0}", replica);
			using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				text = sqlDataReader.GetString(0);
				ULS.SendTraceTag(17052959u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found availability mode {0} for replica {1}", text, replica);
			}
		}
		if (SPUtility.StsCompareStrings(text, "SYNCHRONOUS_COMMIT"))
		{
			return true;
		}
		if (SPUtility.StsCompareStrings(text, "ASYNCHRONOUS_COMMIT"))
		{
			return false;
		}
		ULS.SendTraceTag(17052960u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Found unknown availability mode {0} for replica {1}. Please make sure it is configured correctly.", text, replica);
		throw new ArgumentException(SPResource.GetString("ContainsInvalidValue", replica, "availability_mode_desc", text));
	}

	internal void SetReplicaAvailabilityMode(string replica, bool synchronous)
	{
		if (synchronous == ReplicaIsSynchronous(replica))
		{
			ULS.SendTraceTag(17052961u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SetReplicaAvailabilityMode returning. Replica {0} availability mode does not need to change.", replica);
			return;
		}
		if (!synchronous)
		{
			ULS.SendTraceTag(17052962u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Set replica {0} to manual failover before marking it async.", replica);
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                    ALTER AVAILABILITY GROUP [{1}]\r\n                        MODIFY REPLICA ON N'{0}'\r\n                        WITH (FAILOVER_MODE = MANUAL)\r\n                    ", new object[2] { replica, Name });
			ExecuteAvailabilityGroupSql(text);
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n                ALTER AVAILABILITY GROUP [{1}]\r\n                    MODIFY REPLICA ON N'{0}'\r\n                    WITH (AVAILABILITY_MODE = {2})\r\n                ", new object[3]
		{
			replica,
			Name,
			synchronous ? "SYNCHRONOUS_COMMIT" : "ASYNCHRONOUS_COMMIT"
		});
		ExecuteAvailabilityGroupSql(text2);
	}

	internal void EnsureDatabasesResumed(StringCollection replicas)
	{
		int num = 10;
		while (num > 0)
		{
			num--;
			StringEnumerator enumerator = replicas.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					ResumeReplicaDatabases(current);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			int num2 = 0;
			StringEnumerator enumerator2 = replicas.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current2 = enumerator2.Current;
					StringCollection suspendedDatabases = GetSuspendedDatabases(current2);
					int count = suspendedDatabases.Count;
					ULS.SendTraceTag(17052963u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureDatabasesResumed: {0} databases suspended on {1}", count, current2);
					num2 += count;
				}
			}
			finally
			{
				if (enumerator2 is IDisposable disposable2)
				{
					disposable2.Dispose();
				}
			}
			if (num2 == 0)
			{
				ULS.SendTraceTag(17052992u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureDatabasesResumed: No more suspended databases");
				break;
			}
			ULS.SendTraceTag(17052993u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureDatabasesResumed: {0} databases are still suspended. Retries remaining: {1}", num2, num);
			if (num == 0)
			{
				ULS.SendTraceTag(17052994u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureDatabasesResumed: Timed out trying to resume suspended databases");
				throw new TimeoutException("EnsureDatabasesResumed");
			}
			Thread.Sleep(30000);
		}
	}

	internal void ResumeReplicaDatabases(string replica)
	{
		ULS.SendTraceTag(17052995u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ResumeReplicaDatabases: resuming suspended databases on {0}", replica);
		string text = string.Format(CultureInfo.InvariantCulture, "DECLARE cur CURSOR FOR \r\n            SELECT database_name FROM sys.availability_databases_cluster d\r\n                JOIN sys.dm_hadr_database_replica_states s ON d.group_database_id = s.group_database_id\r\n                JOIN sys.availability_replicas r ON s.replica_id = r.replica_id\r\n                WHERE is_suspended = 1 AND replica_server_name = '{0}'\r\n            \r\n\r\n                OPEN cur\r\n                    DECLARE @dbName varchar(max)\r\n                    FETCH NEXT FROM cur INTO @dbName\r\n\r\n                    WHILE @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        DECLARE @q varchar(max)\r\n                        SET @q = 'ALTER DATABASE [' + @dbName + '] SET HADR RESUME;'\r\n                        EXEC(@q)\r\n                        FETCH NEXT FROM cur INTO @dbName\r\n                    END\r\n                CLOSE cur\r\n                DEALLOCATE cur\r\n                ", new object[1] { replica });
		SqlSession replicaSession = GetReplicaSession(replica);
		ExecuteSqlHelper(replicaSession, text);
	}

	internal StringCollection GetSuspendedDatabases(string replica)
	{
		string cmdText = string.Format(CultureInfo.InvariantCulture, "\r\n            SELECT database_name FROM sys.availability_databases_cluster d\r\n                JOIN sys.dm_hadr_database_replica_states s ON d.group_database_id = s.group_database_id\r\n                JOIN sys.availability_replicas r ON s.replica_id = r.replica_id\r\n                WHERE is_suspended = 1 AND replica_server_name = '{0}'\r\n            ", new object[1] { replica });
		StringCollection stringCollection = new StringCollection();
		using SqlCommand command = new SqlCommand(cmdText);
		ULS.SendTraceTag(17052996u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting suspended databases in replica: {0}", replica);
		using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(0);
			ULS.SendTraceTag(17052997u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetSuspendedDatabases found database: {0}", text);
			stringCollection.Add(text);
		}
		return stringCollection;
	}

	internal void EnsureConnectionString(SPDatabase db)
	{
		bool flag = false;
		if (EnsureDatabaseConnectionString(db))
		{
			flag = true;
		}
		string databaseConnectionString = db.DatabaseConnectionString;
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(databaseConnectionString);
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.Pooling = false;
		string text = sqlConnectionStringBuilder.ToString();
		ULS.SendTraceTag(17052998u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureConnectionString: Generated connection {0} from database {1}", text, databaseConnectionString);
		if (string.IsNullOrEmpty(ConnectionString))
		{
			ULS.SendTraceTag(17052999u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureConnectionString: Using connection {0} from database {1}", text, db.Name);
			ConnectionString = text;
			flag = true;
		}
		else if (!SPUtility.StsCompareStrings(ConnectionString, text))
		{
			ULS.SendTraceTag(17053000u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureConnectionString: Stored connection {0} does not match database connection {1}", ConnectionString, text);
			ConnectionString = text;
			flag = true;
		}
		if (flag)
		{
			if (!IsAvailabilityGroup(Name))
			{
				ULS.SendTraceTag(17053001u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "EnsureConnectionString: Availability group {0} not found in database connection {1}", Name, text);
				throw new ArgumentException(SPResource.GetString("ValueNotFound", Name));
			}
			Update();
		}
	}

	private bool IsAvailabilityGroup(string name)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT COUNT(*) FROM sys.availability_groups\r\n                WHERE name = '{0}'\r\n                ", new object[1] { name });
		int num = 0;
		using (SqlCommand command = new SqlCommand(text))
		{
			ULS.SendTraceTag(17053002u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Looking up availability group name: {0}", text);
			using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				num = sqlDataReader.GetInt32(0);
				ULS.SendTraceTag(17053003u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Found {0} availability group named {1}", num, name);
			}
		}
		return 0 != num;
	}

	private static SqlSession GetSessionFromDatabase(SPDatabase db)
	{
		return SPDatabaseServiceInstance.GetMasterSessionForProvisioning(db.DatabaseConnectionString);
	}

	internal bool EnsureReplicaPermissions()
	{
		SPFarm farm = base.Farm;
		if (null == farm)
		{
			ULS.SendTraceTag(17053005u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureReplicaPermissions waiting on local farm");
			return false;
		}
		SPProcessAccount defaultServiceAccount = farm.DefaultServiceAccount;
		if (defaultServiceAccount == null)
		{
			ULS.SendTraceTag(17053006u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureReplicaPermissions waiting on default service account");
			return false;
		}
		string text = defaultServiceAccount.LookupName();
		ULS.SendTraceTag(17053007u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureReplicaPermissions granting access to farm account {0}", text);
		string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 = (SELECT COUNT(*) FROM master.dbo.syslogins WHERE name='{0}')\r\n                BEGIN\r\n                    CREATE LOGIN [{0}] FROM WINDOWS WITH DEFAULT_DATABASE=[master]\r\n                END\r\n                ", new object[1] { text });
		SecurityIdentifier securityIdentifier = defaultServiceAccount.SecurityIdentifier;
		StringCollection replicas = GetReplicas(includePrimary: false);
		StringEnumerator enumerator = replicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				SqlSession replicaSession = GetReplicaSession(current);
				ExecuteSqlHelper(replicaSession, text2);
				SPDatabase.ExecuteGrantServerAccess(replicaSession, securityIdentifier, "dbcreator");
				SPDatabase.ExecuteGrantServerAccess(replicaSession, securityIdentifier, "securityadmin");
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return true;
	}

	private void EnsureAvailabilityGroupPrerequisites(SPDatabase db)
	{
		EnsureFullRecovery(db);
		EnsureDiskBackup(db);
	}

	private void RegisterInAvailabilityGroup(SPDatabase db)
	{
		string name = db.Name;
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 = (SELECT COUNT(*) FROM sys.availability_databases_cluster c\r\n                    JOIN sys.availability_groups g ON g.group_id = c.group_id\r\n                    WHERE name = '{0}' AND database_name = '{1}')\r\n                BEGIN\r\n                    ALTER AVAILABILITY GROUP [{0}] ADD DATABASE [{1}]\r\n                END\r\n                ", new object[2] { Name, name });
		ULS.SendTraceTag(17053008u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Registering database {0} in availability group {1}", name, Name);
		ExecuteAvailabilityGroupSql(text);
	}

	private void ReplicateDatabase(SPDatabase db)
	{
		StringCollection replicas = GetReplicas(includePrimary: false);
		if (DatabaseInReplicas(db, replicas))
		{
			ULS.SendTraceTag(17053009u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping ReplicateDatabase. Database {0} appears to be fine", db.Name);
		}
		else
		{
			BackupToAvailabilityShare(db);
			RestoreToOtherReplicas(db, replicas);
			BringReplicasOnline(db, replicas);
		}
	}

	internal void UpdateObjectModel(SPDatabase db)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(db.AvailabilityGroupName))
		{
			ULS.SendTraceTag(17053010u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Ensure database {0} is connected to availability group {1}", db.Name, Name);
			db.AvailabilityGroupName = Name;
			flag = true;
		}
		if (flag)
		{
			db.Update();
		}
	}

	internal void GrantReplicasAccess(SecurityIdentifier sid, string role)
	{
		ULS.SendTraceTag(17053011u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting {0} role to SID {1} on other servers in availability group {2}.", role, sid.ToString(), Name);
		StringCollection replicas = GetReplicas(includePrimary: false);
		StringEnumerator enumerator = replicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				ULS.SendTraceTag(17053012u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting access to replica {0}", current);
				SqlSession replicaSession = GetReplicaSession(current);
				SPDatabase.ExecuteGrantServerAccess(replicaSession, sid, role);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private bool EnsureDatabaseConnectionString(SPDatabase db)
	{
		bool result = EnsureMultiSubnetFailover(db);
		bool flag = true;
		string name = db.Name;
		SafeSqlConnectionStringBuilder connectionString = db.ConnectionString;
		string dataSource = connectionString.DataSource;
		ULS.SendTraceTag(17053013u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} currently using DataSource {1}", name, dataSource);
		SqlSession sessionFromDatabase = GetSessionFromDatabase(db);
		StringCollection listeners = GetListeners(sessionFromDatabase);
		string text = null;
		StringEnumerator enumerator = listeners.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (SPUtility.StsCompareStrings(current, dataSource))
				{
					ULS.SendTraceTag(17053014u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Listener {0} matches current DataSource {1}. No change needed", current, dataSource);
					flag = false;
					break;
				}
				if (current.EndsWith(",1433", StringComparison.Ordinal))
				{
					int length = current.IndexOf(',');
					string text2 = current.Substring(0, length);
					ULS.SendTraceTag(17053015u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing default port from listener {0}: {1}", current, text2);
					if (SPUtility.StsCompareStrings(text2, dataSource))
					{
						ULS.SendTraceTag(17053016u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Listener {0} equivalent to current DataSource {1}. No change needed", current, dataSource);
						flag = false;
						break;
					}
					text = text2;
				}
				ULS.SendTraceTag(17053017u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Listener {0} does not match DataSource {1}", current, dataSource);
				if (string.IsNullOrEmpty(text))
				{
					text = current;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		if (flag)
		{
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17053018u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "No listener found for group {0}", Name);
				throw new ArgumentException(SPResource.GetString("ContainsInvalidValue", Name, "availability_group_listeners", text));
			}
			ULS.SendTraceTag(17053019u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Changing database {0} DataSource from {1} to {2}", name, dataSource, text);
			db.UpdateDataSource(text);
			result = true;
		}
		return result;
	}

	private bool EnsureMultiSubnetFailover(SPDatabase db)
	{
		bool result = false;
		if (!db.MultiSubnetFailover)
		{
			ULS.SendTraceTag(17053020u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} not using MultiSubnetFailover yet. Ensure it does.", db.Name);
			db.MultiSubnetFailover = true;
			result = true;
		}
		return result;
	}

	private void EnsureFullRecovery(SPDatabase db)
	{
		string name = db.Name;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("IF (SELECT recovery_model_desc FROM sys.databases WHERE Name='{0}') <> 'FULL'", name);
		stringBuilder.AppendFormat(" BEGIN ALTER DATABASE [{0}] SET RECOVERY FULL END", name);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(17053021u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "If recovery model of database {0} is not FULL, make it FULL", name);
		ExecuteAvailabilityGroupSql(text);
	}

	private void EnsureDiskBackup(SPDatabase db)
	{
		string name = db.Name;
		string backupLocation = GetBackupLocation(db);
		if (string.IsNullOrEmpty(backupLocation))
		{
			ULS.SendTraceTag(17053022u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "EnsureDiskBackup cannot run without setting backup location of database {0}", name);
			string strMessage = SPResource.GetString("ArgumentNullExceptionMessage", "BackupLocation");
			throw new SPException(strMessage);
		}
		backupLocation = JoinPath(backupLocation, name + ".bak");
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 = (SELECT COUNT(*) FROM msdb..backupfile WHERE logical_name = '{0}')\r\n                BEGIN\r\n                    BACKUP DATABASE [{0}] TO DISK = N'{1}'\r\n                        WITH NOFORMAT, NOINIT, NAME = N'{0}-Full Database Backup', SKIP, NOREWIND, NOUNLOAD\r\n                END\r\n                ", new object[2] { name, backupLocation });
		ULS.SendTraceTag(17053023u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Backing up database {0} to {1}", name, backupLocation);
		ExecuteAvailabilityGroupSql(text);
	}

	internal bool DatabaseFullyJoined(SPDatabase db)
	{
		StringCollection replicas = GetReplicas(includePrimary: true);
		return DatabaseInReplicas(db, replicas);
	}

	internal bool DatabaseInReplicas(SPDatabase db, StringCollection replicas)
	{
		StringEnumerator enumerator = replicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!ReplicaHasDatabase(current, db))
				{
					return false;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return true;
	}

	internal bool ReplicaHasDatabase(string replica, SPDatabase db)
	{
		string name = db.Name;
		StringCollection replicaDatabases = GetReplicaDatabases(replica);
		bool flag = ContainsCaseInsensitive(replicaDatabases, name);
		string output = (flag ? "ReplicaHasDatabase found database {0} on replica {1}" : "ReplicaHasDatabase failed to find database {0} on replica {1}");
		ULS.SendTraceTag(17053024u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, output, name, replica);
		return flag;
	}

	private void BackupToAvailabilityShare(SPDatabase db)
	{
		string name = db.Name;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("BACKUP DATABASE [{0}]", name);
		string databaseBackupPath = GetDatabaseBackupPath(name);
		stringBuilder.AppendFormat(" TO DISK = N'{0}' WITH  COPY_ONLY, FORMAT, INIT, SKIP, REWIND, NOUNLOAD, COMPRESSION", databaseBackupPath);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(17053025u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Backing up {0} to availability group file share {1}", name, databaseBackupPath);
		ExecuteAvailabilityGroupSql(text);
	}

	private void RestoreToOtherReplicas(SPDatabase db, StringCollection replicas)
	{
		string name = db.Name;
		string databaseBackupPath = GetDatabaseBackupPath(name);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("RESTORE DATABASE [{0}]", name);
		stringBuilder.AppendFormat(" FROM DISK = N'{0}' WITH NORECOVERY, NOUNLOAD", databaseBackupPath);
		string text = stringBuilder.ToString();
		StringEnumerator enumerator = replicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (ReplicaHasDatabase(current, db))
				{
					ULS.SendTraceTag(17053026u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "RestoreToOtherReplicas: Database {0} already on replica {1}. Skipping", name, current);
				}
				else
				{
					ULS.SendTraceTag(17053027u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Restoring {0} to replica on {1}", name, current);
					SqlSession replicaSession = GetReplicaSession(current);
					ExecuteSqlHelper(replicaSession, text);
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private void BringReplicasOnline(SPDatabase db, StringCollection replicas)
	{
		string logId = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
		BackupLogToAvailabilityShare(db, logId);
		string name = db.Name;
		StringEnumerator enumerator = replicas.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (ReplicaHasDatabase(current, db))
				{
					ULS.SendTraceTag(17053056u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "BringReplicasOnline: Database {0} already on replica {1}. Skipping", name, current);
					continue;
				}
				ULS.SendTraceTag(17053057u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Restoring {0} log to replica on {1}", name, current);
				SqlSession replicaSession = GetReplicaSession(current);
				RestoreLogToReplica(replicaSession, db, logId);
				BringReplicaOnline(replicaSession, db);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private void BackupLogToAvailabilityShare(SPDatabase db, string logId)
	{
		string name = db.Name;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("BACKUP LOG [{0}]", name);
		string databaseLogBackupPath = GetDatabaseLogBackupPath(name, logId);
		stringBuilder.AppendFormat(" TO DISK = N'{0}' WITH NOFORMAT, NOINIT, NOSKIP, REWIND, NOUNLOAD, COMPRESSION", databaseLogBackupPath);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(17053058u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Backing up {0} log to availability group file share {1}", name, databaseLogBackupPath);
		ExecuteAvailabilityGroupSql(text);
	}

	private void RestoreLogToReplica(SqlSession sess, SPDatabase db, string logId)
	{
		string name = db.Name;
		string databaseLogBackupPath = GetDatabaseLogBackupPath(name, logId);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("RESTORE LOG [{0}]", name);
		stringBuilder.AppendFormat(" FROM DISK = N'{0}' WITH NORECOVERY, NOUNLOAD", databaseLogBackupPath);
		string text = stringBuilder.ToString();
		ExecuteSqlHelper(sess, text);
	}

	private void BringReplicaOnline(SqlSession sess, SPDatabase db)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                -- Wait for the replica to start communicating\r\n                begin try\r\n                    declare @conn bit\r\n                    declare @count int\r\n                    declare @replica_id uniqueidentifier\r\n                    declare @group_id uniqueidentifier\r\n                    set @conn = 0\r\n                    set @count = 30 -- wait for 5 minutes\r\n\r\n                    if (serverproperty('IsHadrEnabled') = 1)\r\n                        and (isnull((select member_state from master.sys.dm_hadr_cluster_members where upper(member_name COLLATE Latin1_General_CI_AS) = upper(cast(serverproperty('ComputerNamePhysicalNetBIOS') as nvarchar(256)) COLLATE Latin1_General_CI_AS)), 0) <> 0)\r\n                        and (isnull((select state from master.sys.database_mirroring_endpoints), 1) = 0)\r\n                    begin\r\n                        select @group_id = ags.group_id from master.sys.availability_groups as ags where name = N'{0}'\r\n                        select @replica_id = replicas.replica_id from master.sys.availability_replicas as replicas where upper(replicas.replica_server_name COLLATE Latin1_General_CI_AS) = upper(@@SERVERNAME COLLATE Latin1_General_CI_AS) and group_id = @group_id\r\n                        while @conn <> 1 and @count > 0\r\n                        begin\r\n                            set @conn = isnull((select connected_state from master.sys.dm_hadr_availability_replica_states as states where states.replica_id = @replica_id), 1)\r\n                            if @conn = 1\r\n                            begin\r\n                                -- exit loop when the replica is connected, or if the query cannot find the replica status\r\n                                break\r\n                            end\r\n                            waitfor delay '00:00:10'\r\n                            set @count = @count - 1\r\n                        end\r\n                    end\r\n                end try\r\n                begin catch\r\n                    -- If the wait loop fails, do not stop execution of the alter database statement\r\n                end catch\r\n                ALTER DATABASE [{1}] SET HADR AVAILABILITY GROUP = [{0}];\r\n                ", new object[2] { Name, db.Name });
		ExecuteSqlHelper(sess, text);
	}

	internal SqlSession GetReplicaSession(string replica)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionString);
		sqlConnectionStringBuilder.DataSource = replica;
		string text = sqlConnectionStringBuilder.ToString();
		ULS.SendTraceTag(17053059u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating SQL session to replica {0}: {1}", replica, text);
		return new SqlSession(text);
	}

	private void ExecuteAvailabilityGroupSql(string text)
	{
		ExecuteSqlHelper(Session, text);
	}

	private static void ExecuteSqlHelper(SqlSession session, string text)
	{
		using SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandType = CommandType.Text;
		ULS.SendTraceTag(17053060u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ExecuteSqlHelper at {0} running: {1}", session.ConnectionString, text);
		session.ExecuteNonQuery(sqlCommand);
	}

	private string GetDatabaseBackupPath(string dbName)
	{
		return JoinPath(FileShare, dbName + ".bak");
	}

	private string GetDatabaseLogBackupPath(string dbName, string logId)
	{
		return JoinPath(FileShare, dbName + "_" + logId + ".trn");
	}

	private static string JoinPath(string folder, string leaf)
	{
		if (string.IsNullOrEmpty(folder))
		{
			throw new ArgumentNullException(folder);
		}
		if ('\\' != folder[folder.Length - 1])
		{
			folder += "\\";
		}
		return folder + leaf;
	}

	private static bool ContainsCaseInsensitive(StringCollection coll, string memb)
	{
		StringEnumerator enumerator = coll.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (SPUtility.StsCompareStrings(current, memb))
				{
					return true;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return false;
	}

	internal StringCollection GetReplicas(bool includePrimary)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT replica_server_name FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON g.group_id = r.group_id\r\n                JOIN sys.dm_hadr_availability_replica_states s ON s.replica_id = r.replica_id\r\n                WHERE name = '{0}' {1}\r\n                ", new object[2]
		{
			Name,
			includePrimary ? "" : " AND role_desc <> 'PRIMARY'"
		});
		StringCollection stringCollection = new StringCollection();
		using SqlCommand command = new SqlCommand(text);
		ULS.SendTraceTag(17053061u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting SQL replicas: {0}", text);
		using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text2 = sqlDataReader.GetString(0);
			ULS.SendTraceTag(17053062u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetReplicas found SQL server: {0}", text2);
			stringCollection.Add(text2);
		}
		return stringCollection;
	}

	internal string GetPrimary()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT replica_server_name FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON g.group_id = r.group_id\r\n                JOIN sys.dm_hadr_availability_replica_states s ON s.replica_id = r.replica_id\r\n                WHERE name = '{0}' AND role_desc = 'PRIMARY'\r\n                ", new object[1] { Name });
		string text2 = null;
		using SqlCommand command = new SqlCommand(text);
		ULS.SendTraceTag(17053063u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting primary replica: {0}", text);
		using SqlDataReader sqlDataReader = Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			if (!string.IsNullOrEmpty(text2))
			{
				throw new ArgumentException(text2);
			}
			text2 = sqlDataReader.GetString(0);
			ULS.SendTraceTag(17053064u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetPrimary found SQL server: {0}", text2);
		}
		return text2;
	}
}
