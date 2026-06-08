using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CBF RID: 3263
	internal class SPSqlDatabaseSnapshotter : SPDatabaseSnapshotter
	{
		// Token: 0x06008C59 RID: 35929 RVA: 0x003D9C10 File Offset: 0x003D7E10
		public override bool IsSnapshotSupported(SPDatabase Database)
		{
			return (Database.SqlEdition == SPSqlServerEngineEdition.Enterprise || Database.SqlEdition == SPSqlServerEngineEdition.Unknown) && !Database.FileStreamFileGroupExists;
		}

		// Token: 0x06008C5A RID: 35930 RVA: 0x003D9C30 File Offset: 0x003D7E30
		public override List<SPDatabaseSnapshot> GetSnapshots(SPDatabase database)
		{
			List<SPDatabaseSnapshot> list = new List<SPDatabaseSnapshot>();
			if (!database.IsSqlAzure)
			{
				SqlSession nonSnapshotSqlSession = database.NonSnapshotSqlSession;
				using (SqlCommand sqlCommand = new SqlCommand("\r\n        DECLARE @dbid int\r\n        SELECT @dbid = db_id(@DatabaseName)\r\n\r\n        SELECT\r\n            name AS SnapshotName,\r\n            create_date AS Created,\r\n            DateDiff(HOUR, create_date, GetDate()) as Age,\r\n            SERVERPROPERTY('ServerName') AS ServerName\r\n        FROM\r\n            master.sys.databases\r\n        WHERE \r\n            source_database_id IS NOT NULL AND\r\n            source_database_id = @dbid\r\n        ORDER BY create_date ASC\r\n        "))
				{
					sqlCommand.CommandType = CommandType.Text;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
					sqlParameter.Value = database.Name;
					using (SqlDataReader sqlDataReader = nonSnapshotSqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							DateTime dateTime = sqlDataReader.GetDateTime(1);
							int @int = sqlDataReader.GetInt32(2);
							string string2 = sqlDataReader.GetString(3);
							list.Add(new SPDatabaseSnapshot(@string, database, string2, dateTime, @int));
						}
					}
					return list;
				}
			}
			ULS.SendTraceTag(8912927U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Do not support Creating database snapshot for Azure  database {0}.", new object[] { database.Name }) });
			return list;
		}

		// Token: 0x06008C5B RID: 35931 RVA: 0x003D9D5C File Offset: 0x003D7F5C
		public override string CreateSnapshot(SPDatabase database)
		{
			DateTime utcNow = DateTime.UtcNow;
			string text = string.Format(CultureInfo.InvariantCulture, "_{2}{0}{1}_{3}", new object[]
			{
				this.GetTwoDigitDate(utcNow.Month),
				this.GetTwoDigitDate(utcNow.Day),
				utcNow.Year,
				utcNow.TimeOfDay.ToString().Replace(":", "").Replace(".", "_")
			});
			ULS.SendTraceTag(947351396U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Creating database snapshot for database {0} with extension {1}.", new object[] { database.Name, text }) });
			string text2 = database.Name + text;
			SqlSession nonSnapshotSqlSession = database.NonSnapshotSqlSession;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "EXECUTE('CREATE DATABASE {0}\r\nON\r\n", new object[] { SqlSession.QuoteIdentifier(text2) });
				using (SqlCommand sqlCommand2 = new SqlCommand())
				{
					sqlCommand2.CommandType = CommandType.Text;
					sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT \r\n                                SMF.name,\r\n                                SMF.physical_name \r\n                             FROM \r\n                                sys.master_files as SMF \r\n                             INNER JOIN \r\n                                sys.databases AS SD\r\n                             ON\r\n                                SD.database_id = SMF.database_id \r\n                             WHERE\r\n                                SD.name = '{0}' AND\r\n                                SMF.data_space_id = 1\r\n                             ORDER BY\r\n                                SMF.file_id", new object[] { SqlSession.QuoteString(database.Name) });
					using (SqlDataReader sqlDataReader = nonSnapshotSqlSession.ExecuteReader(sqlCommand2))
					{
						int num = -1;
						while (sqlDataReader.Read())
						{
							num++;
							SqlCommand sqlCommand3 = sqlCommand;
							sqlCommand3.CommandText += string.Format(CultureInfo.InvariantCulture, "{1}(\r\n    Name = ''' + @DatabaseName{0} + ''',\r\n    FileName = '''+ @DatabasePath{0} + '''\r\n)", new object[]
							{
								num,
								(num == 0) ? string.Empty : ","
							});
							string text3 = sqlDataReader.GetValue(0).ToString();
							string text4;
							if (string.IsNullOrEmpty(database.Snapshots.Path))
							{
								text4 = this.CalculateFullPath(Path.GetDirectoryName(sqlDataReader.GetValue(1).ToString().Trim()), text3, text);
							}
							else
							{
								text4 = this.CalculateFullPath(database.Snapshots.Path, text3, text);
							}
							sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@DatabaseName{0}", new object[] { num }), SqlDbType.NVarChar, 128).Value = text3;
							sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@DatabasePath{0}", new object[] { num }), SqlDbType.NVarChar, 259).Value = text4;
						}
					}
				}
				SqlCommand sqlCommand4 = sqlCommand;
				sqlCommand4.CommandText += string.Format(CultureInfo.InvariantCulture, "\r\n    AS SNAPSHOT OF {0}');", new object[] { SqlSession.QuoteIdentifier(database.Name) });
				nonSnapshotSqlSession.ExecuteNonQuery(sqlCommand);
			}
			return text2;
		}

		// Token: 0x06008C5C RID: 35932 RVA: 0x003DA0CC File Offset: 0x003D82CC
		private string GetTwoDigitDate(int dayOrMonth)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[]
			{
				(dayOrMonth < 10) ? "0" : string.Empty,
				dayOrMonth
			});
		}

		// Token: 0x06008C5D RID: 35933 RVA: 0x003DA110 File Offset: 0x003D8310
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

		// Token: 0x06008C5E RID: 35934 RVA: 0x003DA164 File Offset: 0x003D8364
		public override void DeleteSnapshot(SPDatabaseSnapshot snapShot, bool force)
		{
			ULS.SendTraceTag(947351397U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Deleting database snapshot {0}.", new object[] { snapShot.Name }) });
			SPDatabaseServiceInstance failoverServiceInstance = snapShot.Database.FailoverServiceInstance;
			bool flag = false;
			for (int i = 0; i < ((failoverServiceInstance == null) ? 1 : 2); i++)
			{
				SqlSession sqlSession;
				if (i == 0)
				{
					sqlSession = snapShot.Database.ServiceInstance.GetMasterSession(true);
				}
				else
				{
					sqlSession = failoverServiceInstance.GetMasterSession(true);
				}
				sqlSession.ConnectionTimeout = 60;
				using (SqlCommand sqlCommand = new SqlCommand())
				{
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
									throw new SPException(SPResource.GetString("DatabaseSnapshotDeleteError", new object[] { snapShot.Name }));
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
							ULS.SendTraceTag(3470739U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to delete database snapshot {0} for a non-mirrored database. The error contained the following message: {1}", new object[] { snapShot.Name, ex.Message });
							throw;
						}
						if (i != 0 && !flag)
						{
							ULS.SendTraceTag(3470740U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to delete database snapshot {0} for a mirrored database. The error contained the following message: {1}", new object[] { snapShot.Name, ex.Message });
							throw;
						}
						ULS.SendTraceTag(3470741U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to delete database snapshot {0}. The error contained the following message: {1}", new object[] { snapShot.Name, ex.Message });
					}
				}
			}
		}

		// Token: 0x06008C5F RID: 35935 RVA: 0x003DA3F4 File Offset: 0x003D85F4
		public override void RestoreSnapshot(SPDatabaseSnapshot snapShot, bool force)
		{
			SqlConnection.ClearAllPools();
			SqlSession nonSnapshotSqlSession = snapShot.Database.NonSnapshotSqlSession;
			using (SqlCommand sqlCommand = new SqlCommand("\r\n    USE [master]\r\n\r\n    -- Get the proper ID of the database...\r\n    DECLARE @dbid int\r\n    SELECT @dbid=database_id FROM sys.databases WHERE name=@DatabaseName\r\n    IF @dbid IS NULL OR @dbid < 1\r\n    BEGIN\r\n        RETURN\r\n    END\r\n\r\n    -- Delete all old snap shots\r\n    DECLARE @RowCount int\r\n    SET @RowCount = 1\r\n    WHILE (@RowCount <> 0)\r\n    BEGIN\r\n        DECLARE @tempDbName nvarchar(128)\r\n        SELECT TOP 1 @tempDbName = name\r\n        FROM\r\n            sys.databases\r\n        WHERE\r\n            source_database_id IS NOT NULL AND\r\n            source_database_id = @dbid AND\r\n            name <> @SnapshotName\r\n\r\n        SET @RowCount = @@RowCount\r\n        IF (@RowCount <> 0)\r\n        BEGIN\r\n            EXECUTE ('\r\n                DROP DATABASE [' + @tempDbName + ']')\r\n        END\r\n    END\r\n\r\n    -- Run the restore commmand\r\n    EXECUTE ('ALTER DATABASE [' + @DatabaseName + '] SET SINGLE_USER WITH ROLLBACK IMMEDIATE\r\nRESTORE DATABASE [' + @DatabaseName + '] FROM DATABASE_SNAPSHOT=''' + @SnapshotName + ''' WITH RECOVERY')"))
			{
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@SnapshotName", SqlDbType.NVarChar, 128);
				sqlParameter.Value = snapShot.Name;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = snapShot.Database.Name;
				nonSnapshotSqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
	}
}
