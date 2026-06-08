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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200082E RID: 2094
	public class SPAvailabilityGroup : SPPersistedObject
	{
		// Token: 0x060055FF RID: 22015 RVA: 0x00299B43 File Offset: 0x00297D43
		public SPAvailabilityGroup()
		{
		}

		// Token: 0x06005600 RID: 22016 RVA: 0x00299B4B File Offset: 0x00297D4B
		public SPAvailabilityGroup(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x06005601 RID: 22017 RVA: 0x00299B58 File Offset: 0x00297D58
		internal static SPAvailabilityGroup EnsureInFarm(string name, SPFarm farm)
		{
			SPAvailabilityGroup spavailabilityGroup = SPAvailabilityGroup.GetFromFarm(name, farm);
			if (null == spavailabilityGroup)
			{
				spavailabilityGroup = new SPAvailabilityGroup(name, farm);
				spavailabilityGroup.Update();
			}
			return spavailabilityGroup;
		}

		// Token: 0x06005602 RID: 22018 RVA: 0x00299B85 File Offset: 0x00297D85
		internal static SPAvailabilityGroup GetFromFarm(string name, SPFarm farm)
		{
			return farm.GetChild<SPAvailabilityGroup>(name);
		}

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06005603 RID: 22019 RVA: 0x00299B8E File Offset: 0x00297D8E
		// (set) Token: 0x06005604 RID: 22020 RVA: 0x00299B96 File Offset: 0x00297D96
		internal string FileShare
		{
			get
			{
				return this.m_fileShare;
			}
			set
			{
				this.m_fileShare = value;
			}
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x00299BA0 File Offset: 0x00297DA0
		private string GetBackupLocation(SPDatabase db)
		{
			string text = db.BackupLocation;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17052899U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0} backup location not registered. Defaulting to availability group share {0}", new object[] { db.Name, this.FileShare });
				text = this.FileShare;
			}
			return text;
		}

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06005606 RID: 22022 RVA: 0x00299BF4 File Offset: 0x00297DF4
		// (set) Token: 0x06005607 RID: 22023 RVA: 0x00299BFC File Offset: 0x00297DFC
		private string ConnectionString
		{
			get
			{
				return this.m_connectionString;
			}
			set
			{
				this.m_connectionString = value;
			}
		}

		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x06005608 RID: 22024 RVA: 0x00299C08 File Offset: 0x00297E08
		public string Listener
		{
			get
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.ConnectionString);
				return sqlConnectionStringBuilder.DataSource;
			}
		}

		// Token: 0x06005609 RID: 22025 RVA: 0x00299C28 File Offset: 0x00297E28
		internal StringCollection GetDatabases()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT database_name FROM sys.availability_databases_cluster c\r\n                JOIN sys.availability_groups g ON g.group_id = c.group_id\r\n                WHERE name = '{0}'\r\n                ", new object[] { this.Name });
			StringCollection stringCollection = new StringCollection();
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052928U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting databases in availability group: {0}", new object[] { text });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17052929U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetDatabases found database: {0}", new object[] { @string });
						stringCollection.Add(@string);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x0600560A RID: 22026 RVA: 0x00299D10 File Offset: 0x00297F10
		internal StringCollection GetReplicaDatabases(string replica)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT database_name FROM sys.dm_hadr_database_replica_cluster_states d\r\n                JOIN sys.availability_replicas r ON r.replica_id = d.replica_id\r\n                WHERE is_database_joined = 1 AND replica_server_name = '{0}'\r\n                ", new object[] { replica });
			StringCollection stringCollection = new StringCollection();
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052930U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting databases joined to replica: {0}", new object[] { text });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17052931U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetReplicaDatabases found database: {0}", new object[] { @string });
						stringCollection.Add(@string);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x0600560B RID: 22027 RVA: 0x00299DF4 File Offset: 0x00297FF4
		internal StringCollection GetListeners()
		{
			return this.GetListeners(this.Session);
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x00299E04 File Offset: 0x00298004
		private StringCollection GetListeners(SqlSession session)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT dns_name, port FROM sys.availability_group_listeners l\r\n                JOIN sys.availability_groups g ON g.group_id = l.group_id\r\n                WHERE name = '{0}'\r\n                ", new object[] { this.Name });
			StringCollection stringCollection = new StringCollection();
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052932U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting listeners for availability group: {0}", new object[] { text });
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						int @int = sqlDataReader.GetInt32(1);
						ULS.SendTraceTag(17052933U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetListeners found dns_name {0}, port {1}", new object[] { @string, @int });
						stringCollection.Add(@string + "," + @int);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x00299F0C File Offset: 0x0029810C
		internal static bool UsesAvailabilityConnection(SPDatabase db)
		{
			string name = db.Name;
			if (!SPAvailabilityGroup.SupportsAvailabilityGroups(db))
			{
				ULS.SendTraceTag(17052934U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} does not support availability group connections", new object[] { name });
				return false;
			}
			string dataSource = db.ConnectionString.DataSource;
			ULS.SendTraceTag(17052935U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} uses datasource {1}", new object[] { name, dataSource });
			string text = string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(*) FROM sys.availability_group_listeners WHERE dns_name = '{0}'", new object[] { dataSource });
			int num = 0;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052936U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Looking for DataSource among availability group listeners: {0}", new object[] { text });
				SqlSession sessionFromDatabase = SPAvailabilityGroup.GetSessionFromDatabase(db);
				using (SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt32(0);
						ULS.SendTraceTag(17052937U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Found {0} availability group listener(s) named {1}", new object[] { num, dataSource });
					}
				}
			}
			return 0 < num;
		}

		// Token: 0x0600560E RID: 22030 RVA: 0x0029A068 File Offset: 0x00298268
		internal static string GetAvailabilityGroupFromConnection(SPDatabase db)
		{
			if (!SPAvailabilityGroup.UsesAvailabilityConnection(db))
			{
				return null;
			}
			string dataSource = db.ConnectionString.DataSource;
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT name FROM sys.availability_groups g\r\n                JOIN sys.availability_group_listeners l ON g.group_id = l.group_id\r\n                WHERE dns_name = '{0}'\r\n                ", new object[] { dataSource });
			string text2 = null;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052938U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Looking up availability group for listener: {0}", new object[] { text });
				SqlSession sessionFromDatabase = SPAvailabilityGroup.GetSessionFromDatabase(db);
				using (SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						text2 = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17052939U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found group {0} for listener {1}", new object[] { text2, dataSource });
					}
				}
			}
			return text2;
		}

		// Token: 0x0600560F RID: 22031 RVA: 0x0029A160 File Offset: 0x00298360
		internal bool DatabaseUsingOtherHADR(SPDatabase db)
		{
			string name = db.Name;
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                DECLARE @group sysname\r\n                    , @mirror int\r\n\r\n                SELECT @group = COUNT(*) FROM sys.availability_groups g\r\n                JOIN sys.availability_databases_cluster c ON g.group_id = c.group_id\r\n                WHERE database_name = '{0}' AND\r\n                    name <> '{1}'\r\n\r\n                SELECT @mirror = COUNT(*) FROM sys.database_mirroring_witnesses\r\n                WHERE database_name = '{0}'\r\n\r\n                SELECT @group + @mirror\r\n                ", new object[] { name, this.Name });
			bool flag = false;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052940U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Looking up HADR for database: {0}", new object[] { text });
				SqlSession sessionFromDatabase = SPAvailabilityGroup.GetSessionFromDatabase(db);
				using (SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						int @int = sqlDataReader.GetInt32(0);
						if (@int != 0)
						{
							ULS.SendTraceTag(17052941U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is already mirrored or in another availability group.", new object[] { name });
							flag = true;
							break;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06005610 RID: 22032 RVA: 0x0029A258 File Offset: 0x00298458
		internal static bool SupportsAvailabilityGroups(SPDatabase db)
		{
			string name = db.Name;
			try
			{
				string text = "\r\n                    SELECT CASE WHEN SERVERPROPERTY('IsHadrEnabled') = 1\r\n                        THEN 1\r\n                        ELSE 0\r\n                    END\r\n                    ";
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					ULS.SendTraceTag(17052942U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Checking database {0} for availability group support: {1}", new object[] { name, text });
					SqlSession sessionFromDatabase = SPAvailabilityGroup.GetSessionFromDatabase(db);
					using (SqlDataReader sqlDataReader = sessionFromDatabase.ExecuteReader(sqlCommand))
					{
						if (sqlDataReader.Read())
						{
							int @int = sqlDataReader.GetInt32(0);
							ULS.SendTraceTag(17052943U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} has IsHadrEnabled set to {1}", new object[] { name, @int });
							return 1 == @int;
						}
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(17052944U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "SupportsAvailabilityGroups failed on database {0} - it may not be ready: {1}", new object[] { name, ex.Message });
			}
			return false;
		}

		// Token: 0x06005611 RID: 22033 RVA: 0x0029A380 File Offset: 0x00298580
		public void AddDatabase(SPDatabase db)
		{
			this.EnsureConnectionString(db);
			if (!this.EnsureReplicaPermissions())
			{
				return;
			}
			this.EnsureAvailabilityGroupPrerequisites(db);
			this.RegisterInAvailabilityGroup(db);
			this.ReplicateDatabase(db);
			this.UpdateObjectModel(db);
		}

		// Token: 0x06005612 RID: 22034 RVA: 0x0029A3B0 File Offset: 0x002985B0
		internal void RemoveDatabase(string dbName, bool deleteSecondaries)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 <> (SELECT COUNT(*) FROM sys.availability_databases_cluster c\r\n                    JOIN sys.availability_groups g ON g.group_id = c.group_id\r\n                    WHERE name = '{0}' AND database_name = '{1}')\r\n                BEGIN\r\n                    ALTER AVAILABILITY GROUP [{0}]\r\n                    REMOVE DATABASE [{1}];\r\n                END\r\n                ", new object[] { this.Name, dbName });
			ULS.SendTraceTag(17052945U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing database {0} from availability group {1}", new object[] { dbName, this.Name });
			this.ExecuteAvailabilityGroupSql(text);
			if (deleteSecondaries)
			{
				StringCollection replicas = this.GetReplicas(false);
				foreach (string text2 in replicas)
				{
					ULS.SendTraceTag(17052946U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing database {0} from secondary {1}", new object[] { dbName, text2 });
					SqlSession replicaSession = this.GetReplicaSession(text2);
					text = string.Format(CultureInfo.InvariantCulture, "EXEC msdb.dbo.sp_delete_database_backuphistory @database_name = N'{0}'", new object[] { dbName });
					SPAvailabilityGroup.ExecuteSqlHelper(replicaSession, text);
					SPDatabase.ExecuteDrop(replicaSession, dbName, false);
				}
			}
		}

		// Token: 0x06005613 RID: 22035 RVA: 0x0029A4CC File Offset: 0x002986CC
		public void RemoveDatabase(SPDatabase db, bool deleteSecondaries)
		{
			string name = db.Name;
			string primary = this.GetPrimary();
			ULS.SendTraceTag(17052947U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "RemoveDatabase updating database {0} connection string to use former primary {1}", new object[] { name, primary });
			db.ChangeDatabaseInstance(primary);
			ULS.SendTraceTag(17052948U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering core removal of database {0} from {1}", new object[] { name, this.Name });
			this.RemoveDatabase(name, deleteSecondaries);
			db.AvailabilityGroup = null;
			if (db.MultiSubnetFailover)
			{
				ULS.SendTraceTag(17052949U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing MultiSubnetFailover from database {0}.", new object[] { name });
				db.MultiSubnetFailover = false;
			}
			db.Update();
		}

		// Token: 0x06005614 RID: 22036 RVA: 0x0029A588 File Offset: 0x00298788
		public void ForceFailover(string newPrimary, string newSyncReplicas)
		{
			char[] array = new char[] { ',' };
			string[] array2 = newSyncReplicas.Split(array);
			StringCollection stringCollection = new StringCollection();
			foreach (string text in array2)
			{
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(17052950U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ForceFailover: Ignoring empty replica name.");
				}
				else
				{
					ULS.SendTraceTag(17052951U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Found replica {0} in newSyncReplicas", new object[] { text });
					stringCollection.Add(text);
				}
			}
			this.ForceFailover(newPrimary, stringCollection);
		}

		// Token: 0x06005615 RID: 22037 RVA: 0x0029A628 File Offset: 0x00298828
		public void ForceFailover(string newPrimary, StringCollection newSyncReplicas)
		{
			ULS.SendTraceTag(17052952U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Failing over to new primary {0}", new object[] { newPrimary });
			StringCollection replicas = this.GetReplicas(true);
			if (!SPAvailabilityGroup.ContainsCaseInsensitive(replicas, newPrimary))
			{
				ULS.SendTraceTag(17052953U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ForceFailover: New primary {0} not found in list of replicas", new object[] { newPrimary });
				throw new ArgumentException(SPResource.GetString("ValueNotFound", new object[] { newPrimary }));
			}
			foreach (string text in newSyncReplicas)
			{
				if (!SPAvailabilityGroup.ContainsCaseInsensitive(replicas, text))
				{
					ULS.SendTraceTag(17052954U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ForceFailover: New sync replica {0} not found in list of replicas", new object[] { text });
					throw new ArgumentException(SPResource.GetString("ValueNotFound", new object[] { text }));
				}
			}
			SqlSession replicaSession = this.GetReplicaSession(newPrimary);
			string text2 = string.Format(CultureInfo.InvariantCulture, "ALTER AVAILABILITY GROUP [{0}] FORCE_FAILOVER_ALLOW_DATA_LOSS", new object[] { this.Name });
			SPAvailabilityGroup.ExecuteSqlHelper(replicaSession, text2);
			this.EnsureDatabasesResumed(replicas);
			foreach (string text3 in replicas)
			{
				bool flag;
				if (SPUtility.StsCompareStrings(text3, newPrimary))
				{
					ULS.SendTraceTag(17052955U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Updating settings on new primary {0}", new object[] { text3 });
					flag = true;
				}
				else if (SPAvailabilityGroup.ContainsCaseInsensitive(newSyncReplicas, text3))
				{
					ULS.SendTraceTag(17052956U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Updating settings on new sync replica {0}", new object[] { text3 });
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(17052957U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ForceFailover: Updating settings on new async replica {0}", new object[] { text3 });
					flag = false;
				}
				this.SetReplicaAvailabilityMode(text3, flag);
			}
		}

		// Token: 0x06005616 RID: 22038 RVA: 0x0029A85C File Offset: 0x00298A5C
		internal bool ReplicaIsSynchronous(string replica)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n            SELECT availability_mode_desc FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON r.group_id = g.group_id\r\n                WHERE replica_server_name = '{0}'\r\n                    AND name ='{1}'\r\n            ", new object[] { replica, this.Name });
			string text2 = null;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052958U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Look up availability mode of replica: {0}", new object[] { replica });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						text2 = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17052959U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found availability mode {0} for replica {1}", new object[] { text2, replica });
					}
				}
			}
			bool flag;
			if (SPUtility.StsCompareStrings(text2, "SYNCHRONOUS_COMMIT"))
			{
				flag = true;
			}
			else
			{
				if (!SPUtility.StsCompareStrings(text2, "ASYNCHRONOUS_COMMIT"))
				{
					ULS.SendTraceTag(17052960U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Found unknown availability mode {0} for replica {1}. Please make sure it is configured correctly.", new object[] { text2, replica });
					throw new ArgumentException(SPResource.GetString("ContainsInvalidValue", new object[] { replica, "availability_mode_desc", text2 }));
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06005617 RID: 22039 RVA: 0x0029A9BC File Offset: 0x00298BBC
		internal void SetReplicaAvailabilityMode(string replica, bool synchronous)
		{
			if (synchronous == this.ReplicaIsSynchronous(replica))
			{
				ULS.SendTraceTag(17052961U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SetReplicaAvailabilityMode returning. Replica {0} availability mode does not need to change.", new object[] { replica });
				return;
			}
			if (!synchronous)
			{
				ULS.SendTraceTag(17052962U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Set replica {0} to manual failover before marking it async.", new object[] { replica });
				string text = string.Format(CultureInfo.InvariantCulture, "\r\n                    ALTER AVAILABILITY GROUP [{1}]\r\n                        MODIFY REPLICA ON N'{0}'\r\n                        WITH (FAILOVER_MODE = MANUAL)\r\n                    ", new object[] { replica, this.Name });
				this.ExecuteAvailabilityGroupSql(text);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n                ALTER AVAILABILITY GROUP [{1}]\r\n                    MODIFY REPLICA ON N'{0}'\r\n                    WITH (AVAILABILITY_MODE = {2})\r\n                ", new object[]
			{
				replica,
				this.Name,
				synchronous ? "SYNCHRONOUS_COMMIT" : "ASYNCHRONOUS_COMMIT"
			});
			this.ExecuteAvailabilityGroupSql(text2);
		}

		// Token: 0x06005618 RID: 22040 RVA: 0x0029AA90 File Offset: 0x00298C90
		internal void EnsureDatabasesResumed(StringCollection replicas)
		{
			int i = 10;
			while (i > 0)
			{
				i--;
				foreach (string text in replicas)
				{
					this.ResumeReplicaDatabases(text);
				}
				int num = 0;
				foreach (string text2 in replicas)
				{
					StringCollection suspendedDatabases = this.GetSuspendedDatabases(text2);
					int count = suspendedDatabases.Count;
					ULS.SendTraceTag(17052963U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureDatabasesResumed: {0} databases suspended on {1}", new object[] { count, text2 });
					num += count;
				}
				if (num == 0)
				{
					ULS.SendTraceTag(17052992U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureDatabasesResumed: No more suspended databases");
					return;
				}
				ULS.SendTraceTag(17052993U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureDatabasesResumed: {0} databases are still suspended. Retries remaining: {1}", new object[] { num, i });
				if (i == 0)
				{
					ULS.SendTraceTag(17052994U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "EnsureDatabasesResumed: Timed out trying to resume suspended databases");
					throw new TimeoutException("EnsureDatabasesResumed");
				}
				Thread.Sleep(30000);
			}
		}

		// Token: 0x06005619 RID: 22041 RVA: 0x0029ABFC File Offset: 0x00298DFC
		internal void ResumeReplicaDatabases(string replica)
		{
			ULS.SendTraceTag(17052995U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ResumeReplicaDatabases: resuming suspended databases on {0}", new object[] { replica });
			string text = string.Format(CultureInfo.InvariantCulture, "DECLARE cur CURSOR FOR \r\n            SELECT database_name FROM sys.availability_databases_cluster d\r\n                JOIN sys.dm_hadr_database_replica_states s ON d.group_database_id = s.group_database_id\r\n                JOIN sys.availability_replicas r ON s.replica_id = r.replica_id\r\n                WHERE is_suspended = 1 AND replica_server_name = '{0}'\r\n            \r\n\r\n                OPEN cur\r\n                    DECLARE @dbName varchar(max)\r\n                    FETCH NEXT FROM cur INTO @dbName\r\n\r\n                    WHILE @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        DECLARE @q varchar(max)\r\n                        SET @q = 'ALTER DATABASE [' + @dbName + '] SET HADR RESUME;'\r\n                        EXEC(@q)\r\n                        FETCH NEXT FROM cur INTO @dbName\r\n                    END\r\n                CLOSE cur\r\n                DEALLOCATE cur\r\n                ", new object[] { replica });
			SqlSession replicaSession = this.GetReplicaSession(replica);
			SPAvailabilityGroup.ExecuteSqlHelper(replicaSession, text);
		}

		// Token: 0x0600561A RID: 22042 RVA: 0x0029AC58 File Offset: 0x00298E58
		internal StringCollection GetSuspendedDatabases(string replica)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n            SELECT database_name FROM sys.availability_databases_cluster d\r\n                JOIN sys.dm_hadr_database_replica_states s ON d.group_database_id = s.group_database_id\r\n                JOIN sys.availability_replicas r ON s.replica_id = r.replica_id\r\n                WHERE is_suspended = 1 AND replica_server_name = '{0}'\r\n            ", new object[] { replica });
			StringCollection stringCollection = new StringCollection();
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17052996U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting suspended databases in replica: {0}", new object[] { replica });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17052997U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetSuspendedDatabases found database: {0}", new object[] { @string });
						stringCollection.Add(@string);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x0600561B RID: 22043 RVA: 0x0029AD3C File Offset: 0x00298F3C
		internal void EnsureConnectionString(SPDatabase db)
		{
			bool flag = false;
			if (this.EnsureDatabaseConnectionString(db))
			{
				flag = true;
			}
			string databaseConnectionString = db.DatabaseConnectionString;
			string text = new SqlConnectionStringBuilder(databaseConnectionString)
			{
				InitialCatalog = "master",
				Pooling = false
			}.ToString();
			ULS.SendTraceTag(17052998U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureConnectionString: Generated connection {0} from database {1}", new object[] { text, databaseConnectionString });
			if (string.IsNullOrEmpty(this.ConnectionString))
			{
				ULS.SendTraceTag(17052999U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureConnectionString: Using connection {0} from database {1}", new object[] { text, db.Name });
				this.ConnectionString = text;
				flag = true;
			}
			else if (!SPUtility.StsCompareStrings(this.ConnectionString, text))
			{
				ULS.SendTraceTag(17053000U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureConnectionString: Stored connection {0} does not match database connection {1}", new object[] { this.ConnectionString, text });
				this.ConnectionString = text;
				flag = true;
			}
			if (flag)
			{
				if (!this.IsAvailabilityGroup(this.Name))
				{
					ULS.SendTraceTag(17053001U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "EnsureConnectionString: Availability group {0} not found in database connection {1}", new object[] { this.Name, text });
					throw new ArgumentException(SPResource.GetString("ValueNotFound", new object[] { this.Name }));
				}
				this.Update();
			}
		}

		// Token: 0x0600561C RID: 22044 RVA: 0x0029AEA0 File Offset: 0x002990A0
		private bool IsAvailabilityGroup(string name)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT COUNT(*) FROM sys.availability_groups\r\n                WHERE name = '{0}'\r\n                ", new object[] { name });
			int num = 0;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17053002U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Looking up availability group name: {0}", new object[] { text });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt32(0);
						ULS.SendTraceTag(17053003U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Found {0} availability group named {1}", new object[] { num, name });
					}
				}
			}
			return 0 != num;
		}

		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x0600561D RID: 22045 RVA: 0x0029AF84 File Offset: 0x00299184
		private SqlSession Session
		{
			get
			{
				if (string.IsNullOrEmpty(this.ConnectionString))
				{
					string @string = SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "ConnectionString" });
					throw new SPException(@string);
				}
				ULS.SendTraceTag(17053004U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating session from {0}", new object[] { this.ConnectionString });
				return new SqlSession(this.ConnectionString, null);
			}
		}

		// Token: 0x0600561E RID: 22046 RVA: 0x0029AFF3 File Offset: 0x002991F3
		private static SqlSession GetSessionFromDatabase(SPDatabase db)
		{
			return SPDatabaseServiceInstance.GetMasterSessionForProvisioning(db.DatabaseConnectionString);
		}

		// Token: 0x0600561F RID: 22047 RVA: 0x0029B000 File Offset: 0x00299200
		internal bool EnsureReplicaPermissions()
		{
			SPFarm farm = base.Farm;
			if (null == farm)
			{
				ULS.SendTraceTag(17053005U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureReplicaPermissions waiting on local farm");
				return false;
			}
			SPProcessAccount defaultServiceAccount = farm.DefaultServiceAccount;
			if (defaultServiceAccount == null)
			{
				ULS.SendTraceTag(17053006U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureReplicaPermissions waiting on default service account");
				return false;
			}
			string text = defaultServiceAccount.LookupName();
			ULS.SendTraceTag(17053007U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "EnsureReplicaPermissions granting access to farm account {0}", new object[] { text });
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 = (SELECT COUNT(*) FROM master.dbo.syslogins WHERE name='{0}')\r\n                BEGIN\r\n                    CREATE LOGIN [{0}] FROM WINDOWS WITH DEFAULT_DATABASE=[master]\r\n                END\r\n                ", new object[] { text });
			SecurityIdentifier securityIdentifier = defaultServiceAccount.SecurityIdentifier;
			StringCollection replicas = this.GetReplicas(false);
			foreach (string text3 in replicas)
			{
				SqlSession replicaSession = this.GetReplicaSession(text3);
				SPAvailabilityGroup.ExecuteSqlHelper(replicaSession, text2);
				SPDatabase.ExecuteGrantServerAccess(replicaSession, securityIdentifier, "dbcreator");
				SPDatabase.ExecuteGrantServerAccess(replicaSession, securityIdentifier, "securityadmin");
			}
			return true;
		}

		// Token: 0x06005620 RID: 22048 RVA: 0x0029B128 File Offset: 0x00299328
		private void EnsureAvailabilityGroupPrerequisites(SPDatabase db)
		{
			this.EnsureFullRecovery(db);
			this.EnsureDiskBackup(db);
		}

		// Token: 0x06005621 RID: 22049 RVA: 0x0029B138 File Offset: 0x00299338
		private void RegisterInAvailabilityGroup(SPDatabase db)
		{
			string name = db.Name;
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 = (SELECT COUNT(*) FROM sys.availability_databases_cluster c\r\n                    JOIN sys.availability_groups g ON g.group_id = c.group_id\r\n                    WHERE name = '{0}' AND database_name = '{1}')\r\n                BEGIN\r\n                    ALTER AVAILABILITY GROUP [{0}] ADD DATABASE [{1}]\r\n                END\r\n                ", new object[] { this.Name, name });
			ULS.SendTraceTag(17053008U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Registering database {0} in availability group {1}", new object[] { name, this.Name });
			this.ExecuteAvailabilityGroupSql(text);
		}

		// Token: 0x06005622 RID: 22050 RVA: 0x0029B1A4 File Offset: 0x002993A4
		private void ReplicateDatabase(SPDatabase db)
		{
			StringCollection replicas = this.GetReplicas(false);
			if (this.DatabaseInReplicas(db, replicas))
			{
				ULS.SendTraceTag(17053009U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping ReplicateDatabase. Database {0} appears to be fine", new object[] { db.Name });
				return;
			}
			this.BackupToAvailabilityShare(db);
			this.RestoreToOtherReplicas(db, replicas);
			this.BringReplicasOnline(db, replicas);
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x0029B204 File Offset: 0x00299404
		internal void UpdateObjectModel(SPDatabase db)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(db.AvailabilityGroupName))
			{
				ULS.SendTraceTag(17053010U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Ensure database {0} is connected to availability group {1}", new object[] { db.Name, this.Name });
				db.AvailabilityGroupName = this.Name;
				flag = true;
			}
			if (flag)
			{
				db.Update();
			}
		}

		// Token: 0x06005624 RID: 22052 RVA: 0x0029B268 File Offset: 0x00299468
		internal void GrantReplicasAccess(SecurityIdentifier sid, string role)
		{
			ULS.SendTraceTag(17053011U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting {0} role to SID {1} on other servers in availability group {2}.", new object[]
			{
				role,
				sid.ToString(),
				this.Name
			});
			StringCollection replicas = this.GetReplicas(false);
			foreach (string text in replicas)
			{
				ULS.SendTraceTag(17053012U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting access to replica {0}", new object[] { text });
				SqlSession replicaSession = this.GetReplicaSession(text);
				SPDatabase.ExecuteGrantServerAccess(replicaSession, sid, role);
			}
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x0029B328 File Offset: 0x00299528
		private bool EnsureDatabaseConnectionString(SPDatabase db)
		{
			bool flag = this.EnsureMultiSubnetFailover(db);
			bool flag2 = true;
			string name = db.Name;
			SafeSqlConnectionStringBuilder connectionString = db.ConnectionString;
			string dataSource = connectionString.DataSource;
			ULS.SendTraceTag(17053013U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} currently using DataSource {1}", new object[] { name, dataSource });
			SqlSession sessionFromDatabase = SPAvailabilityGroup.GetSessionFromDatabase(db);
			StringCollection listeners = this.GetListeners(sessionFromDatabase);
			string text = null;
			foreach (string text2 in listeners)
			{
				if (SPUtility.StsCompareStrings(text2, dataSource))
				{
					ULS.SendTraceTag(17053014U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Listener {0} matches current DataSource {1}. No change needed", new object[] { text2, dataSource });
					flag2 = false;
					break;
				}
				if (text2.EndsWith(",1433", StringComparison.Ordinal))
				{
					int num = text2.IndexOf(',');
					string text3 = text2.Substring(0, num);
					ULS.SendTraceTag(17053015U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Removing default port from listener {0}: {1}", new object[] { text2, text3 });
					if (SPUtility.StsCompareStrings(text3, dataSource))
					{
						ULS.SendTraceTag(17053016U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Listener {0} equivalent to current DataSource {1}. No change needed", new object[] { text2, dataSource });
						flag2 = false;
						break;
					}
					text = text3;
				}
				ULS.SendTraceTag(17053017U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Listener {0} does not match DataSource {1}", new object[] { text2, dataSource });
				if (string.IsNullOrEmpty(text))
				{
					text = text2;
				}
			}
			if (flag2)
			{
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(17053018U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "No listener found for group {0}", new object[] { this.Name });
					throw new ArgumentException(SPResource.GetString("ContainsInvalidValue", new object[] { this.Name, "availability_group_listeners", text }));
				}
				ULS.SendTraceTag(17053019U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Changing database {0} DataSource from {1} to {2}", new object[] { name, dataSource, text });
				db.UpdateDataSource(text);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005626 RID: 22054 RVA: 0x0029B5A0 File Offset: 0x002997A0
		private bool EnsureMultiSubnetFailover(SPDatabase db)
		{
			bool flag = false;
			if (!db.MultiSubnetFailover)
			{
				ULS.SendTraceTag(17053020U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} not using MultiSubnetFailover yet. Ensure it does.", new object[] { db.Name });
				db.MultiSubnetFailover = true;
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x0029B5E8 File Offset: 0x002997E8
		private void EnsureFullRecovery(SPDatabase db)
		{
			string name = db.Name;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("IF (SELECT recovery_model_desc FROM sys.databases WHERE Name='{0}') <> 'FULL'", name);
			stringBuilder.AppendFormat(" BEGIN ALTER DATABASE [{0}] SET RECOVERY FULL END", name);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(17053021U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "If recovery model of database {0} is not FULL, make it FULL", new object[] { name });
			this.ExecuteAvailabilityGroupSql(text);
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x0029B64C File Offset: 0x0029984C
		private void EnsureDiskBackup(SPDatabase db)
		{
			string name = db.Name;
			string text = this.GetBackupLocation(db);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17053022U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "EnsureDiskBackup cannot run without setting backup location of database {0}", new object[] { name });
				string @string = SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "BackupLocation" });
				throw new SPException(@string);
			}
			text = SPAvailabilityGroup.JoinPath(text, name + ".bak");
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n                IF 0 = (SELECT COUNT(*) FROM msdb..backupfile WHERE logical_name = '{0}')\r\n                BEGIN\r\n                    BACKUP DATABASE [{0}] TO DISK = N'{1}'\r\n                        WITH NOFORMAT, NOINIT, NAME = N'{0}-Full Database Backup', SKIP, NOREWIND, NOUNLOAD\r\n                END\r\n                ", new object[] { name, text });
			ULS.SendTraceTag(17053023U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Backing up database {0} to {1}", new object[] { name, text });
			this.ExecuteAvailabilityGroupSql(text2);
		}

		// Token: 0x06005629 RID: 22057 RVA: 0x0029B724 File Offset: 0x00299924
		internal bool DatabaseFullyJoined(SPDatabase db)
		{
			StringCollection replicas = this.GetReplicas(true);
			return this.DatabaseInReplicas(db, replicas);
		}

		// Token: 0x0600562A RID: 22058 RVA: 0x0029B744 File Offset: 0x00299944
		internal bool DatabaseInReplicas(SPDatabase db, StringCollection replicas)
		{
			foreach (string text in replicas)
			{
				if (!this.ReplicaHasDatabase(text, db))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x0029B7A0 File Offset: 0x002999A0
		internal bool ReplicaHasDatabase(string replica, SPDatabase db)
		{
			string name = db.Name;
			StringCollection replicaDatabases = this.GetReplicaDatabases(replica);
			bool flag = SPAvailabilityGroup.ContainsCaseInsensitive(replicaDatabases, name);
			string text = (flag ? "ReplicaHasDatabase found database {0} on replica {1}" : "ReplicaHasDatabase failed to find database {0} on replica {1}");
			ULS.SendTraceTag(17053024U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, text, new object[] { name, replica });
			return flag;
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x0029B7FC File Offset: 0x002999FC
		private void BackupToAvailabilityShare(SPDatabase db)
		{
			string name = db.Name;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("BACKUP DATABASE [{0}]", name);
			string databaseBackupPath = this.GetDatabaseBackupPath(name);
			stringBuilder.AppendFormat(" TO DISK = N'{0}' WITH  COPY_ONLY, FORMAT, INIT, SKIP, REWIND, NOUNLOAD, COMPRESSION", databaseBackupPath);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(17053025U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Backing up {0} to availability group file share {1}", new object[] { name, databaseBackupPath });
			this.ExecuteAvailabilityGroupSql(text);
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x0029B870 File Offset: 0x00299A70
		private void RestoreToOtherReplicas(SPDatabase db, StringCollection replicas)
		{
			string name = db.Name;
			string databaseBackupPath = this.GetDatabaseBackupPath(name);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("RESTORE DATABASE [{0}]", name);
			stringBuilder.AppendFormat(" FROM DISK = N'{0}' WITH NORECOVERY, NOUNLOAD", databaseBackupPath);
			string text = stringBuilder.ToString();
			foreach (string text2 in replicas)
			{
				if (this.ReplicaHasDatabase(text2, db))
				{
					ULS.SendTraceTag(17053026U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "RestoreToOtherReplicas: Database {0} already on replica {1}. Skipping", new object[] { name, text2 });
				}
				else
				{
					ULS.SendTraceTag(17053027U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Restoring {0} to replica on {1}", new object[] { name, text2 });
					SqlSession replicaSession = this.GetReplicaSession(text2);
					SPAvailabilityGroup.ExecuteSqlHelper(replicaSession, text);
				}
			}
		}

		// Token: 0x0600562E RID: 22062 RVA: 0x0029B970 File Offset: 0x00299B70
		private void BringReplicasOnline(SPDatabase db, StringCollection replicas)
		{
			string text = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
			this.BackupLogToAvailabilityShare(db, text);
			string name = db.Name;
			foreach (string text2 in replicas)
			{
				if (this.ReplicaHasDatabase(text2, db))
				{
					ULS.SendTraceTag(17053056U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "BringReplicasOnline: Database {0} already on replica {1}. Skipping", new object[] { name, text2 });
				}
				else
				{
					ULS.SendTraceTag(17053057U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Restoring {0} log to replica on {1}", new object[] { name, text2 });
					SqlSession replicaSession = this.GetReplicaSession(text2);
					this.RestoreLogToReplica(replicaSession, db, text);
					this.BringReplicaOnline(replicaSession, db);
				}
			}
		}

		// Token: 0x0600562F RID: 22063 RVA: 0x0029BA68 File Offset: 0x00299C68
		private void BackupLogToAvailabilityShare(SPDatabase db, string logId)
		{
			string name = db.Name;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("BACKUP LOG [{0}]", name);
			string databaseLogBackupPath = this.GetDatabaseLogBackupPath(name, logId);
			stringBuilder.AppendFormat(" TO DISK = N'{0}' WITH NOFORMAT, NOINIT, NOSKIP, REWIND, NOUNLOAD, COMPRESSION", databaseLogBackupPath);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(17053058U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Backing up {0} log to availability group file share {1}", new object[] { name, databaseLogBackupPath });
			this.ExecuteAvailabilityGroupSql(text);
		}

		// Token: 0x06005630 RID: 22064 RVA: 0x0029BAE0 File Offset: 0x00299CE0
		private void RestoreLogToReplica(SqlSession sess, SPDatabase db, string logId)
		{
			string name = db.Name;
			string databaseLogBackupPath = this.GetDatabaseLogBackupPath(name, logId);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("RESTORE LOG [{0}]", name);
			stringBuilder.AppendFormat(" FROM DISK = N'{0}' WITH NORECOVERY, NOUNLOAD", databaseLogBackupPath);
			string text = stringBuilder.ToString();
			SPAvailabilityGroup.ExecuteSqlHelper(sess, text);
		}

		// Token: 0x06005631 RID: 22065 RVA: 0x0029BB2C File Offset: 0x00299D2C
		private void BringReplicaOnline(SqlSession sess, SPDatabase db)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                -- Wait for the replica to start communicating\r\n                begin try\r\n                    declare @conn bit\r\n                    declare @count int\r\n                    declare @replica_id uniqueidentifier\r\n                    declare @group_id uniqueidentifier\r\n                    set @conn = 0\r\n                    set @count = 30 -- wait for 5 minutes\r\n\r\n                    if (serverproperty('IsHadrEnabled') = 1)\r\n                        and (isnull((select member_state from master.sys.dm_hadr_cluster_members where upper(member_name COLLATE Latin1_General_CI_AS) = upper(cast(serverproperty('ComputerNamePhysicalNetBIOS') as nvarchar(256)) COLLATE Latin1_General_CI_AS)), 0) <> 0)\r\n                        and (isnull((select state from master.sys.database_mirroring_endpoints), 1) = 0)\r\n                    begin\r\n                        select @group_id = ags.group_id from master.sys.availability_groups as ags where name = N'{0}'\r\n                        select @replica_id = replicas.replica_id from master.sys.availability_replicas as replicas where upper(replicas.replica_server_name COLLATE Latin1_General_CI_AS) = upper(@@SERVERNAME COLLATE Latin1_General_CI_AS) and group_id = @group_id\r\n                        while @conn <> 1 and @count > 0\r\n                        begin\r\n                            set @conn = isnull((select connected_state from master.sys.dm_hadr_availability_replica_states as states where states.replica_id = @replica_id), 1)\r\n                            if @conn = 1\r\n                            begin\r\n                                -- exit loop when the replica is connected, or if the query cannot find the replica status\r\n                                break\r\n                            end\r\n                            waitfor delay '00:00:10'\r\n                            set @count = @count - 1\r\n                        end\r\n                    end\r\n                end try\r\n                begin catch\r\n                    -- If the wait loop fails, do not stop execution of the alter database statement\r\n                end catch\r\n                ALTER DATABASE [{1}] SET HADR AVAILABILITY GROUP = [{0}];\r\n                ", new object[] { this.Name, db.Name });
			SPAvailabilityGroup.ExecuteSqlHelper(sess, text);
		}

		// Token: 0x06005632 RID: 22066 RVA: 0x0029BB6C File Offset: 0x00299D6C
		internal SqlSession GetReplicaSession(string replica)
		{
			string text = new SqlConnectionStringBuilder(this.ConnectionString)
			{
				DataSource = replica
			}.ToString();
			ULS.SendTraceTag(17053059U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating SQL session to replica {0}: {1}", new object[] { replica, text });
			return new SqlSession(text, null);
		}

		// Token: 0x06005633 RID: 22067 RVA: 0x0029BBC0 File Offset: 0x00299DC0
		private void ExecuteAvailabilityGroupSql(string text)
		{
			SPAvailabilityGroup.ExecuteSqlHelper(this.Session, text);
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x0029BBD0 File Offset: 0x00299DD0
		private static void ExecuteSqlHelper(SqlSession session, string text)
		{
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				ULS.SendTraceTag(17053060U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ExecuteSqlHelper at {0} running: {1}", new object[] { session.ConnectionString, text });
				session.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x06005635 RID: 22069 RVA: 0x0029BC3C File Offset: 0x00299E3C
		private string GetDatabaseBackupPath(string dbName)
		{
			return SPAvailabilityGroup.JoinPath(this.FileShare, dbName + ".bak");
		}

		// Token: 0x06005636 RID: 22070 RVA: 0x0029BC54 File Offset: 0x00299E54
		private string GetDatabaseLogBackupPath(string dbName, string logId)
		{
			return SPAvailabilityGroup.JoinPath(this.FileShare, dbName + "_" + logId + ".trn");
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x0029BC72 File Offset: 0x00299E72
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

		// Token: 0x06005638 RID: 22072 RVA: 0x0029BCAC File Offset: 0x00299EAC
		private static bool ContainsCaseInsensitive(StringCollection coll, string memb)
		{
			foreach (string text in coll)
			{
				if (SPUtility.StsCompareStrings(text, memb))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06005639 RID: 22073 RVA: 0x0029BD04 File Offset: 0x00299F04
		public List<SPReplica> Replicas
		{
			get
			{
				List<SPReplica> list = new List<SPReplica>();
				StringCollection replicas = this.GetReplicas(true);
				foreach (string text in replicas)
				{
					SPReplica spreplica = new SPReplica(text, this);
					list.Add(spreplica);
				}
				return list;
			}
		}

		// Token: 0x0600563A RID: 22074 RVA: 0x0029BD74 File Offset: 0x00299F74
		internal StringCollection GetReplicas(bool includePrimary)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT replica_server_name FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON g.group_id = r.group_id\r\n                JOIN sys.dm_hadr_availability_replica_states s ON s.replica_id = r.replica_id\r\n                WHERE name = '{0}' {1}\r\n                ", new object[]
			{
				this.Name,
				includePrimary ? "" : " AND role_desc <> 'PRIMARY'"
			});
			StringCollection stringCollection = new StringCollection();
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17053061U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting SQL replicas: {0}", new object[] { text });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17053062U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetReplicas found SQL server: {0}", new object[] { @string });
						stringCollection.Add(@string);
					}
				}
			}
			return stringCollection;
		}

		// Token: 0x0600563B RID: 22075 RVA: 0x0029BE70 File Offset: 0x0029A070
		internal string GetPrimary()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT replica_server_name FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON g.group_id = r.group_id\r\n                JOIN sys.dm_hadr_availability_replica_states s ON s.replica_id = r.replica_id\r\n                WHERE name = '{0}' AND role_desc = 'PRIMARY'\r\n                ", new object[] { this.Name });
			string text2 = null;
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				ULS.SendTraceTag(17053063U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting primary replica: {0}", new object[] { text });
				using (SqlDataReader sqlDataReader = this.Session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!string.IsNullOrEmpty(text2))
						{
							throw new ArgumentException(text2);
						}
						text2 = sqlDataReader.GetString(0);
						ULS.SendTraceTag(17053064U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetPrimary found SQL server: {0}", new object[] { text2 });
					}
				}
			}
			return text2;
		}

		// Token: 0x04003497 RID: 13463
		private const string SelectAvailabilityMode = "\r\n            SELECT availability_mode_desc FROM sys.availability_replicas r\r\n                JOIN sys.availability_groups g ON r.group_id = g.group_id\r\n                WHERE replica_server_name = '{0}'\r\n                    AND name ='{1}'\r\n            ";

		// Token: 0x04003498 RID: 13464
		private const string SynchronousDescription = "SYNCHRONOUS_COMMIT";

		// Token: 0x04003499 RID: 13465
		private const string AsynchronousDescription = "ASYNCHRONOUS_COMMIT";

		// Token: 0x0400349A RID: 13466
		private const string SelectSuspendedDatabases = "\r\n            SELECT database_name FROM sys.availability_databases_cluster d\r\n                JOIN sys.dm_hadr_database_replica_states s ON d.group_database_id = s.group_database_id\r\n                JOIN sys.availability_replicas r ON s.replica_id = r.replica_id\r\n                WHERE is_suspended = 1 AND replica_server_name = '{0}'\r\n            ";

		// Token: 0x0400349B RID: 13467
		[Persisted]
		private string m_fileShare;

		// Token: 0x0400349C RID: 13468
		[Persisted]
		private string m_connectionString;
	}
}
