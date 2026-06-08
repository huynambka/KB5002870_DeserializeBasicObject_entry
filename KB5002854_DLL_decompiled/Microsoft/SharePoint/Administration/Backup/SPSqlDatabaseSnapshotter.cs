using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPSqlDatabaseSnapshotter : SPDatabaseSnapshotter
{
	public override bool IsSnapshotSupported(SPDatabase Database)
	{
		if (Database.SqlEdition == SPSqlServerEngineEdition.Enterprise || Database.SqlEdition == SPSqlServerEngineEdition.Unknown)
		{
			return !Database.FileStreamFileGroupExists;
		}
		return false;
	}

	public override List<SPDatabaseSnapshot> GetSnapshots(SPDatabase database)
	{
		List<SPDatabaseSnapshot> list = new List<SPDatabaseSnapshot>();
		if (!database.IsSqlAzure)
		{
			SqlSession nonSnapshotSqlSession = database.NonSnapshotSqlSession;
			using SqlCommand sqlCommand = new SqlCommand("\r\n        DECLARE @dbid int\r\n        SELECT @dbid = db_id(@DatabaseName)\r\n\r\n        SELECT\r\n            name AS SnapshotName,\r\n            create_date AS Created,\r\n            DateDiff(HOUR, create_date, GetDate()) as Age,\r\n            SERVERPROPERTY('ServerName') AS ServerName\r\n        FROM\r\n            master.sys.databases\r\n        WHERE \r\n            source_database_id IS NOT NULL AND\r\n            source_database_id = @dbid\r\n        ORDER BY create_date ASC\r\n        ");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
			sqlParameter.Value = database.Name;
			using SqlDataReader sqlDataReader = nonSnapshotSqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string name = sqlDataReader.GetString(0);
				DateTime dateTime = sqlDataReader.GetDateTime(1);
				int @int = sqlDataReader.GetInt32(2);
				string instanceServer = sqlDataReader.GetString(3);
				list.Add(new SPDatabaseSnapshot(name, database, instanceServer, dateTime, @int));
			}
		}
		else
		{
			ULS.SendTraceTag(8912927u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Do not support Creating database snapshot for Azure  database {0}.", new object[1] { database.Name }));
		}
		return list;
	}

	public override string CreateSnapshot(SPDatabase database)
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = string.Format(CultureInfo.InvariantCulture, "_{2}{0}{1}_{3}", GetTwoDigitDate(utcNow.Month), GetTwoDigitDate(utcNow.Day), utcNow.Year, utcNow.TimeOfDay.ToString().Replace(":", "").Replace(".", "_"));
		ULS.SendTraceTag(947351396u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Creating database snapshot for database {0} with extension {1}.", new object[2] { database.Name, text }));
		string text2 = database.Name + text;
		SqlSession nonSnapshotSqlSession = database.NonSnapshotSqlSession;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "EXECUTE('CREATE DATABASE {0}\r\nON\r\n", new object[1] { SqlSession.QuoteIdentifier(text2) });
		using (SqlCommand sqlCommand2 = new SqlCommand())
		{
			sqlCommand2.CommandType = CommandType.Text;
			sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT \r\n                                SMF.name,\r\n                                SMF.physical_name \r\n                             FROM \r\n                                sys.master_files as SMF \r\n                             INNER JOIN \r\n                                sys.databases AS SD\r\n                             ON\r\n                                SD.database_id = SMF.database_id \r\n                             WHERE\r\n                                SD.name = '{0}' AND\r\n                                SMF.data_space_id = 1\r\n                             ORDER BY\r\n                                SMF.file_id", new object[1] { SqlSession.QuoteString(database.Name) });
			using SqlDataReader sqlDataReader = nonSnapshotSqlSession.ExecuteReader(sqlCommand2);
			int num = -1;
			while (sqlDataReader.Read())
			{
				num++;
				sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, "{1}(\r\n    Name = ''' + @DatabaseName{0} + ''',\r\n    FileName = '''+ @DatabasePath{0} + '''\r\n)", new object[2]
				{
					num,
					(num == 0) ? string.Empty : ","
				});
				string text3 = sqlDataReader.GetValue(0).ToString();
				string value = ((!string.IsNullOrEmpty(database.Snapshots.Path)) ? CalculateFullPath(database.Snapshots.Path, text3, text) : CalculateFullPath(Path.GetDirectoryName(sqlDataReader.GetValue(1).ToString().Trim()), text3, text));
				sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@DatabaseName{0}", new object[1] { num }), SqlDbType.NVarChar, 128).Value = text3;
				sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@DatabasePath{0}", new object[1] { num }), SqlDbType.NVarChar, 259).Value = value;
			}
		}
		sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\n    AS SNAPSHOT OF {0}');", new object[1] { SqlSession.QuoteIdentifier(database.Name) });
		nonSnapshotSqlSession.ExecuteNonQuery(sqlCommand);
		return text2;
	}

	private string GetTwoDigitDate(int dayOrMonth)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			(dayOrMonth < 10) ? "0" : string.Empty,
			dayOrMonth
		});
	}

	private string CalculateFullPath(string path, string dbName, string dbExtension)
	{
		string text = dbExtension + ".snap";
		int num = 259 - path.Length - text.Length - 1;
		if (num > 0 && num < dbName.Length)
		{
			dbName = dbName.Substring(0, num);
		}
		return Path.Combine(path, dbName + text);
	}

	public override void DeleteSnapshot(SPDatabaseSnapshot snapShot, bool force)
	{
		ULS.SendTraceTag(947351397u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Deleting database snapshot {0}.", new object[1] { snapShot.Name }));
		SPDatabaseServiceInstance failoverServiceInstance = snapShot.Database.FailoverServiceInstance;
		bool flag = false;
		for (int i = 0; i < ((failoverServiceInstance == null) ? 1 : 2); i++)
		{
			SqlSession sqlSession = ((i != 0) ? failoverServiceInstance.GetMasterSession() : snapShot.Database.ServiceInstance.GetMasterSession());
			sqlSession.ConnectionTimeout = 60;
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandTimeout = 60;
			StringBuilder stringBuilder = new StringBuilder();
			if (!force)
			{
				stringBuilder.Append("\r\n        DECLARE @dbid int\r\n        DECLARE @Rows int\r\n\r\n        SELECT @dbid = db_id(@SnapshotName)\r\n        SELECT\r\n            @Rows = count(1)\r\n        FROM\r\n            sys.sysprocesses WITH (NOLOCK)\r\n        WHERE\r\n            dbid = @dbid\r\n        IF @Rows > 0\r\n        BEGIN\r\n            SELECT 3702 as ErrorCode\r\n            RETURN\r\n        END");
			}
			stringBuilder.Append("\r\n        EXECUTE ('\r\n            DROP DATABASE [' + @SnapshotName + ']')");
			sqlCommand.CommandText = stringBuilder.ToString();
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SnapshotName", SqlDbType.NVarChar, 128);
			sqlParameter.Value = snapShot.Name;
			try
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.HasRows && sqlDataReader.Read())
					{
						int @int = sqlDataReader.GetInt32(0);
						if (@int == 3702)
						{
							throw new SPException(SPResource.GetString("DatabaseSnapshotDeleteError", snapShot.Name));
						}
					}
				}
				if (i == 0)
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				if (failoverServiceInstance == null)
				{
					ULS.SendTraceTag(3470739u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to delete database snapshot {0} for a non-mirrored database. The error contained the following message: {1}", snapShot.Name, ex.Message);
					throw;
				}
				if (i != 0 && !flag)
				{
					ULS.SendTraceTag(3470740u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to delete database snapshot {0} for a mirrored database. The error contained the following message: {1}", snapShot.Name, ex.Message);
					throw;
				}
				ULS.SendTraceTag(3470741u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to delete database snapshot {0}. The error contained the following message: {1}", snapShot.Name, ex.Message);
			}
		}
	}

	public override void RestoreSnapshot(SPDatabaseSnapshot snapShot, bool force)
	{
		SqlConnection.ClearAllPools();
		SqlSession nonSnapshotSqlSession = snapShot.Database.NonSnapshotSqlSession;
		using SqlCommand sqlCommand = new SqlCommand("\r\n    USE [master]\r\n\r\n    -- Get the proper ID of the database...\r\n    DECLARE @dbid int\r\n    SELECT @dbid=database_id FROM sys.databases WHERE name=@DatabaseName\r\n    IF @dbid IS NULL OR @dbid < 1\r\n    BEGIN\r\n        RETURN\r\n    END\r\n\r\n    -- Delete all old snap shots\r\n    DECLARE @RowCount int\r\n    SET @RowCount = 1\r\n    WHILE (@RowCount <> 0)\r\n    BEGIN\r\n        DECLARE @tempDbName nvarchar(128)\r\n        SELECT TOP 1 @tempDbName = name\r\n        FROM\r\n            sys.databases\r\n        WHERE\r\n            source_database_id IS NOT NULL AND\r\n            source_database_id = @dbid AND\r\n            name <> @SnapshotName\r\n\r\n        SET @RowCount = @@RowCount\r\n        IF (@RowCount <> 0)\r\n        BEGIN\r\n            EXECUTE ('\r\n                DROP DATABASE [' + @tempDbName + ']')\r\n        END\r\n    END\r\n\r\n    -- Run the restore commmand\r\n    EXECUTE ('ALTER DATABASE [' + @DatabaseName + '] SET SINGLE_USER WITH ROLLBACK IMMEDIATE\r\nRESTORE DATABASE [' + @DatabaseName + '] FROM DATABASE_SNAPSHOT=''' + @SnapshotName + ''' WITH RECOVERY')");
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SnapshotName", SqlDbType.NVarChar, 128);
		sqlParameter.Value = snapShot.Name;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = snapShot.Database.Name;
		nonSnapshotSqlSession.ExecuteNonQuery(sqlCommand);
	}
}
