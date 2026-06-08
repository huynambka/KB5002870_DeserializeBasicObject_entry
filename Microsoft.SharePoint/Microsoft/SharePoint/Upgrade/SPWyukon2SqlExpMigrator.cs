using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Transactions;
using System.Web.Security;
using Microsoft.SharePoint.RBSWrapper;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200337E RID: 13182
	internal class SPWyukon2SqlExpMigrator : ISPDataSourceMigrator
	{
		// Token: 0x0601EE92 RID: 126610 RVA: 0x00AA6FDC File Offset: 0x00AA51DC
		internal SPWyukon2SqlExpMigrator(IDictionary arguments)
		{
			this.log.EnterMethod("SPWyukon2SqlExpMigrator");
			IDictionary dictionary;
			if (arguments == null)
			{
				dictionary = new Hashtable();
			}
			else
			{
				dictionary = arguments;
			}
			this.masterpassword = (string)dictionary["masterpassword"];
			if (dictionary["masterpassword"] != null)
			{
				if (!(dictionary["masterpassword"] is string))
				{
					SPDataSourceMigratorException.ThrowEx(SPResource.GetString("Arg0ValueNotString", new object[] { "masterpassword" }));
				}
				this.masterpassword = (string)dictionary["masterpassword"];
			}
			else
			{
				this.masterpassword = Membership.GeneratePassword(99, 33);
			}
			if (dictionary["providername"] != null)
			{
				if (!(dictionary["providername"] is string))
				{
					SPDataSourceMigratorException.ThrowEx(SPResource.GetString("Arg0ValueNotString", new object[] { "providername" }));
				}
				this.providerName = (string)dictionary["providername"];
			}
			else
			{
				this.providerName = null;
			}
			this.rbsData = new SPWyukon2SqlExpMigrator.RBSData();
			this.log.LeaveMethod("SPWyukon2SqlExpMigrator");
		}

		// Token: 0x17009FC8 RID: 40904
		// (get) Token: 0x0601EE93 RID: 126611 RVA: 0x00AA7125 File Offset: 0x00AA5325
		// (set) Token: 0x0601EE94 RID: 126612 RVA: 0x00AA7130 File Offset: 0x00AA5330
		public string SourceConnectionString
		{
			get
			{
				return this.sourceConnectionString;
			}
			set
			{
				this.sourceConnectionString = value;
				this.sourceSqlSession = new SqlSession(this.sourceConnectionString, null);
				SqlConnectionStringBuilder sqlConnectionStringBuilder;
				try
				{
					sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.sourceConnectionString);
				}
				catch
				{
					this.log.DebugLog("Can not construct a Connection string from {0}", new object[] { this.sourceConnectionString });
					this.sourceSqlSessionSafe = null;
					this.sourceDatabaseName = null;
					throw;
				}
				this.sourceDatabaseName = sqlConnectionStringBuilder.InitialCatalog;
				sqlConnectionStringBuilder.InitialCatalog = "master";
				this.sourceSqlSessionSafe = new SqlSession(sqlConnectionStringBuilder.ToString(), null);
			}
		}

		// Token: 0x17009FC9 RID: 40905
		// (get) Token: 0x0601EE95 RID: 126613 RVA: 0x00AA71D0 File Offset: 0x00AA53D0
		// (set) Token: 0x0601EE96 RID: 126614 RVA: 0x00AA71D8 File Offset: 0x00AA53D8
		public string DestConnectionString
		{
			get
			{
				return this.destConnectionString;
			}
			set
			{
				this.destConnectionString = value;
				this.destSqlSession = null;
				SqlConnectionStringBuilder sqlConnectionStringBuilder;
				try
				{
					sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.destConnectionString);
				}
				catch
				{
					this.log.DebugLog("Can not construct a Connection string from {0}", new object[] { this.destConnectionString });
					this.destSqlSessionSafe = null;
					this.destDatabaseName = null;
					throw;
				}
				this.destDatabaseName = sqlConnectionStringBuilder.InitialCatalog;
				sqlConnectionStringBuilder.InitialCatalog = "master";
				this.destSqlSessionSafe = new SqlSession(sqlConnectionStringBuilder.ToString(), null);
				this.rbsFilestreamFolder = SPDataSourceMigratorUtilitiesForTasks.SQLDataDir(this.destSqlSessionSafe);
			}
		}

		// Token: 0x17009FCA RID: 40906
		// (set) Token: 0x0601EE97 RID: 126615 RVA: 0x00AA7280 File Offset: 0x00AA5480
		internal string RbsFilestreamFolder
		{
			set
			{
				this.rbsFilestreamFolder = value;
			}
		}

		// Token: 0x17009FCB RID: 40907
		// (get) Token: 0x0601EE98 RID: 126616 RVA: 0x00AA7289 File Offset: 0x00AA5489
		public string SourceDatabaseName
		{
			get
			{
				return this.sourceDatabaseName;
			}
		}

		// Token: 0x17009FCC RID: 40908
		// (get) Token: 0x0601EE99 RID: 126617 RVA: 0x00AA7291 File Offset: 0x00AA5491
		public string DestDatabaseName
		{
			get
			{
				return this.destDatabaseName;
			}
		}

		// Token: 0x17009FCD RID: 40909
		// (get) Token: 0x0601EE9A RID: 126618 RVA: 0x00AA7299 File Offset: 0x00AA5499
		public SqlSession SourceSqlSessionSafe
		{
			get
			{
				return this.sourceSqlSessionSafe;
			}
		}

		// Token: 0x17009FCE RID: 40910
		// (get) Token: 0x0601EE9B RID: 126619 RVA: 0x00AA72A1 File Offset: 0x00AA54A1
		public SqlSession SourceSqlSession
		{
			get
			{
				return this.sourceSqlSession;
			}
		}

		// Token: 0x17009FCF RID: 40911
		// (get) Token: 0x0601EE9C RID: 126620 RVA: 0x00AA72A9 File Offset: 0x00AA54A9
		public SqlSession DestSqlSession
		{
			get
			{
				return this.destSqlSession;
			}
		}

		// Token: 0x17009FD0 RID: 40912
		// (get) Token: 0x0601EE9D RID: 126621 RVA: 0x00AA72B1 File Offset: 0x00AA54B1
		public SqlSession DestSqlSessionSafe
		{
			get
			{
				return this.destSqlSessionSafe;
			}
		}

		// Token: 0x0601EE9E RID: 126622 RVA: 0x00AA72BC File Offset: 0x00AA54BC
		private long SumSizeInTable(SqlSession session, string table, long sizeLimit)
		{
			long num = 0L;
			string text = string.Format(CultureInfo.InvariantCulture, "SELECT SUM(CAST (size AS BIGINT)) FROM {0}", new object[] { table });
			if (sizeLimit > 0L)
			{
				text += string.Format(CultureInfo.InvariantCulture, " WHERE size < {0}", new object[] { sizeLimit });
			}
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				this.log.DebugLog(sqlCommand);
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							num += sqlDataReader.GetInt64(0);
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0601EE9F RID: 126623 RVA: 0x00AA7388 File Offset: 0x00AA5588
		private void SetIsContentDB()
		{
			this.isContentDB = false;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT * FROM SYS.COLUMNS AS SYSCOLUMNS, SYS.TABLES AS SYSTABLES WHERE SYSCOLUMNS.NAME='Content' AND SYSCOLUMNS.OBJECT_ID=SYSTABLES.OBJECT_ID and SYSTABLES.NAME='AllDocStreams'"))
			{
				using (SqlDataReader sqlDataReader = this.SourceSqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						this.log.DebugLog("Source DB is a content db", new object[0]);
						this.isContentDB = true;
					}
					else
					{
						this.log.DebugLog("Source DB is NOT a content db", new object[0]);
						this.isContentDB = false;
					}
				}
			}
		}

		// Token: 0x0601EEA0 RID: 126624 RVA: 0x00AA7430 File Offset: 0x00AA5630
		private void TestRBSInstallation()
		{
			this.log.EnterMethod("TestRBSInstallation");
			if (!this.rbsData.IsRBSInstalled)
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("RBSNotInstalled", new object[0]), true);
			}
			SqlRemoteBlobsAssembly.LoadAssembly();
			if (!SqlRemoteBlobsAssembly.Installed)
			{
				this.log.ErrorLog("I cannot load the RBS assembly. RBS may not be installed!", new object[0]);
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("RBSNotInstalled", new object[0]), true);
			}
			else
			{
				this.log.DebugLog("SqlRemoteBlobs Assembly loaded...", new object[0]);
			}
			if (!SqlRemoteBlobContext.LoadMethods() || !SqlRemoteBlob.LoadMethods())
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotLoadRBSClasses", new object[0]));
			}
			this.log.LeaveMethod("TestRBSInstallation");
		}

		// Token: 0x0601EEA1 RID: 126625 RVA: 0x00AA74F4 File Offset: 0x00AA56F4
		public bool Migrateable()
		{
			this.SetIsContentDB();
			this.TestRBSInstallation();
			try
			{
				SPDataSourceMigratorUtilitiesForTasks.ShrinkDatabase(this.SourceSqlSessionSafe, this.SourceDatabaseName);
			}
			catch (SPDataSourceMigratorException ex)
			{
				this.log.DebugLog("Cannot shrink db. Go on without shrink : {0}", new object[] { ex });
			}
			long num = 0L;
			if (this.isContentDB)
			{
				num += this.SumSizeInTable(this.SourceSqlSession, "[dbo].[AllDocStreams]", -1L);
				num += this.SumSizeInTable(this.SourceSqlSession, "[dbo].[AllDocVersions]", -1L);
				this.log.DebugLog("Total sum of size columns is {0}", new object[] { num });
				num >>= 9;
			}
			this.log.DebugLog("Be optimistic (we'll delete {0} KB data) and see if still there is size problem. If so, stop!", new object[] { num });
			this.TestForSizeWithRBS(this.SourceSqlSession, num, 0L);
			return true;
		}

		// Token: 0x0601EEA2 RID: 126626 RVA: 0x00AA75E0 File Offset: 0x00AA57E0
		public void PreDetach(string dataBaseName)
		{
			long num = 0L;
			this.RBSThreshold = 65536L;
			SqlSession sqlSession = new SqlSession(new SqlConnectionStringBuilder(this.sourceConnectionString)
			{
				InitialCatalog = dataBaseName
			}.ToString(), null);
			SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sqlSession, dataBaseName, "SINGLE_USER");
			if (this.isContentDB)
			{
				num += this.SumSizeInTable(sqlSession, "[dbo].[AllDocStreams]", this.RBSThreshold);
				num += this.SumSizeInTable(sqlSession, "[dbo].[AllDocVersions]", this.RBSThreshold);
				num = (num >> 10) + 1L;
				using (SqlCommand sqlCommand = new SqlCommand("\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                UPDATE [DBO].[AllDocStreams] SET CONTENT=NULL;\r\n                UPDATE [DBO].[AllDocVersions] SET CONTENT=NULL;\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] IMAGE\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] IMAGE"))
				{
					sqlCommand.CommandType = CommandType.Text;
					this.log.DebugLog(sqlCommand);
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			try
			{
				SqlConnection.ClearAllPools();
				SPDataSourceMigratorUtilitiesForTasks.ShrinkDatabase(this.SourceSqlSessionSafe, dataBaseName);
			}
			catch (SPDataSourceMigratorException ex)
			{
				this.log.DebugLog("Cannot shrink db. Go on without shrink : {0}", new object[] { ex });
			}
			try
			{
				SqlConnection.ClearAllPools();
				this.TestForSizeWithRBS(sqlSession, 0L, num);
			}
			catch (SPDataSourceMigratorException ex2)
			{
				this.log.DebugLog("Size limit did not pass with RBSOptimization:" + ex2.Message, new object[0]);
				this.log.DebugLog("Trying RBS treshhold = 0", new object[0]);
				this.RBSThreshold = 0L;
				SqlConnection.ClearAllPools();
				this.TestForSizeWithRBS(sqlSession, 0L, 0L);
			}
			SqlConnection.ClearAllPools();
		}

		// Token: 0x0601EEA3 RID: 126627 RVA: 0x00AA7760 File Offset: 0x00AA5960
		private int CountRowsInTable(SqlSession session, string table)
		{
			int num = 0;
			string text = string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(Id) FROM {0}", new object[] { table });
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				this.log.DebugLog(sqlCommand);
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						num += sqlDataReader.GetInt32(0);
					}
				}
			}
			return num;
		}

		// Token: 0x0601EEA4 RID: 126628 RVA: 0x00AA77F4 File Offset: 0x00AA59F4
		private void TestForSizeWithRBS(SqlSession session, long estimatedMaxCutKB, long estimatedExtra)
		{
			uint num = SPDataSourceMigratorUtilitiesForTasks.DatabaseSize(session, false);
			this.log.DebugLog("Current size of database is {0} KB", new object[] { num });
			if (this.isContentDB)
			{
				uint num2 = 0U;
				num2 += (uint)this.CountRowsInTable(session, "dbo.AllDocStreams");
				num2 += (uint)this.CountRowsInTable(session, "dbo.AllDocVersions");
				num += 2048U;
				num += (num2 * 350U >> 10) + 1U;
			}
			this.log.DebugLog("Estimated size of the database after migration is {0} KB", new object[] { num });
			this.log.DebugLog("Estimated extra is {0} KB", new object[] { estimatedExtra });
			this.log.DebugLog("Estimated max cut from now on is {0} KB", new object[] { estimatedMaxCutKB });
			if ((ulong)num + (ulong)estimatedExtra - (ulong)estimatedMaxCutKB > 3495253UL)
			{
				this.log.DebugLog("Database exceeds Sql Exp size limit " + 3495253 + " KB", new object[0]);
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("SQLExpSizeLimitError", new object[0]));
			}
			this.log.DebugLog("Size test passed", new object[0]);
		}

		// Token: 0x0601EEA5 RID: 126629 RVA: 0x00AA7938 File Offset: 0x00AA5B38
		private void AddColumn(SqlSession session, string schemaName, string tableName, string columnName)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ALTER TABLE {0}.{1} ADD {2} VARBINARY(64)", new object[]
			{
				SqlSession.QuoteIdentifier(schemaName),
				SqlSession.QuoteIdentifier(tableName),
				columnName
			});
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				session.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0601EEA6 RID: 126630 RVA: 0x00AA79A8 File Offset: 0x00AA5BA8
		private void RbsRegisterColumn(SqlSession session, string schemaName, string tableName, string columnName)
		{
			using (SqlCommand sqlCommand = new SqlCommand("mssqlrbs.rbs_sp_register_column"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_name", SqlDbType.NVarChar, 512);
				sqlParameter.Value = tableName;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@column_name", SqlDbType.NVarChar, 512);
				sqlParameter2.Value = columnName;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@schema_name", SqlDbType.NVarChar, 512);
				sqlParameter3.Value = schemaName;
				session.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0601EEA7 RID: 126631 RVA: 0x00AA7A4C File Offset: 0x00AA5C4C
		private void AddRbsColumn(SqlSession session, string schemaName, string tableName, string columnName)
		{
			this.AddColumn(session, schemaName, tableName, columnName);
			this.log.DebugLog("Column {0} added to table {1}", new object[] { columnName, tableName });
			this.RbsRegisterColumn(session, schemaName, tableName, columnName);
			this.log.DebugLog("Column {0} in table {1} registered as a RBS column", new object[] { columnName, tableName });
		}

		// Token: 0x0601EEA8 RID: 126632 RVA: 0x00AA7AB4 File Offset: 0x00AA5CB4
		private void SetForTurnOnRBS()
		{
			string text = "\r\n            INSERT INTO DatabaseInformation(\r\n                Name,\r\n                Value)\r\n            VALUES (\r\n                @infName,\r\n                @infValue)\r\n                ";
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Parameters.Add(new SqlParameter("@infName", "RBSDataSourceMigratorInformationName"));
					sqlCommand.Parameters.Add(new SqlParameter("@infValue", this.providerName));
					this.log.DebugLog(sqlCommand);
					this.destSqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (SqlException ex)
			{
				this.log.InfoLog(ex);
			}
		}

		// Token: 0x0601EEA9 RID: 126633 RVA: 0x00AA7B60 File Offset: 0x00AA5D60
		public void PostAttach()
		{
			this.log.DebugLog("PostAttach started..........", new object[0]);
			if (!this.isContentDB)
			{
				this.log.DebugLog("Database is not a content db, hence no need for PostAttach.", new object[0]);
				return;
			}
			this.destSqlSession = new SqlSession(this.destConnectionString, null);
			this.EnableRBSForDatabase(this.destSqlSession, this.destConnectionString);
			this.AddRbsColumn(this.destSqlSession, "DBO", "AllDocStreams", "RbsId");
			this.AddRbsColumn(this.destSqlSession, "DBO", "AllDocVersions", "RbsId");
			this.log.DebugLog("{0} is buffer size to use during moving data.", new object[] { 8388608 });
			this.log.DebugLog("Moving data in AllDocStreams", new object[0]);
			this.MoveDataStreams(this.sourceSqlSession);
			this.log.DebugLog("Moving data in AllDocVersions", new object[0]);
			this.MoveDataVersions(this.sourceSqlSession);
			this.SetForTurnOnRBS();
			this.log.DebugLog("PostAttach finished successfully..........", new object[0]);
		}

		// Token: 0x0601EEAA RID: 126634 RVA: 0x00AA7C84 File Offset: 0x00AA5E84
		private void AddDataVersions(Guid guid, Guid guidSite, int version, SqlDataReader sourceSqlReader, int dataColumn)
		{
			byte[] array = new byte[8388608];
			long num = 8388608L;
			long num2 = 0L;
			using (SqlConnection sqlConnection = new SqlConnection(this.destConnectionString))
			{
				sqlConnection.Open();
				this.log.VerboseLog("BlobContext is going to be generated.", new object[0]);
				using (SqlRemoteBlobContext sqlRemoteBlobContext = new SqlRemoteBlobContext(sqlConnection))
				{
					this.log.VerboseLog("BlobContext is generated.", new object[0]);
					using (SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.CreateNewBlob())
					{
						while (num >= 8388608L)
						{
							num = sourceSqlReader.GetBytes(dataColumn, num2, array, 0, 8388608);
							num2 += num;
							this.log.VerboseLog("{0} bytes read!", new object[] { num });
							sqlRemoteBlob.Write(array, 0, (int)num);
						}
						this.log.VerboseLog("before blob commit", new object[0]);
						sqlRemoteBlob.Commit();
						this.log.VerboseLog("blob comitted. Now, I can write to rbs column", new object[0]);
						using (TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required))
						{
							sqlConnection.EnlistTransaction(Transaction.Current);
							string text = "\r\n                                UPDATE [DBO].[AllDocVersions] \r\n                                SET RbsId=@blobId \r\n                                WHERE ID=@guid AND SiteId=@guidSite AND Version=@version\r\n                                ";
							using (SqlCommand sqlCommand = new SqlCommand(text, sqlConnection))
							{
								sqlCommand.Parameters.Add(new SqlParameter("@blobId", sqlRemoteBlob.GetBlobId()));
								sqlCommand.Parameters.Add(new SqlParameter("@guid", guid));
								sqlCommand.Parameters.Add(new SqlParameter("@guidSite", guidSite));
								sqlCommand.Parameters.Add(new SqlParameter("@version", version));
								sqlCommand.ExecuteNonQuery();
							}
							transactionScope.Complete();
							this.log.VerboseLog("Blob ID successfully stored", new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x0601EEAB RID: 126635 RVA: 0x00AA7EF8 File Offset: 0x00AA60F8
		private void MoveDataVersions(SqlSession sourceSession)
		{
			Guid guid = new Guid("00000000-0000-0000-0000-000000000000");
			Guid guid2 = new Guid("00000000-0000-0000-0000-000000000000");
			int num = 0;
			bool flag = true;
			string text = "\r\n                SELECT TOP 1000 [Id],[SiteId],[Version],[Content] \r\n                    FROM [DBO].[AllDocVersions] \r\n                    WHERE [SiteId]>@LastSiteId\r\n                        OR ( [SiteId]=@LastSiteId \r\n                                AND ( ([Id]>@LastId) \r\n                                    OR ( [Id]=@LastId AND [Version]>@LastVersion)\r\n                                    )\r\n                           )\r\n                    ORDER BY [SiteId],[Id],[Version]\r\n                    ";
			while (flag)
			{
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.Parameters.AddWithValue("@LastId", guid);
						sqlCommand.Parameters.AddWithValue("@LastSiteId", guid2);
						sqlCommand.Parameters.AddWithValue("@LastVersion", num);
						this.log.DebugLog(sqlCommand);
						using (SqlDataReader sqlDataReader = sourceSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess))
						{
							flag = sqlDataReader.HasRows;
							while (sqlDataReader.Read())
							{
								guid = sqlDataReader.GetGuid(0);
								guid2 = sqlDataReader.GetGuid(1);
								num = sqlDataReader.GetInt32(2);
								this.log.VerboseLog("Read Id is {0} SiteId is {1} Version is {2}", new object[] { guid, guid2, num });
								if (!sqlDataReader.IsDBNull(3))
								{
									this.AddDataVersions(guid, guid2, num, sqlDataReader, 3);
								}
								else
								{
									this.log.VerboseLog("NULL value in content. Will not be copied!", new object[0]);
								}
							}
						}
					}
				}
				catch (SqlException ex)
				{
					this.log.DebugLog("Fail to move data, with exception {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x0601EEAC RID: 126636 RVA: 0x00AA80D0 File Offset: 0x00AA62D0
		private void AddDataStreams(Guid guid, byte level, SqlDataReader sourceSqlReader, int dataColumn)
		{
			byte[] array = new byte[8388608];
			long num = 8388608L;
			long num2 = 0L;
			using (SqlConnection sqlConnection = new SqlConnection(this.destConnectionString))
			{
				sqlConnection.Open();
				this.log.VerboseLog("BlobContext is going to be generated.", new object[0]);
				using (SqlRemoteBlobContext sqlRemoteBlobContext = new SqlRemoteBlobContext(sqlConnection))
				{
					this.log.VerboseLog("BlobContext is generated.", new object[0]);
					using (SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.CreateNewBlob())
					{
						while (num >= 8388608L)
						{
							num = sourceSqlReader.GetBytes(dataColumn, num2, array, 0, 8388608);
							num2 += num;
							this.log.VerboseLog("{0} bytes read!", new object[] { num });
							sqlRemoteBlob.Write(array, 0, (int)num);
						}
						this.log.VerboseLog("before blob commit", new object[0]);
						sqlRemoteBlob.Commit();
						this.log.VerboseLog("blob comitted. Now, I can write to rbs column", new object[0]);
						using (TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required))
						{
							sqlConnection.EnlistTransaction(Transaction.Current);
							string text = "\r\n                                UPDATE [DBO].[AllDocStreams] \r\n                                SET RbsId=@blobId \r\n                                WHERE Id=@guid AND Level=@level\r\n                                ";
							using (SqlCommand sqlCommand = new SqlCommand(text, sqlConnection))
							{
								sqlCommand.Parameters.Add(new SqlParameter("@blobId", sqlRemoteBlob.GetBlobId()));
								sqlCommand.Parameters.Add(new SqlParameter("@guid", guid));
								sqlCommand.Parameters.Add(new SqlParameter("@level", level));
								sqlCommand.ExecuteNonQuery();
							}
							transactionScope.Complete();
							this.log.VerboseLog("Blob Id successfully stored", new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x0601EEAD RID: 126637 RVA: 0x00AA8324 File Offset: 0x00AA6524
		private void MoveDataStreams(SqlSession sourceSession)
		{
			Guid guid = new Guid("00000000-0000-0000-0000-000000000000");
			byte b = 0;
			bool flag = true;
			string text = "\r\n                SELECT TOP 1000 [Id],[Level],[Content] \r\n                    FROM [DBO].[AllDocStreams] \r\n                    WHERE [Id]>@LastId \r\n                        OR ( [Id]=@LastId AND [Level]>@LastLevel) \r\n                    ORDER BY [Id],[Level]\r\n                    ";
			while (flag)
			{
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.Parameters.AddWithValue("@LastId", guid);
						sqlCommand.Parameters.AddWithValue("@LastLevel", b);
						this.log.DebugLog(sqlCommand);
						using (SqlDataReader sqlDataReader = sourceSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess))
						{
							flag = sqlDataReader.HasRows;
							while (sqlDataReader.Read())
							{
								guid = sqlDataReader.GetGuid(0);
								b = sqlDataReader.GetByte(1);
								this.log.VerboseLog("Read Id is {0} level is {1}", new object[] { guid, b });
								if (!sqlDataReader.IsDBNull(2))
								{
									this.AddDataStreams(guid, b, sqlDataReader, 2);
								}
								else
								{
									this.log.VerboseLog("NULL value in content. Will not be copied!", new object[0]);
								}
							}
						}
					}
				}
				catch (SqlException ex)
				{
					this.log.DebugLog("Fail to move data, with exception {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x0601EEAE RID: 126638 RVA: 0x00AA8498 File Offset: 0x00AA6698
		private string CutAsFileStreamDirBase(string candidate)
		{
			string text;
			if (candidate.Length > 30)
			{
				text = candidate.Substring(0, 30);
			}
			else
			{
				text = candidate;
			}
			return text;
		}

		// Token: 0x0601EEAF RID: 126639 RVA: 0x00AA84C0 File Offset: 0x00AA66C0
		private void EnableRBSForDatabase(SqlSession session, string connectionString)
		{
			this.log.EnterMethod("EnableRBSForDatabase");
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			SPDatabaseSequence.fixDBCompatLevel(session, SPDataSourceMigratorLog.Destinations.ToSPLog);
			string text = string.Format(CultureInfo.InvariantCulture, "IF (SELECT IS_MASTER_KEY_ENCRYPTED_BY_SERVER FROM SYS.DATABASES WHERE NAME=@dbname) = 0 CREATE MASTER KEY ENCRYPTION BY PASSWORD = '{0}'", new object[] { this.masterpassword });
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add(new SqlParameter("@dbname", sqlConnectionStringBuilder.InitialCatalog));
				session.ExecuteNonQuery(sqlCommand);
			}
			this.log.DebugLog("Master key generated", new object[0]);
			string dataSource = sqlConnectionStringBuilder.DataSource;
			int num = dataSource.IndexOf('\\');
			if (num < 1)
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotGetMachineName", new object[0]));
			}
			string text2 = dataSource.Substring(0, num);
			string text3 = dataSource.Substring(num + 1);
			this.log.DebugLog("Arguments to pass to GetWMIFilestreamLevel: machineName={0} instanceName={1}", new object[] { text2, text3 });
			string text4;
			uint wmifilestreamLevel = SPDataSourceMigratorUtilitiesForTasks.GetWMIFilestreamLevel(text2, text3, out text4);
			this.log.DebugLog("GetWMIFilestreamLevel return value:{0} sharename={1}", new object[] { wmifilestreamLevel, text4 });
			int num2;
			if (wmifilestreamLevel < 2U)
			{
				num2 = 2;
			}
			else
			{
				num2 = (int)wmifilestreamLevel;
			}
			if (string.IsNullOrEmpty(text4))
			{
				text4 = text3;
			}
			long num3 = SPDataSourceMigratorUtilitiesForTasks.SetWMIFilestreamLevel(text2, text3, Convert.ToString(num2, CultureInfo.InvariantCulture), text4);
			this.log.DebugLog("SetWMIFilestreamLevel return value:{0}", new object[] { num3 });
			text = "sp_configure";
			using (SqlCommand sqlCommand2 = new SqlCommand(text))
			{
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				sqlCommand2.Parameters.Add(new SqlParameter("@configname ", "filestream_access_level"));
				sqlCommand2.Parameters.Add(new SqlParameter("@configvalue ", 2));
				this.log.DebugLog(sqlCommand2);
				session.ExecuteNonQuery(sqlCommand2);
			}
			text = "RECONFIGURE";
			using (SqlCommand sqlCommand3 = new SqlCommand(text))
			{
				sqlCommand3.CommandType = CommandType.Text;
				this.log.DebugLog(sqlCommand3);
				session.ExecuteNonQuery(sqlCommand3);
			}
			if (!this.rbsFilestreamFolder.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				this.rbsFilestreamFolder += Path.DirectorySeparatorChar.ToString();
			}
			string text5 = this.rbsFilestreamFolder + this.CutAsFileStreamDirBase(sqlConnectionStringBuilder.InitialCatalog) + "FilestreamDir";
			while (new FileInfo(this.rbsFilestreamFolder).Exists)
			{
				Guid guid = Guid.NewGuid();
				text5 = this.rbsFilestreamFolder + "FilestreamDir" + this.CutAsFileStreamDirBase(guid.ToString("N"));
			}
			text = string.Format(CultureInfo.InvariantCulture, "ALTER DATABASE {0} ADD FILEGROUP RBSFilestreamProviderFileGroup CONTAINS filestream;ALTER DATABASE {1} ADD FILE (NAME = RBSFilestreamFile, FILENAME = '{2}') TO FILEGROUP RBSFilestreamProviderFileGroup", new object[]
			{
				SqlSession.QuoteIdentifier(sqlConnectionStringBuilder.InitialCatalog),
				SqlSession.QuoteIdentifier(sqlConnectionStringBuilder.InitialCatalog),
				text5
			});
			using (SqlCommand sqlCommand4 = new SqlCommand(text))
			{
				sqlCommand4.CommandType = CommandType.Text;
				this.log.DebugLog(sqlCommand4);
				session.ExecuteNonQuery(sqlCommand4);
			}
			text = this.rbsData.RBSEnableScript;
			this.log.DebugLog("Script file '{0}' will be run.", new object[] { text });
			session.ExecuteScript(text);
			this.log.DebugLog("RBSEnableScript is Run", new object[0]);
			using (SqlCommand sqlCommand5 = new SqlCommand("[MSSQLRBS].[RBS_SP_ENABLE_RBS]"))
			{
				sqlCommand5.CommandType = CommandType.StoredProcedure;
				this.log.DebugLog(sqlCommand5);
				session.ExecuteNonQuery(sqlCommand5);
			}
			session.ExecuteScript(this.rbsData.RBSFileStreamProviderSetupScript);
			this.log.DebugLog("RBSFileStreamProviderSetupScript is Run", new object[0]);
			if (this.providerName == null)
			{
				this.providerName = "FileStreamProvider";
			}
			using (SqlCommand sqlCommand6 = new SqlCommand("[MSSQLRBS_FILESTREAM].[RBS_FS_SP_SETUP]"))
			{
				sqlCommand6.CommandType = CommandType.StoredProcedure;
				sqlCommand6.Parameters.Add(new SqlParameter("@filegroup_name", "DEFAULT"));
				sqlCommand6.Parameters.Add(new SqlParameter("@schema_suffix", this.providerName));
				this.log.DebugLog(sqlCommand6);
				session.ExecuteNonQuery(sqlCommand6);
			}
			using (SqlCommand sqlCommand7 = new SqlCommand("[MSSQLRBS].[RBS_SP_ADD_BLOB_STORE]"))
			{
				sqlCommand7.CommandType = CommandType.StoredProcedure;
				sqlCommand7.Parameters.Add(new SqlParameter("@blob_store_name", this.providerName));
				SqlParameter sqlParameter = new SqlParameter();
				sqlParameter.SqlDbType = SqlDbType.Xml;
				sqlParameter.ParameterName = "@blob_store_config";
				sqlParameter.Value = string.Format(CultureInfo.InvariantCulture, "<blob_store_config> \r\n    <common>\r\n        <blob_store_type> Filestream </blob_store_type> \r\n        <backend_blob_store_version> 1.0.0.0 </backend_blob_store_version> \r\n        <min_provider_version_supported> 1.0.0.0 </min_provider_version_supported> \r\n        <blob_store_location> Data Source={0};Initial Catalog={1};Integrated Security=True;Application Name=&quot;Remote Blob Storage FILESTREAM Provider&quot; </blob_store_location> \r\n    </common>\r\n    <core>\r\n        <config_item_list>\r\n            <config_item key = \"schema_suffix\" value = \"{2}\" />\r\n            <config_item key = \"max_size_inband_read\" value = \"262144\" />\r\n            <config_item key = \"tran_pool_size\" value = \"5\" />\r\n            <config_item key = \"tran_pool_tran_lifetime\" value = \"time 00:01:00\" />\r\n        </config_item_list>\r\n    </core> \r\n    <extended>\r\n        <config_item_list>\r\n            <config_item key = \"filegroup_name\" value = \"DEFAULT\" />\r\n            <config_item key = \"max_pool_size\" value = \"200000\" />\r\n            <config_item key = \"max_size_inband_write\" value = \"262144\" />\r\n            <config_item key = \"max_size_inline_blob\" value = \"{3}\" />\r\n            <config_item key = \"write_allocation_size\" value = \"0\" />\r\n        </config_item_list>\r\n    </extended> \r\n</blob_store_config>\r\n                ", new object[] { dataSource, sqlConnectionStringBuilder.InitialCatalog, this.providerName, this.RBSThreshold });
				sqlCommand7.Parameters.Add(sqlParameter);
				SqlParameter sqlParameter2 = new SqlParameter();
				sqlParameter2.SqlDbType = SqlDbType.SmallInt;
				sqlParameter2.ParameterName = "@blob_store_id";
				sqlParameter2.Direction = ParameterDirection.Output;
				sqlCommand7.Parameters.Add(sqlParameter2);
				session.ExecuteNonQuery(sqlCommand7);
			}
			this.SetRBSConfigValue(session, "default_blob_store_name", this.providerName);
			this.log.DebugLog("Default blob store is set", new object[0]);
			using (SqlCommand sqlCommand8 = new SqlCommand("update mssqlrbs_resources.rbs_internal_collections set delete_pending = 0"))
			{
				this.log.DebugLog(sqlCommand8);
				session.ExecuteNonQuery(sqlCommand8);
			}
			this.SetRBSConfigValue(session, "garbage_collection_time_window", "days 1");
			this.SetRBSConfigValue(session, "delete_scan_period", "days 1");
			this.log.DebugLog("GC retention period is changed", new object[0]);
			this.log.LeaveMethod("EnableRBSForDatabase");
		}

		// Token: 0x0601EEB0 RID: 126640 RVA: 0x00AA8B3C File Offset: 0x00AA6D3C
		private void SetRBSConfigValue(SqlSession session, string configKey, string configValue)
		{
			using (SqlCommand sqlCommand = new SqlCommand("[mssqlrbs].[rbs_sp_set_config_value]"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@config_key", configKey));
				sqlCommand.Parameters.Add(new SqlParameter("@config_value", configValue));
				this.log.DebugLog(sqlCommand);
				session.ExecuteNonQuery(sqlCommand);
			}
			this.log.DebugLog("Config value changed", new object[0]);
		}

		// Token: 0x0401964D RID: 104013
		private const int WyukonToSqlExpressSizeLimitInKB = 3495253;

		// Token: 0x0401964E RID: 104014
		private const int fileStreamDirBaseLengthLimit = 30;

		// Token: 0x0401964F RID: 104015
		private const long RBSOptimizationThresholdConst = 65536L;

		// Token: 0x04019650 RID: 104016
		internal const string ARGNAMEMASTERPASSWORD = "masterpassword";

		// Token: 0x04019651 RID: 104017
		internal const string ARGNAMEPROVIDERNAME = "providername";

		// Token: 0x04019652 RID: 104018
		private const string SETCONTENTBENULLSQL = "\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                UPDATE [DBO].[AllDocStreams] SET CONTENT=NULL;\r\n                UPDATE [DBO].[AllDocVersions] SET CONTENT=NULL;\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] IMAGE\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] IMAGE";

		// Token: 0x04019653 RID: 104019
		private const int dataReadBufferSize = 8388608;

		// Token: 0x04019654 RID: 104020
		private const string xmlConfString = "<blob_store_config> \r\n    <common>\r\n        <blob_store_type> Filestream </blob_store_type> \r\n        <backend_blob_store_version> 1.0.0.0 </backend_blob_store_version> \r\n        <min_provider_version_supported> 1.0.0.0 </min_provider_version_supported> \r\n        <blob_store_location> Data Source={0};Initial Catalog={1};Integrated Security=True;Application Name=&quot;Remote Blob Storage FILESTREAM Provider&quot; </blob_store_location> \r\n    </common>\r\n    <core>\r\n        <config_item_list>\r\n            <config_item key = \"schema_suffix\" value = \"{2}\" />\r\n            <config_item key = \"max_size_inband_read\" value = \"262144\" />\r\n            <config_item key = \"tran_pool_size\" value = \"5\" />\r\n            <config_item key = \"tran_pool_tran_lifetime\" value = \"time 00:01:00\" />\r\n        </config_item_list>\r\n    </core> \r\n    <extended>\r\n        <config_item_list>\r\n            <config_item key = \"filegroup_name\" value = \"DEFAULT\" />\r\n            <config_item key = \"max_pool_size\" value = \"200000\" />\r\n            <config_item key = \"max_size_inband_write\" value = \"262144\" />\r\n            <config_item key = \"max_size_inline_blob\" value = \"{3}\" />\r\n            <config_item key = \"write_allocation_size\" value = \"0\" />\r\n        </config_item_list>\r\n    </extended> \r\n</blob_store_config>\r\n                ";

		// Token: 0x04019655 RID: 104021
		private string sourceDatabaseName;

		// Token: 0x04019656 RID: 104022
		private string destDatabaseName;

		// Token: 0x04019657 RID: 104023
		private string sourceConnectionString;

		// Token: 0x04019658 RID: 104024
		private string destConnectionString;

		// Token: 0x04019659 RID: 104025
		private SqlSession sourceSqlSession;

		// Token: 0x0401965A RID: 104026
		private SqlSession sourceSqlSessionSafe;

		// Token: 0x0401965B RID: 104027
		private SqlSession destSqlSession;

		// Token: 0x0401965C RID: 104028
		private SqlSession destSqlSessionSafe;

		// Token: 0x0401965D RID: 104029
		private string masterpassword;

		// Token: 0x0401965E RID: 104030
		private string providerName;

		// Token: 0x0401965F RID: 104031
		private string rbsFilestreamFolder;

		// Token: 0x04019660 RID: 104032
		private bool isContentDB;

		// Token: 0x04019661 RID: 104033
		private long RBSThreshold = 65536L;

		// Token: 0x04019662 RID: 104034
		private SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPWyukon2SqlExpMigrator).Name);

		// Token: 0x04019663 RID: 104035
		private SPWyukon2SqlExpMigrator.RBSData rbsData;

		// Token: 0x0200337F RID: 13183
		private class RBSData
		{
			// Token: 0x0601EEB1 RID: 126641 RVA: 0x00AA8BD0 File Offset: 0x00AA6DD0
			internal RBSData()
			{
				this.log.EnterMethod("RBSData");
				this.rbsProductCode = null;
				this.rbsEnableScript = null;
				this.rbsFileStreamProviderSetupScript = null;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Remote Blob Storage\\ProductCodes"))
				{
					this.isRbsInstalled = false;
					if (registryKey == null)
					{
						this.log.DebugLog("Cannot open the Remote Blob Storage product codes '{0}'. No RBS is installed.", new object[] { "SOFTWARE\\Microsoft\\Remote Blob Storage\\ProductCodes" });
						this.isRbsInstalled = false;
					}
					else if (registryKey.ValueCount < 1)
					{
						this.log.DebugLog("Cannot find product code", new object[0]);
						this.isRbsInstalled = false;
					}
					else
					{
						this.log.DebugLog("Registry value read. There are {0} values in the key '{1}'. Taking the first one", new object[] { registryKey.ValueCount, registryKey.Name });
						string text = registryKey.GetValueNames()[0];
						this.log.DebugLog("Read RBS product code is :'{0}'.", new object[] { text });
						this.rbsProductCode = this.ConvertProductCode(text);
						this.log.DebugLog("Converted RBS product code is :'{0}'.", new object[] { this.rbsProductCode });
						if (this.rbsProductCode == null)
						{
							this.log.DebugLog("Read RBS product code, has an error.", new object[0]);
							this.isRbsInstalled = false;
						}
						else
						{
							this.log.DebugLog("RBSData is initialized. Product code is OK.", new object[0]);
							this.rbsEnableScript = this.ReadFilenameFromRegistry("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\CC25A92D98BED39488521AFFD7D0A646");
							this.rbsFileStreamProviderSetupScript = this.ReadFilenameFromRegistry("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\AF58FF69B602D6B4BBDECA46181E638D");
							if (string.IsNullOrEmpty(this.rbsEnableScript) || string.IsNullOrEmpty(this.rbsFileStreamProviderSetupScript))
							{
								this.log.DebugLog("Cannot get RBS script files correctly.", new object[0]);
								this.log.DebugLog("Read RBSEnableScript:{0}", new object[] { this.rbsEnableScript });
								this.log.DebugLog("Read RBSFileStreamProviderSetupScript:{0}", new object[] { this.rbsFileStreamProviderSetupScript });
								this.isRbsInstalled = false;
							}
							else if (!new FileInfo(this.rbsEnableScript).Exists)
							{
								this.log.DebugLog("RBSEnableScript does not exist", new object[0]);
								this.isRbsInstalled = false;
							}
							else if (!new FileInfo(this.rbsFileStreamProviderSetupScript).Exists)
							{
								this.log.DebugLog("RBSFileStreamProviderSetupScript does not exist", new object[0]);
								this.isRbsInstalled = false;
							}
							else
							{
								this.isRbsInstalled = true;
							}
						}
					}
				}
				this.log.LeaveMethod("RBSData");
			}

			// Token: 0x0601EEB2 RID: 126642 RVA: 0x00AA8EA0 File Offset: 0x00AA70A0
			private string ConvertProductCode(string productCode)
			{
				char[] array = productCode.ToCharArray();
				if (array.Length != 38)
				{
					return null;
				}
				return new string(new char[]
				{
					array[8],
					array[7],
					array[6],
					array[5],
					array[4],
					array[3],
					array[2],
					array[1],
					array[13],
					array[12],
					array[11],
					array[10],
					array[18],
					array[17],
					array[16],
					array[15],
					array[21],
					array[20],
					array[23],
					array[22],
					array[26],
					array[25],
					array[28],
					array[27],
					array[30],
					array[29],
					array[32],
					array[31],
					array[34],
					array[33],
					array[36],
					array[35]
				});
			}

			// Token: 0x0601EEB3 RID: 126643 RVA: 0x00AA8FBC File Offset: 0x00AA71BC
			private string ReadFilenameFromRegistry(string regKeyName)
			{
				string text;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(regKeyName))
				{
					if (registryKey == null)
					{
						this.log.DebugLog("Cannot open the Remote Blob Storage Enable Script Registry Key.", new object[0]);
						text = null;
					}
					else
					{
						this.log.DebugLog("Registry value read. There are {0} values in the key '{1}'.", new object[] { registryKey.ValueCount, registryKey.Name });
						text = (string)registryKey.GetValue(this.rbsProductCode);
					}
				}
				return text;
			}

			// Token: 0x17009FD1 RID: 40913
			// (get) Token: 0x0601EEB4 RID: 126644 RVA: 0x00AA9050 File Offset: 0x00AA7250
			internal string RBSEnableScript
			{
				get
				{
					return this.rbsEnableScript;
				}
			}

			// Token: 0x17009FD2 RID: 40914
			// (get) Token: 0x0601EEB5 RID: 126645 RVA: 0x00AA9058 File Offset: 0x00AA7258
			internal string RBSFileStreamProviderSetupScript
			{
				get
				{
					return this.rbsFileStreamProviderSetupScript;
				}
			}

			// Token: 0x17009FD3 RID: 40915
			// (get) Token: 0x0601EEB6 RID: 126646 RVA: 0x00AA9060 File Offset: 0x00AA7260
			internal bool IsRBSInstalled
			{
				get
				{
					return this.isRbsInstalled;
				}
			}

			// Token: 0x04019664 RID: 104036
			private const string RegKeyRBSProductCodes = "SOFTWARE\\Microsoft\\Remote Blob Storage\\ProductCodes";

			// Token: 0x04019665 RID: 104037
			private const string RegKeyRBSEnableScript = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\CC25A92D98BED39488521AFFD7D0A646";

			// Token: 0x04019666 RID: 104038
			private const string RegKeyRBSFileStreamProviderSetupScript = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\AF58FF69B602D6B4BBDECA46181E638D";

			// Token: 0x04019667 RID: 104039
			private string rbsProductCode;

			// Token: 0x04019668 RID: 104040
			private bool isRbsInstalled;

			// Token: 0x04019669 RID: 104041
			private string rbsEnableScript;

			// Token: 0x0401966A RID: 104042
			private string rbsFileStreamProviderSetupScript;

			// Token: 0x0401966B RID: 104043
			private SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPWyukon2SqlExpMigrator.RBSData).Name);
		}
	}
}
