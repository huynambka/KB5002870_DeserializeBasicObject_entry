using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000840 RID: 2112
	internal abstract class SPDatabaseFactory
	{
		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x060056D7 RID: 22231 RVA: 0x0029F2E7 File Offset: 0x0029D4E7
		protected string[] DatabaseRoles
		{
			get
			{
				return this.m_databaseRoles;
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x060056D8 RID: 22232 RVA: 0x0029F2EF File Offset: 0x0029D4EF
		// (set) Token: 0x060056D9 RID: 22233 RVA: 0x0029F31B File Offset: 0x0029D51B
		protected string BackUpPath
		{
			get
			{
				if (this.m_path == null)
				{
					this.farm.InitializationSettings.TryGetValue("PrebakedDBSnapshotShare", out this.m_path);
				}
				return this.m_path;
			}
			set
			{
				this.m_path = value;
			}
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x060056DA RID: 22234 RVA: 0x0029F324 File Offset: 0x0029D524
		protected string TargetEnv
		{
			get
			{
				if (this.m_env == null)
				{
					this.farm.InitializationSettings.TryGetValue("Deployment_TargetEnvironment", out this.m_env);
				}
				return this.m_env;
			}
		}

		// Token: 0x060056DB RID: 22235 RVA: 0x0029F350 File Offset: 0x0029D550
		public SPDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
		{
			this.m_databaseRoles = roles;
			this.m_databaseUserName = databaseUserName;
			this.m_databasePassword = databasePassword;
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x0029F378 File Offset: 0x0029D578
		protected void RestorePrebakedDatabase(string role)
		{
			if (!Directory.Exists(this.BackUpPath))
			{
				ULS.SendTraceTag(5890113U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Either path {0} is not accessible or path does not exists", new object[] { this.BackUpPath });
				throw new DirectoryNotFoundException("Either path is not accessible or path does not exists : " + this.BackUpPath);
			}
			this.PrebakedPrerequisite(role);
			List<AnswerFileDBAndPrebakedDBPair> answerFileAndPrebakedDatabasePair = this.getAnswerFileAndPrebakedDatabasePair(role);
			if (answerFileAndPrebakedDatabasePair.Count == 0)
			{
				throw new SPException("No AnswerFile entry and prebaked db pair found for Role" + role);
			}
			foreach (AnswerFileDBAndPrebakedDBPair answerFileDBAndPrebakedDBPair in answerFileAndPrebakedDatabasePair)
			{
				if (answerFileDBAndPrebakedDBPair.PrebakedDBName == null)
				{
					throw new SPException("No prebaked db backup file found for db " + answerFileDBAndPrebakedDBPair.AnswerFileDBName + "of Role " + role);
				}
				ULS.SendTraceTag(5890114U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "For Role {0}, Prebaked DB Name : {1} and AnswerFile DB Name : {2}", new object[] { role, answerFileDBAndPrebakedDBPair.PrebakedDBName, answerFileDBAndPrebakedDBPair.AnswerFileDBName });
				this.RestoreDatabase(this.BackUpPath + "\\" + answerFileDBAndPrebakedDBPair.PrebakedDBName + ".bak", answerFileDBAndPrebakedDBPair.AnswerFileDBName, answerFileDBAndPrebakedDBPair.ServerName);
			}
		}

		// Token: 0x060056DD RID: 22237 RVA: 0x0029F4C4 File Offset: 0x0029D6C4
		protected void PrebakedPrerequisite(string role)
		{
			this.m_prebakedDataBaseNameList = this.GetPrebakedDatabaseInformation(role);
			if (this.m_prebakedDataBaseNameList.Count == 0)
			{
				throw new SPException("Count of Prebaked Database backup files is 0, cannot complete deployment");
			}
			this.m_answerFileDatabaseNameList = this.GetAnswerFileInformation(role);
			if (this.m_answerFileDatabaseNameList.Count == 0)
			{
				throw new SPException("Count of AnswerFile DB entry is 0, cannot complete deployment");
			}
			int count = this.m_prebakedDataBaseNameList.Count;
			int count2 = this.m_answerFileDatabaseNameList.Count;
		}

		// Token: 0x060056DE RID: 22238 RVA: 0x0029F544 File Offset: 0x0029D744
		protected List<SPDatabaseFactory.DBProperty> GetPrebakedDatabaseInformation(string role)
		{
			List<SPDatabaseFactory.DBProperty> list = new List<SPDatabaseFactory.DBProperty>();
			DirectoryInfo directoryInfo = new DirectoryInfo(this.BackUpPath);
			FileInfo[] files = directoryInfo.GetFiles("*.bak");
			foreach (FileInfo fileInfo in files)
			{
				string name = fileInfo.Name;
				if (name.StartsWith(role, StringComparison.OrdinalIgnoreCase))
				{
					string text = name.Substring(0, name.Length - 4);
					text.Split(new char[] { '_' });
					ULS.SendTraceTag(5890115U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fetching Prebaked Database file for Role {0}, Backup filename : {1}, Datatbase Name : {2}", new object[] { role, name, text });
					list.Add(new SPDatabaseFactory.DBProperty
					{
						DBRole = role,
						DBName = text,
						ServerName = null,
						LastModified = fileInfo.LastWriteTime
					});
				}
			}
			IEnumerable<SPDatabaseFactory.DBProperty> enumerable = from db in list
				orderby db.LastModified descending, db.DBName
				select db;
			return enumerable.ToList<SPDatabaseFactory.DBProperty>();
		}

		// Token: 0x060056DF RID: 22239 RVA: 0x0029F690 File Offset: 0x0029D890
		protected List<SPDatabaseFactory.DBProperty> GetAnswerFileInformation(string role)
		{
			List<SPDatabaseFactory.DBProperty> list = new List<SPDatabaseFactory.DBProperty>();
			string text = "DB-" + role + "-";
			foreach (string text2 in this.farm.InitializationSettings.Keys)
			{
				if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					string[] array = text2.Split(new char[] { '-' });
					if (array.Length != 5 || array[4].Length == 0)
					{
						ULS.SendTraceTag(5890116U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found farm initialization key that looks like a DB , but cannot be parsed: {0}", new object[] { text2 });
					}
					else
					{
						string text3 = array[4];
						string value = this.farm.InitializationSettings.GetValue<string>(text2);
						ULS.SendTraceTag(5890117U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found AnswerFile DB Entry, Database Role : {0}, Database Name: {1}, Database Server: {2}", new object[] { role, text3, value });
						list.Add(new SPDatabaseFactory.DBProperty
						{
							DBRole = role,
							DBName = text3,
							ServerName = value
						});
						if (role.Equals("AdminContent", StringComparison.InvariantCultureIgnoreCase))
						{
							break;
						}
					}
				}
			}
			IEnumerable<SPDatabaseFactory.DBProperty> enumerable = list.OrderBy<SPDatabaseFactory.DBProperty, string>((SPDatabaseFactory.DBProperty db) => db.DBName);
			return enumerable.ToList<SPDatabaseFactory.DBProperty>();
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x0029F810 File Offset: 0x0029DA10
		protected List<AnswerFileDBAndPrebakedDBPair> getAnswerFileAndPrebakedDatabasePair(string role)
		{
			List<AnswerFileDBAndPrebakedDBPair> list = new List<AnswerFileDBAndPrebakedDBPair>();
			int num = 0;
			foreach (SPDatabaseFactory.DBProperty dbproperty in this.m_answerFileDatabaseNameList)
			{
				if (dbproperty.DBRole == role)
				{
					if (this.m_prebakedDataBaseNameList.ElementAtOrDefault<SPDatabaseFactory.DBProperty>(num) != null && this.m_prebakedDataBaseNameList.ElementAtOrDefault<SPDatabaseFactory.DBProperty>(num).DBRole == role)
					{
						ULS.SendTraceTag(5890118U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Role : {0} AnswerFile Database Name : {1} and Prebaked Database Name : {2}", new object[]
						{
							role,
							dbproperty.DBName,
							this.m_prebakedDataBaseNameList[num].DBName
						});
						list.Add(new AnswerFileDBAndPrebakedDBPair
						{
							AnswerFileDBName = dbproperty.DBName,
							PrebakedDBName = this.m_prebakedDataBaseNameList[num].DBName,
							ServerName = dbproperty.ServerName
						});
					}
					else
					{
						list.Add(new AnswerFileDBAndPrebakedDBPair
						{
							PrebakedDBName = null,
							ServerName = dbproperty.ServerName
						});
					}
				}
				num++;
			}
			return list;
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x0029F960 File Offset: 0x0029DB60
		internal bool ExecuteSQLQuery(string query, string serverName)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = serverName;
			if (string.IsNullOrEmpty(this.m_databaseUserName))
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = this.m_databaseUserName;
				sqlConnectionStringBuilder.Password = this.m_databasePassword;
			}
			using (SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
			{
				sqlConnection.Open();
				if (sqlConnection.State != ConnectionState.Open)
				{
					ULS.SendTraceTag(5890119U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not open connection to SQL Server {0}", new object[] { serverName });
					return false;
				}
				using (SqlCommand sqlCommand = new SqlCommand(query))
				{
					ULS.SendTraceTag(5890120U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "executing SQL Query {0}", new object[] { sqlCommand.CommandText });
					sqlCommand.CommandTimeout = 0;
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Connection = sqlConnection;
					sqlCommand.ExecuteNonQuery();
					ULS.SendTraceTag(5890121U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SQL Query {0} executed successfully", new object[] { sqlCommand.CommandText });
				}
				sqlConnection.Close();
			}
			return true;
		}

		// Token: 0x060056E2 RID: 22242 RVA: 0x0029FAAC File Offset: 0x0029DCAC
		private string generateRestoreScript(bool alterLogicalFile)
		{
			string text = "\r\nDECLARE @Table TABLE\r\n(\r\n    LogicalName VARCHAR(128) ,\r\n    [PhysicalName] VARCHAR(128) ,\r\n    [Type] VARCHAR ,\r\n    [FileGroupName] VARCHAR(128) ,\r\n    [Size] VARCHAR(128) ,\r\n    [MaxSize] VARCHAR(128) ,\r\n    [FileId] VARCHAR(128) ,\r\n    [CreateLSN] VARCHAR(128) ,\r\n    [DropLSN] VARCHAR(128) ,\r\n    [UniqueId] VARCHAR(128) ,\r\n    [ReadOnlyLSN] VARCHAR(128) ,\r\n    [ReadWriteLSN] VARCHAR(128) ,\r\n    [BackupSizeInBytes] VARCHAR(128) ,\r\n    [SourceBlockSize] VARCHAR(128) ,\r\n    [FileGroupId] VARCHAR(128) ,\r\n    [LogGroupGUID] VARCHAR(128) ,\r\n    [DifferentialBaseLSN] VARCHAR(128) ,\r\n    [DifferentialBaseGUID] VARCHAR(128) ,\r\n    [IsReadOnly] VARCHAR(128) ,\r\n    [IsPresent] VARCHAR(128) ,\r\n    [TDEThumbprint] VARCHAR(128)\r\n)\r\n\r\nDECLARE @LogicalNameData VARCHAR(128) ,\r\n    @LogicalNameLog VARCHAR(128)\r\nINSERT  INTO @table\r\n    EXEC ( '\r\n        RESTORE FILELISTONLY \r\n            FROM DISK=''{1}''\r\n        '\r\n    )\r\n\r\nDECLARE @PhysicalPath NVARCHAR(1000)\r\n    , @RestorePath NVARCHAR(1000)\r\n    , @Pos int\r\nSELECT @PhysicalPath = physical_name from sys.database_files WHERe type_desc='ROWS'\r\nSELECT @Pos = CHARINDEX( 'master.mdf', @PhysicalPath)\r\n\r\nSELECT @RestorePath = SUBSTRING(@PhysicalPath, 0, @Pos) \r\n\r\n\r\nDECLARE @restoreScript NVARCHAR(max)='\r\nIF EXISTS ( SELECT * FROM master..sysdatabases WHERE has_dbaccess(name)=1 AND name= ''{0}'' )\r\n    BEGIN\r\n        ALTER DATABASE {0} SET SINGLE_USER WITH ROLLBACK IMMEDIATE\r\n    END\r\nRESTORE DATABASE {0} FROM DISK =''{1}'' WITH FILE = 1 '\r\n\r\nSELECT  @restoreScript +=CHAR(10) + ' ,MOVE  ''' +  LogicalName + ''' TO ''' + \r\n    @RestorePath  + '{0}' + RIGHT(PhysicalName,4) + ''''\r\n    FROM   @Table\r\n    WHERE  Type = 'D'\r\n\r\nSELECT  @restoreScript += ' ,MOVE  ''' +  LogicalName + ''' TO ''' + @RestorePath  + '{0}' + '.ldf'''\r\n    FROM    @Table\r\n    WHERE   Type = 'L'\r\n\r\nSET @restoreScript += ' , REPLACE, NOREWIND, NOUNLOAD, RECOVERY, STATS = 5 ';";
			if (alterLogicalFile)
			{
				text += "\r\nSELECT @restoreScript += ' ALTER DATABASE {0} MODIFY FILE (NAME=''' + LogicalName + ''', NEWNAME=''{0}'')'\r\n    FROM @Table\r\n    WHERE Type = 'D'\r\n\r\nSELECT @restoreScript += ' ALTER DATABASE {0} MODIFY FILE (NAME=''' + LogicalName + ''', NEWNAME=''{0}_log'')'\r\n    FROM @Table\r\n    WHERE Type = 'L'";
			}
			return text + "\r\nEXEC(@restoreScript);\r\n";
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x0029FAE0 File Offset: 0x0029DCE0
		internal void RestoreDatabase(string path, string dbName, string serverName)
		{
			ULS.SendTraceTag(5890122U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Initiating DB Restore for {0} from file : {1} onto the Server {2}", new object[] { dbName, path, serverName });
			string text = this.generateRestoreScript(!dbName.Equals(Path.GetFileNameWithoutExtension(path), StringComparison.OrdinalIgnoreCase));
			if (!this.ExecuteSQLQuery(string.Format(CultureInfo.InvariantCulture, text, new object[] { dbName, path }), serverName))
			{
				throw new SPException("While restoring Prebaked Database, Could not complete transaction on server : " + serverName);
			}
			ULS.SendTraceTag(5890123U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed DB Restore for {0} from file : {1} onto the Server {2}", new object[] { dbName, path, serverName });
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x0029FB94 File Offset: 0x0029DD94
		internal void UpdateGridTenantDB(string sourceDBName, string targetDBName, string serverName)
		{
			ULS.SendTraceTag(5890124U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating the GridTenant.TenantDB onto the Server {0}", new object[] { serverName });
			string text = "\r\n            DECLARE @SourceDBId INT \r\n            DECLARE @TargetDBId INT\r\n\r\n            SELECT TOP 1 @SourceDBId =  DBID FROM GridMachine.dbo.DB WHERE Name = '{0}'\r\n            SELECT TOP 1 @TargetDBId =  DBID FROM GridMachine.dbo.DB WHERE Name = '{1}'\r\n            \r\n            UPDATE GridTenant.dbo.TenantDB SET DBID = @TargetDBId WHERE DBID = @SourceDBId";
			if (!this.ExecuteSQLQuery(string.Format(CultureInfo.InvariantCulture, text, new object[] { sourceDBName, targetDBName }), serverName))
			{
				throw new SPException("While Updating the GridTenant.TenantDB, Could not complete Transaction on Server : " + serverName);
			}
			ULS.SendTraceTag(5890125U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated the GridTenant.TenantDB onto the Server {0}", new object[] { serverName });
		}

		// Token: 0x040034D7 RID: 13527
		private string[] m_databaseRoles;

		// Token: 0x040034D8 RID: 13528
		private string m_path;

		// Token: 0x040034D9 RID: 13529
		private string m_env;

		// Token: 0x040034DA RID: 13530
		protected List<SPDatabaseFactory.DBProperty> m_prebakedDataBaseNameList;

		// Token: 0x040034DB RID: 13531
		protected List<SPDatabaseFactory.DBProperty> m_answerFileDatabaseNameList;

		// Token: 0x040034DC RID: 13532
		protected string m_databaseUserName;

		// Token: 0x040034DD RID: 13533
		protected string m_databasePassword;

		// Token: 0x040034DE RID: 13534
		protected SPFarm farm = SPFarm.Local;

		// Token: 0x02000841 RID: 2113
		protected class DBProperty
		{
			// Token: 0x040034E2 RID: 13538
			public string DBRole;

			// Token: 0x040034E3 RID: 13539
			public string DBName;

			// Token: 0x040034E4 RID: 13540
			public string ServerName;

			// Token: 0x040034E5 RID: 13541
			public DateTime LastModified;
		}
	}
}
