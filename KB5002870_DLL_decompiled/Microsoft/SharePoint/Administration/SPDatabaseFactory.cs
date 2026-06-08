using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPDatabaseFactory
{
	protected class DBProperty
	{
		public string DBRole;

		public string DBName;

		public string ServerName;

		public DateTime LastModified;
	}

	private string[] m_databaseRoles;

	private string m_path;

	private string m_env;

	protected List<DBProperty> m_prebakedDataBaseNameList;

	protected List<DBProperty> m_answerFileDatabaseNameList;

	protected string m_databaseUserName;

	protected string m_databasePassword;

	protected SPFarm farm = SPFarm.Local;

	protected string[] DatabaseRoles => m_databaseRoles;

	protected string BackUpPath
	{
		get
		{
			if (m_path == null)
			{
				farm.InitializationSettings.TryGetValue("PrebakedDBSnapshotShare", out m_path);
			}
			return m_path;
		}
		set
		{
			m_path = value;
		}
	}

	protected string TargetEnv
	{
		get
		{
			if (m_env == null)
			{
				farm.InitializationSettings.TryGetValue("Deployment_TargetEnvironment", out m_env);
			}
			return m_env;
		}
	}

	public SPDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
	{
		m_databaseRoles = roles;
		m_databaseUserName = databaseUserName;
		m_databasePassword = databasePassword;
	}

	protected void RestorePrebakedDatabase(string role)
	{
		if (!Directory.Exists(BackUpPath))
		{
			ULS.SendTraceTag(5890113u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Either path {0} is not accessible or path does not exists", BackUpPath);
			throw new DirectoryNotFoundException("Either path is not accessible or path does not exists : " + BackUpPath);
		}
		PrebakedPrerequisite(role);
		List<AnswerFileDBAndPrebakedDBPair> answerFileAndPrebakedDatabasePair = getAnswerFileAndPrebakedDatabasePair(role);
		if (answerFileAndPrebakedDatabasePair.Count == 0)
		{
			throw new SPException("No AnswerFile entry and prebaked db pair found for Role" + role);
		}
		foreach (AnswerFileDBAndPrebakedDBPair item in answerFileAndPrebakedDatabasePair)
		{
			if (item.PrebakedDBName != null)
			{
				ULS.SendTraceTag(5890114u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "For Role {0}, Prebaked DB Name : {1} and AnswerFile DB Name : {2}", role, item.PrebakedDBName, item.AnswerFileDBName);
				RestoreDatabase(BackUpPath + "\\" + item.PrebakedDBName + ".bak", item.AnswerFileDBName, item.ServerName);
				continue;
			}
			throw new SPException("No prebaked db backup file found for db " + item.AnswerFileDBName + "of Role " + role);
		}
	}

	protected void PrebakedPrerequisite(string role)
	{
		m_prebakedDataBaseNameList = GetPrebakedDatabaseInformation(role);
		if (m_prebakedDataBaseNameList.Count == 0)
		{
			throw new SPException("Count of Prebaked Database backup files is 0, cannot complete deployment");
		}
		m_answerFileDatabaseNameList = GetAnswerFileInformation(role);
		if (m_answerFileDatabaseNameList.Count == 0)
		{
			throw new SPException("Count of AnswerFile DB entry is 0, cannot complete deployment");
		}
		_ = m_prebakedDataBaseNameList.Count;
		_ = m_answerFileDatabaseNameList.Count;
	}

	protected List<DBProperty> GetPrebakedDatabaseInformation(string role)
	{
		List<DBProperty> list = new List<DBProperty>();
		DirectoryInfo directoryInfo = new DirectoryInfo(BackUpPath);
		FileInfo[] files = directoryInfo.GetFiles("*.bak");
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			string name = fileInfo.Name;
			if (name.StartsWith(role, StringComparison.OrdinalIgnoreCase))
			{
				string text = name.Substring(0, name.Length - 4);
				text.Split('_');
				ULS.SendTraceTag(5890115u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Fetching Prebaked Database file for Role {0}, Backup filename : {1}, Datatbase Name : {2}", role, name, text);
				list.Add(new DBProperty
				{
					DBRole = role,
					DBName = text,
					ServerName = null,
					LastModified = fileInfo.LastWriteTime
				});
			}
		}
		IEnumerable<DBProperty> source = from db in list
			orderby db.LastModified descending, db.DBName
			select db;
		return source.ToList();
	}

	protected List<DBProperty> GetAnswerFileInformation(string role)
	{
		List<DBProperty> list = new List<DBProperty>();
		string value = "DB-" + role + "-";
		foreach (string key in farm.InitializationSettings.Keys)
		{
			if (!key.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string[] array = key.Split('-');
			if (array.Length != 5 || array[4].Length == 0)
			{
				ULS.SendTraceTag(5890116u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found farm initialization key that looks like a DB , but cannot be parsed: {0}", key);
				continue;
			}
			string text = array[4];
			string value2 = farm.InitializationSettings.GetValue<string>(key);
			ULS.SendTraceTag(5890117u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found AnswerFile DB Entry, Database Role : {0}, Database Name: {1}, Database Server: {2}", role, text, value2);
			list.Add(new DBProperty
			{
				DBRole = role,
				DBName = text,
				ServerName = value2
			});
			if (!role.Equals("AdminContent", StringComparison.InvariantCultureIgnoreCase))
			{
				continue;
			}
			break;
		}
		IEnumerable<DBProperty> source = list.OrderBy((DBProperty db) => db.DBName);
		return source.ToList();
	}

	protected List<AnswerFileDBAndPrebakedDBPair> getAnswerFileAndPrebakedDatabasePair(string role)
	{
		List<AnswerFileDBAndPrebakedDBPair> list = new List<AnswerFileDBAndPrebakedDBPair>();
		int num = 0;
		foreach (DBProperty answerFileDatabaseName in m_answerFileDatabaseNameList)
		{
			if (answerFileDatabaseName.DBRole == role)
			{
				if (m_prebakedDataBaseNameList.ElementAtOrDefault(num) != null && m_prebakedDataBaseNameList.ElementAtOrDefault(num).DBRole == role)
				{
					ULS.SendTraceTag(5890118u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Role : {0} AnswerFile Database Name : {1} and Prebaked Database Name : {2}", role, answerFileDatabaseName.DBName, m_prebakedDataBaseNameList[num].DBName);
					list.Add(new AnswerFileDBAndPrebakedDBPair
					{
						AnswerFileDBName = answerFileDatabaseName.DBName,
						PrebakedDBName = m_prebakedDataBaseNameList[num].DBName,
						ServerName = answerFileDatabaseName.ServerName
					});
				}
				else
				{
					list.Add(new AnswerFileDBAndPrebakedDBPair
					{
						PrebakedDBName = null,
						ServerName = answerFileDatabaseName.ServerName
					});
				}
			}
			num++;
		}
		return list;
	}

	internal bool ExecuteSQLQuery(string query, string serverName)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = serverName;
		if (string.IsNullOrEmpty(m_databaseUserName))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = m_databaseUserName;
			sqlConnectionStringBuilder.Password = m_databasePassword;
		}
		using (SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
		{
			sqlConnection.Open();
			if (sqlConnection.State != ConnectionState.Open)
			{
				ULS.SendTraceTag(5890119u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not open connection to SQL Server {0}", serverName);
				return false;
			}
			using (SqlCommand sqlCommand = new SqlCommand(query))
			{
				ULS.SendTraceTag(5890120u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "executing SQL Query {0}", sqlCommand.CommandText);
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Connection = sqlConnection;
				sqlCommand.ExecuteNonQuery();
				ULS.SendTraceTag(5890121u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SQL Query {0} executed successfully", sqlCommand.CommandText);
			}
			sqlConnection.Close();
		}
		return true;
	}

	private string generateRestoreScript(bool alterLogicalFile)
	{
		string text = null;
		text = "\r\nDECLARE @Table TABLE\r\n(\r\n    LogicalName VARCHAR(128) ,\r\n    [PhysicalName] VARCHAR(128) ,\r\n    [Type] VARCHAR ,\r\n    [FileGroupName] VARCHAR(128) ,\r\n    [Size] VARCHAR(128) ,\r\n    [MaxSize] VARCHAR(128) ,\r\n    [FileId] VARCHAR(128) ,\r\n    [CreateLSN] VARCHAR(128) ,\r\n    [DropLSN] VARCHAR(128) ,\r\n    [UniqueId] VARCHAR(128) ,\r\n    [ReadOnlyLSN] VARCHAR(128) ,\r\n    [ReadWriteLSN] VARCHAR(128) ,\r\n    [BackupSizeInBytes] VARCHAR(128) ,\r\n    [SourceBlockSize] VARCHAR(128) ,\r\n    [FileGroupId] VARCHAR(128) ,\r\n    [LogGroupGUID] VARCHAR(128) ,\r\n    [DifferentialBaseLSN] VARCHAR(128) ,\r\n    [DifferentialBaseGUID] VARCHAR(128) ,\r\n    [IsReadOnly] VARCHAR(128) ,\r\n    [IsPresent] VARCHAR(128) ,\r\n    [TDEThumbprint] VARCHAR(128)\r\n)\r\n\r\nDECLARE @LogicalNameData VARCHAR(128) ,\r\n    @LogicalNameLog VARCHAR(128)\r\nINSERT  INTO @table\r\n    EXEC ( '\r\n        RESTORE FILELISTONLY \r\n            FROM DISK=''{1}''\r\n        '\r\n    )\r\n\r\nDECLARE @PhysicalPath NVARCHAR(1000)\r\n    , @RestorePath NVARCHAR(1000)\r\n    , @Pos int\r\nSELECT @PhysicalPath = physical_name from sys.database_files WHERe type_desc='ROWS'\r\nSELECT @Pos = CHARINDEX( 'master.mdf', @PhysicalPath)\r\n\r\nSELECT @RestorePath = SUBSTRING(@PhysicalPath, 0, @Pos) \r\n\r\n\r\nDECLARE @restoreScript NVARCHAR(max)='\r\nIF EXISTS ( SELECT * FROM master..sysdatabases WHERE has_dbaccess(name)=1 AND name= ''{0}'' )\r\n    BEGIN\r\n        ALTER DATABASE {0} SET SINGLE_USER WITH ROLLBACK IMMEDIATE\r\n    END\r\nRESTORE DATABASE {0} FROM DISK =''{1}'' WITH FILE = 1 '\r\n\r\nSELECT  @restoreScript +=CHAR(10) + ' ,MOVE  ''' +  LogicalName + ''' TO ''' + \r\n    @RestorePath  + '{0}' + RIGHT(PhysicalName,4) + ''''\r\n    FROM   @Table\r\n    WHERE  Type = 'D'\r\n\r\nSELECT  @restoreScript += ' ,MOVE  ''' +  LogicalName + ''' TO ''' + @RestorePath  + '{0}' + '.ldf'''\r\n    FROM    @Table\r\n    WHERE   Type = 'L'\r\n\r\nSET @restoreScript += ' , REPLACE, NOREWIND, NOUNLOAD, RECOVERY, STATS = 5 ';";
		if (alterLogicalFile)
		{
			text += "\r\nSELECT @restoreScript += ' ALTER DATABASE {0} MODIFY FILE (NAME=''' + LogicalName + ''', NEWNAME=''{0}'')'\r\n    FROM @Table\r\n    WHERE Type = 'D'\r\n\r\nSELECT @restoreScript += ' ALTER DATABASE {0} MODIFY FILE (NAME=''' + LogicalName + ''', NEWNAME=''{0}_log'')'\r\n    FROM @Table\r\n    WHERE Type = 'L'";
		}
		return text + "\r\nEXEC(@restoreScript);\r\n";
	}

	internal void RestoreDatabase(string path, string dbName, string serverName)
	{
		ULS.SendTraceTag(5890122u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Initiating DB Restore for {0} from file : {1} onto the Server {2}", dbName, path, serverName);
		string format = generateRestoreScript(!dbName.Equals(Path.GetFileNameWithoutExtension(path), StringComparison.OrdinalIgnoreCase));
		if (!ExecuteSQLQuery(string.Format(CultureInfo.InvariantCulture, format, new object[2] { dbName, path }), serverName))
		{
			throw new SPException("While restoring Prebaked Database, Could not complete transaction on server : " + serverName);
		}
		ULS.SendTraceTag(5890123u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed DB Restore for {0} from file : {1} onto the Server {2}", dbName, path, serverName);
	}

	internal void UpdateGridTenantDB(string sourceDBName, string targetDBName, string serverName)
	{
		ULS.SendTraceTag(5890124u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating the GridTenant.TenantDB onto the Server {0}", serverName);
		string format = "\r\n            DECLARE @SourceDBId INT \r\n            DECLARE @TargetDBId INT\r\n\r\n            SELECT TOP 1 @SourceDBId =  DBID FROM GridMachine.dbo.DB WHERE Name = '{0}'\r\n            SELECT TOP 1 @TargetDBId =  DBID FROM GridMachine.dbo.DB WHERE Name = '{1}'\r\n            \r\n            UPDATE GridTenant.dbo.TenantDB SET DBID = @TargetDBId WHERE DBID = @SourceDBId";
		if (!ExecuteSQLQuery(string.Format(CultureInfo.InvariantCulture, format, new object[2] { sourceDBName, targetDBName }), serverName))
		{
			throw new SPException("While Updating the GridTenant.TenantDB, Could not complete Transaction on Server : " + serverName);
		}
		ULS.SendTraceTag(5890125u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updated the GridTenant.TenantDB onto the Server {0}", serverName);
	}
}
