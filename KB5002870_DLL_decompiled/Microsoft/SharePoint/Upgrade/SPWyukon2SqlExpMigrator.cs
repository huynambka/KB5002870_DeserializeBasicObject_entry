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

namespace Microsoft.SharePoint.Upgrade;

internal class SPWyukon2SqlExpMigrator : ISPDataSourceMigrator
{
	private class RBSData
	{
		private const string RegKeyRBSProductCodes = "SOFTWARE\\Microsoft\\Remote Blob Storage\\ProductCodes";

		private const string RegKeyRBSEnableScript = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\CC25A92D98BED39488521AFFD7D0A646";

		private const string RegKeyRBSFileStreamProviderSetupScript = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\AF58FF69B602D6B4BBDECA46181E638D";

		private string rbsProductCode;

		private bool isRbsInstalled;

		private string rbsEnableScript;

		private string rbsFileStreamProviderSetupScript;

		private SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(RBSData).Name);

		internal string RBSEnableScript => rbsEnableScript;

		internal string RBSFileStreamProviderSetupScript => rbsFileStreamProviderSetupScript;

		internal bool IsRBSInstalled => isRbsInstalled;

		internal RBSData()
		{
			log.EnterMethod("RBSData");
			rbsProductCode = null;
			rbsEnableScript = null;
			rbsFileStreamProviderSetupScript = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Remote Blob Storage\\ProductCodes"))
			{
				isRbsInstalled = false;
				if (registryKey == null)
				{
					log.DebugLog("Cannot open the Remote Blob Storage product codes '{0}'. No RBS is installed.", "SOFTWARE\\Microsoft\\Remote Blob Storage\\ProductCodes");
					isRbsInstalled = false;
				}
				else if (registryKey.ValueCount < 1)
				{
					log.DebugLog("Cannot find product code");
					isRbsInstalled = false;
				}
				else
				{
					log.DebugLog("Registry value read. There are {0} values in the key '{1}'. Taking the first one", registryKey.ValueCount, registryKey.Name);
					string text = registryKey.GetValueNames()[0];
					log.DebugLog("Read RBS product code is :'{0}'.", text);
					rbsProductCode = ConvertProductCode(text);
					log.DebugLog("Converted RBS product code is :'{0}'.", rbsProductCode);
					if (rbsProductCode == null)
					{
						log.DebugLog("Read RBS product code, has an error.");
						isRbsInstalled = false;
					}
					else
					{
						log.DebugLog("RBSData is initialized. Product code is OK.");
						rbsEnableScript = ReadFilenameFromRegistry("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\CC25A92D98BED39488521AFFD7D0A646");
						rbsFileStreamProviderSetupScript = ReadFilenameFromRegistry("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\S-1-5-18\\Components\\AF58FF69B602D6B4BBDECA46181E638D");
						if (string.IsNullOrEmpty(rbsEnableScript) || string.IsNullOrEmpty(rbsFileStreamProviderSetupScript))
						{
							log.DebugLog("Cannot get RBS script files correctly.");
							log.DebugLog("Read RBSEnableScript:{0}", rbsEnableScript);
							log.DebugLog("Read RBSFileStreamProviderSetupScript:{0}", rbsFileStreamProviderSetupScript);
							isRbsInstalled = false;
						}
						else if (!new FileInfo(rbsEnableScript).Exists)
						{
							log.DebugLog("RBSEnableScript does not exist");
							isRbsInstalled = false;
						}
						else if (!new FileInfo(rbsFileStreamProviderSetupScript).Exists)
						{
							log.DebugLog("RBSFileStreamProviderSetupScript does not exist");
							isRbsInstalled = false;
						}
						else
						{
							isRbsInstalled = true;
						}
					}
				}
			}
			log.LeaveMethod("RBSData");
		}

		private string ConvertProductCode(string productCode)
		{
			char[] array = productCode.ToCharArray();
			if (array.Length != 38)
			{
				return null;
			}
			return new string(new char[32]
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

		private string ReadFilenameFromRegistry(string regKeyName)
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(regKeyName);
			if (registryKey == null)
			{
				log.DebugLog("Cannot open the Remote Blob Storage Enable Script Registry Key.");
				return null;
			}
			log.DebugLog("Registry value read. There are {0} values in the key '{1}'.", registryKey.ValueCount, registryKey.Name);
			return (string)registryKey.GetValue(rbsProductCode);
		}
	}

	private const int WyukonToSqlExpressSizeLimitInKB = 3495253;

	private const int fileStreamDirBaseLengthLimit = 30;

	private const long RBSOptimizationThresholdConst = 65536L;

	internal const string ARGNAMEMASTERPASSWORD = "masterpassword";

	internal const string ARGNAMEPROVIDERNAME = "providername";

	private const string SETCONTENTBENULLSQL = "\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                UPDATE [DBO].[AllDocStreams] SET CONTENT=NULL;\r\n                UPDATE [DBO].[AllDocVersions] SET CONTENT=NULL;\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] IMAGE\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] IMAGE";

	private const int dataReadBufferSize = 8388608;

	private const string xmlConfString = "<blob_store_config> \r\n    <common>\r\n        <blob_store_type> Filestream </blob_store_type> \r\n        <backend_blob_store_version> 1.0.0.0 </backend_blob_store_version> \r\n        <min_provider_version_supported> 1.0.0.0 </min_provider_version_supported> \r\n        <blob_store_location> Data Source={0};Initial Catalog={1};Integrated Security=True;Application Name=&quot;Remote Blob Storage FILESTREAM Provider&quot; </blob_store_location> \r\n    </common>\r\n    <core>\r\n        <config_item_list>\r\n            <config_item key = \"schema_suffix\" value = \"{2}\" />\r\n            <config_item key = \"max_size_inband_read\" value = \"262144\" />\r\n            <config_item key = \"tran_pool_size\" value = \"5\" />\r\n            <config_item key = \"tran_pool_tran_lifetime\" value = \"time 00:01:00\" />\r\n        </config_item_list>\r\n    </core> \r\n    <extended>\r\n        <config_item_list>\r\n            <config_item key = \"filegroup_name\" value = \"DEFAULT\" />\r\n            <config_item key = \"max_pool_size\" value = \"200000\" />\r\n            <config_item key = \"max_size_inband_write\" value = \"262144\" />\r\n            <config_item key = \"max_size_inline_blob\" value = \"{3}\" />\r\n            <config_item key = \"write_allocation_size\" value = \"0\" />\r\n        </config_item_list>\r\n    </extended> \r\n</blob_store_config>\r\n                ";

	private string sourceDatabaseName;

	private string destDatabaseName;

	private string sourceConnectionString;

	private string destConnectionString;

	private SqlSession sourceSqlSession;

	private SqlSession sourceSqlSessionSafe;

	private SqlSession destSqlSession;

	private SqlSession destSqlSessionSafe;

	private string masterpassword;

	private string providerName;

	private string rbsFilestreamFolder;

	private bool isContentDB;

	private long RBSThreshold = 65536L;

	private SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPWyukon2SqlExpMigrator).Name);

	private RBSData rbsData;

	public string SourceConnectionString
	{
		get
		{
			return sourceConnectionString;
		}
		set
		{
			sourceConnectionString = value;
			sourceSqlSession = new SqlSession(sourceConnectionString);
			SqlConnectionStringBuilder sqlConnectionStringBuilder;
			try
			{
				sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sourceConnectionString);
			}
			catch
			{
				log.DebugLog("Can not construct a Connection string from {0}", sourceConnectionString);
				sourceSqlSessionSafe = null;
				sourceDatabaseName = null;
				throw;
			}
			sourceDatabaseName = sqlConnectionStringBuilder.InitialCatalog;
			sqlConnectionStringBuilder.InitialCatalog = "master";
			sourceSqlSessionSafe = new SqlSession(sqlConnectionStringBuilder.ToString());
		}
	}

	public string DestConnectionString
	{
		get
		{
			return destConnectionString;
		}
		set
		{
			destConnectionString = value;
			destSqlSession = null;
			SqlConnectionStringBuilder sqlConnectionStringBuilder;
			try
			{
				sqlConnectionStringBuilder = new SqlConnectionStringBuilder(destConnectionString);
			}
			catch
			{
				log.DebugLog("Can not construct a Connection string from {0}", destConnectionString);
				destSqlSessionSafe = null;
				destDatabaseName = null;
				throw;
			}
			destDatabaseName = sqlConnectionStringBuilder.InitialCatalog;
			sqlConnectionStringBuilder.InitialCatalog = "master";
			destSqlSessionSafe = new SqlSession(sqlConnectionStringBuilder.ToString());
			rbsFilestreamFolder = SPDataSourceMigratorUtilitiesForTasks.SQLDataDir(destSqlSessionSafe);
		}
	}

	internal string RbsFilestreamFolder
	{
		set
		{
			rbsFilestreamFolder = value;
		}
	}

	public string SourceDatabaseName => sourceDatabaseName;

	public string DestDatabaseName => destDatabaseName;

	public SqlSession SourceSqlSessionSafe => sourceSqlSessionSafe;

	public SqlSession SourceSqlSession => sourceSqlSession;

	public SqlSession DestSqlSession => destSqlSession;

	public SqlSession DestSqlSessionSafe => destSqlSessionSafe;

	internal SPWyukon2SqlExpMigrator(IDictionary arguments)
	{
		log.EnterMethod("SPWyukon2SqlExpMigrator");
		IDictionary dictionary = ((arguments != null) ? arguments : new Hashtable());
		masterpassword = (string)dictionary["masterpassword"];
		if (dictionary["masterpassword"] != null)
		{
			if (!(dictionary["masterpassword"] is string))
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("Arg0ValueNotString", "masterpassword"));
			}
			masterpassword = (string)dictionary["masterpassword"];
		}
		else
		{
			masterpassword = Membership.GeneratePassword(99, 33);
		}
		if (dictionary["providername"] != null)
		{
			if (!(dictionary["providername"] is string))
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("Arg0ValueNotString", "providername"));
			}
			providerName = (string)dictionary["providername"];
		}
		else
		{
			providerName = null;
		}
		rbsData = new RBSData();
		log.LeaveMethod("SPWyukon2SqlExpMigrator");
	}

	private long SumSizeInTable(SqlSession session, string table, long sizeLimit)
	{
		long num = 0L;
		string text = string.Format(CultureInfo.InvariantCulture, "SELECT SUM(CAST (size AS BIGINT)) FROM {0}", new object[1] { table });
		if (sizeLimit > 0)
		{
			text += string.Format(CultureInfo.InvariantCulture, " WHERE size < {0}", new object[1] { sizeLimit });
		}
		using SqlCommand sqlCommand = new SqlCommand(text);
		log.DebugLog(sqlCommand);
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if (!sqlDataReader.IsDBNull(0))
			{
				num += sqlDataReader.GetInt64(0);
			}
		}
		return num;
	}

	private void SetIsContentDB()
	{
		isContentDB = false;
		using SqlCommand command = new SqlCommand("SELECT * FROM SYS.COLUMNS AS SYSCOLUMNS, SYS.TABLES AS SYSTABLES WHERE SYSCOLUMNS.NAME='Content' AND SYSCOLUMNS.OBJECT_ID=SYSTABLES.OBJECT_ID and SYSTABLES.NAME='AllDocStreams'");
		using SqlDataReader sqlDataReader = SourceSqlSession.ExecuteReader(command);
		if (sqlDataReader.Read())
		{
			log.DebugLog("Source DB is a content db");
			isContentDB = true;
		}
		else
		{
			log.DebugLog("Source DB is NOT a content db");
			isContentDB = false;
		}
	}

	private void TestRBSInstallation()
	{
		log.EnterMethod("TestRBSInstallation");
		if (!rbsData.IsRBSInstalled)
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("RBSNotInstalled"), longMessage: true);
		}
		SqlRemoteBlobsAssembly.LoadAssembly();
		if (!SqlRemoteBlobsAssembly.Installed)
		{
			log.ErrorLog("I cannot load the RBS assembly. RBS may not be installed!");
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("RBSNotInstalled"), longMessage: true);
		}
		else
		{
			log.DebugLog("SqlRemoteBlobs Assembly loaded...");
		}
		if (!SqlRemoteBlobContext.LoadMethods() || !SqlRemoteBlob.LoadMethods())
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotLoadRBSClasses"));
		}
		log.LeaveMethod("TestRBSInstallation");
	}

	public bool Migrateable()
	{
		SetIsContentDB();
		TestRBSInstallation();
		try
		{
			SPDataSourceMigratorUtilitiesForTasks.ShrinkDatabase(SourceSqlSessionSafe, SourceDatabaseName);
		}
		catch (SPDataSourceMigratorException ex)
		{
			log.DebugLog("Cannot shrink db. Go on without shrink : {0}", ex);
		}
		long num = 0L;
		if (isContentDB)
		{
			num += SumSizeInTable(SourceSqlSession, "[dbo].[AllDocStreams]", -1L);
			num += SumSizeInTable(SourceSqlSession, "[dbo].[AllDocVersions]", -1L);
			log.DebugLog("Total sum of size columns is {0}", num);
			num >>= 9;
		}
		log.DebugLog("Be optimistic (we'll delete {0} KB data) and see if still there is size problem. If so, stop!", num);
		TestForSizeWithRBS(SourceSqlSession, num, 0L);
		return true;
	}

	public void PreDetach(string dataBaseName)
	{
		long num = 0L;
		RBSThreshold = 65536L;
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sourceConnectionString);
		sqlConnectionStringBuilder.InitialCatalog = dataBaseName;
		SqlSession sqlSession = new SqlSession(sqlConnectionStringBuilder.ToString());
		SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sqlSession, dataBaseName, "SINGLE_USER");
		if (isContentDB)
		{
			num += SumSizeInTable(sqlSession, "[dbo].[AllDocStreams]", RBSThreshold);
			num += SumSizeInTable(sqlSession, "[dbo].[AllDocVersions]", RBSThreshold);
			num = (num >> 10) + 1;
			using SqlCommand sqlCommand = new SqlCommand("\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] VARBINARY(max);\r\n                UPDATE [DBO].[AllDocStreams] SET CONTENT=NULL;\r\n                UPDATE [DBO].[AllDocVersions] SET CONTENT=NULL;\r\n                ALTER TABLE [DBO].[AllDocStreams] ALTER COLUMN [CONTENT] IMAGE\r\n                ALTER TABLE [DBO].[AllDocVersions] ALTER COLUMN [CONTENT] IMAGE");
			sqlCommand.CommandType = CommandType.Text;
			log.DebugLog(sqlCommand);
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		try
		{
			SqlConnection.ClearAllPools();
			SPDataSourceMigratorUtilitiesForTasks.ShrinkDatabase(SourceSqlSessionSafe, dataBaseName);
		}
		catch (SPDataSourceMigratorException ex)
		{
			log.DebugLog("Cannot shrink db. Go on without shrink : {0}", ex);
		}
		try
		{
			SqlConnection.ClearAllPools();
			TestForSizeWithRBS(sqlSession, 0L, num);
		}
		catch (SPDataSourceMigratorException ex2)
		{
			log.DebugLog("Size limit did not pass with RBSOptimization:" + ex2.Message);
			log.DebugLog("Trying RBS treshhold = 0");
			RBSThreshold = 0L;
			SqlConnection.ClearAllPools();
			TestForSizeWithRBS(sqlSession, 0L, 0L);
		}
		SqlConnection.ClearAllPools();
	}

	private int CountRowsInTable(SqlSession session, string table)
	{
		int num = 0;
		string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(Id) FROM {0}", new object[1] { table });
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		log.DebugLog(sqlCommand);
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			num += sqlDataReader.GetInt32(0);
		}
		return num;
	}

	private void TestForSizeWithRBS(SqlSession session, long estimatedMaxCutKB, long estimatedExtra)
	{
		uint num = SPDataSourceMigratorUtilitiesForTasks.DatabaseSize(session, totalsize: false);
		log.DebugLog("Current size of database is {0} KB", num);
		if (isContentDB)
		{
			uint num2 = 0u;
			num2 += (uint)CountRowsInTable(session, "dbo.AllDocStreams");
			num2 += (uint)CountRowsInTable(session, "dbo.AllDocVersions");
			num += 2048;
			num += (num2 * 350 >> 10) + 1;
		}
		log.DebugLog("Estimated size of the database after migration is {0} KB", num);
		log.DebugLog("Estimated extra is {0} KB", estimatedExtra);
		log.DebugLog("Estimated max cut from now on is {0} KB", estimatedMaxCutKB);
		if (num + estimatedExtra - estimatedMaxCutKB > 3495253)
		{
			log.DebugLog("Database exceeds Sql Exp size limit " + 3495253 + " KB");
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("SQLExpSizeLimitError"));
		}
		log.DebugLog("Size test passed");
	}

	private void AddColumn(SqlSession session, string schemaName, string tableName, string columnName)
	{
		string cmdText = string.Format(CultureInfo.InvariantCulture, "ALTER TABLE {0}.{1} ADD {2} VARBINARY(64)", new object[3]
		{
			SqlSession.QuoteIdentifier(schemaName),
			SqlSession.QuoteIdentifier(tableName),
			columnName
		});
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		session.ExecuteNonQuery(sqlCommand);
	}

	private void RbsRegisterColumn(SqlSession session, string schemaName, string tableName, string columnName)
	{
		using SqlCommand sqlCommand = new SqlCommand("mssqlrbs.rbs_sp_register_column");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@table_name", SqlDbType.NVarChar, 512);
		sqlParameter.Value = tableName;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@column_name", SqlDbType.NVarChar, 512);
		sqlParameter2.Value = columnName;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@schema_name", SqlDbType.NVarChar, 512);
		sqlParameter3.Value = schemaName;
		session.ExecuteNonQuery(sqlCommand);
	}

	private void AddRbsColumn(SqlSession session, string schemaName, string tableName, string columnName)
	{
		AddColumn(session, schemaName, tableName, columnName);
		log.DebugLog("Column {0} added to table {1}", columnName, tableName);
		RbsRegisterColumn(session, schemaName, tableName, columnName);
		log.DebugLog("Column {0} in table {1} registered as a RBS column", columnName, tableName);
	}

	private void SetForTurnOnRBS()
	{
		string cmdText = "\r\n            INSERT INTO DatabaseInformation(\r\n                Name,\r\n                Value)\r\n            VALUES (\r\n                @infName,\r\n                @infValue)\r\n                ";
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add(new SqlParameter("@infName", "RBSDataSourceMigratorInformationName"));
			sqlCommand.Parameters.Add(new SqlParameter("@infValue", providerName));
			log.DebugLog(sqlCommand);
			destSqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			log.InfoLog(ex);
		}
	}

	public void PostAttach()
	{
		log.DebugLog("PostAttach started..........");
		if (!isContentDB)
		{
			log.DebugLog("Database is not a content db, hence no need for PostAttach.");
			return;
		}
		destSqlSession = new SqlSession(destConnectionString);
		EnableRBSForDatabase(destSqlSession, destConnectionString);
		AddRbsColumn(destSqlSession, "DBO", "AllDocStreams", "RbsId");
		AddRbsColumn(destSqlSession, "DBO", "AllDocVersions", "RbsId");
		log.DebugLog("{0} is buffer size to use during moving data.", 8388608);
		log.DebugLog("Moving data in AllDocStreams");
		MoveDataStreams(sourceSqlSession);
		log.DebugLog("Moving data in AllDocVersions");
		MoveDataVersions(sourceSqlSession);
		SetForTurnOnRBS();
		log.DebugLog("PostAttach finished successfully..........");
	}

	private void AddDataVersions(Guid guid, Guid guidSite, int version, SqlDataReader sourceSqlReader, int dataColumn)
	{
		byte[] buffer = new byte[8388608];
		long num = 8388608L;
		long num2 = 0L;
		using SqlConnection sqlConnection = new SqlConnection(destConnectionString);
		sqlConnection.Open();
		log.VerboseLog("BlobContext is going to be generated.");
		using SqlRemoteBlobContext sqlRemoteBlobContext = new SqlRemoteBlobContext(sqlConnection);
		log.VerboseLog("BlobContext is generated.");
		using SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.CreateNewBlob();
		while (num >= 8388608)
		{
			num = sourceSqlReader.GetBytes(dataColumn, num2, buffer, 0, 8388608);
			num2 += num;
			log.VerboseLog("{0} bytes read!", num);
			sqlRemoteBlob.Write(buffer, 0, (int)num);
		}
		log.VerboseLog("before blob commit");
		sqlRemoteBlob.Commit();
		log.VerboseLog("blob comitted. Now, I can write to rbs column");
		using TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required);
		sqlConnection.EnlistTransaction(Transaction.Current);
		string cmdText = "\r\n                                UPDATE [DBO].[AllDocVersions] \r\n                                SET RbsId=@blobId \r\n                                WHERE ID=@guid AND SiteId=@guidSite AND Version=@version\r\n                                ";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@blobId", sqlRemoteBlob.GetBlobId()));
			sqlCommand.Parameters.Add(new SqlParameter("@guid", guid));
			sqlCommand.Parameters.Add(new SqlParameter("@guidSite", guidSite));
			sqlCommand.Parameters.Add(new SqlParameter("@version", version));
			sqlCommand.ExecuteNonQuery();
		}
		transactionScope.Complete();
		log.VerboseLog("Blob ID successfully stored");
	}

	private void MoveDataVersions(SqlSession sourceSession)
	{
		Guid guid = new Guid("00000000-0000-0000-0000-000000000000");
		Guid guid2 = new Guid("00000000-0000-0000-0000-000000000000");
		int num = 0;
		bool flag = true;
		string cmdText = "\r\n                SELECT TOP 1000 [Id],[SiteId],[Version],[Content] \r\n                    FROM [DBO].[AllDocVersions] \r\n                    WHERE [SiteId]>@LastSiteId\r\n                        OR ( [SiteId]=@LastSiteId \r\n                                AND ( ([Id]>@LastId) \r\n                                    OR ( [Id]=@LastId AND [Version]>@LastVersion)\r\n                                    )\r\n                           )\r\n                    ORDER BY [SiteId],[Id],[Version]\r\n                    ";
		while (flag)
		{
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@LastId", guid);
				sqlCommand.Parameters.AddWithValue("@LastSiteId", guid2);
				sqlCommand.Parameters.AddWithValue("@LastVersion", num);
				log.DebugLog(sqlCommand);
				using SqlDataReader sqlDataReader = sourceSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess);
				flag = sqlDataReader.HasRows;
				while (sqlDataReader.Read())
				{
					guid = sqlDataReader.GetGuid(0);
					guid2 = sqlDataReader.GetGuid(1);
					num = sqlDataReader.GetInt32(2);
					log.VerboseLog("Read Id is {0} SiteId is {1} Version is {2}", guid, guid2, num);
					if (!sqlDataReader.IsDBNull(3))
					{
						AddDataVersions(guid, guid2, num, sqlDataReader, 3);
					}
					else
					{
						log.VerboseLog("NULL value in content. Will not be copied!");
					}
				}
			}
			catch (SqlException ex)
			{
				log.DebugLog("Fail to move data, with exception {0}", ex);
				throw;
			}
		}
	}

	private void AddDataStreams(Guid guid, byte level, SqlDataReader sourceSqlReader, int dataColumn)
	{
		byte[] buffer = new byte[8388608];
		long num = 8388608L;
		long num2 = 0L;
		using SqlConnection sqlConnection = new SqlConnection(destConnectionString);
		sqlConnection.Open();
		log.VerboseLog("BlobContext is going to be generated.");
		using SqlRemoteBlobContext sqlRemoteBlobContext = new SqlRemoteBlobContext(sqlConnection);
		log.VerboseLog("BlobContext is generated.");
		using SqlRemoteBlob sqlRemoteBlob = sqlRemoteBlobContext.CreateNewBlob();
		while (num >= 8388608)
		{
			num = sourceSqlReader.GetBytes(dataColumn, num2, buffer, 0, 8388608);
			num2 += num;
			log.VerboseLog("{0} bytes read!", num);
			sqlRemoteBlob.Write(buffer, 0, (int)num);
		}
		log.VerboseLog("before blob commit");
		sqlRemoteBlob.Commit();
		log.VerboseLog("blob comitted. Now, I can write to rbs column");
		using TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required);
		sqlConnection.EnlistTransaction(Transaction.Current);
		string cmdText = "\r\n                                UPDATE [DBO].[AllDocStreams] \r\n                                SET RbsId=@blobId \r\n                                WHERE Id=@guid AND Level=@level\r\n                                ";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@blobId", sqlRemoteBlob.GetBlobId()));
			sqlCommand.Parameters.Add(new SqlParameter("@guid", guid));
			sqlCommand.Parameters.Add(new SqlParameter("@level", level));
			sqlCommand.ExecuteNonQuery();
		}
		transactionScope.Complete();
		log.VerboseLog("Blob Id successfully stored");
	}

	private void MoveDataStreams(SqlSession sourceSession)
	{
		Guid guid = new Guid("00000000-0000-0000-0000-000000000000");
		byte b = 0;
		bool flag = true;
		string cmdText = "\r\n                SELECT TOP 1000 [Id],[Level],[Content] \r\n                    FROM [DBO].[AllDocStreams] \r\n                    WHERE [Id]>@LastId \r\n                        OR ( [Id]=@LastId AND [Level]>@LastLevel) \r\n                    ORDER BY [Id],[Level]\r\n                    ";
		while (flag)
		{
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@LastId", guid);
				sqlCommand.Parameters.AddWithValue("@LastLevel", b);
				log.DebugLog(sqlCommand);
				using SqlDataReader sqlDataReader = sourceSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess);
				flag = sqlDataReader.HasRows;
				while (sqlDataReader.Read())
				{
					guid = sqlDataReader.GetGuid(0);
					b = sqlDataReader.GetByte(1);
					log.VerboseLog("Read Id is {0} level is {1}", guid, b);
					if (!sqlDataReader.IsDBNull(2))
					{
						AddDataStreams(guid, b, sqlDataReader, 2);
					}
					else
					{
						log.VerboseLog("NULL value in content. Will not be copied!");
					}
				}
			}
			catch (SqlException ex)
			{
				log.DebugLog("Fail to move data, with exception {0}", ex);
				throw;
			}
		}
	}

	private string CutAsFileStreamDirBase(string candidate)
	{
		if (candidate.Length > 30)
		{
			return candidate.Substring(0, 30);
		}
		return candidate;
	}

	private void EnableRBSForDatabase(SqlSession session, string connectionString)
	{
		log.EnterMethod("EnableRBSForDatabase");
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		SPDatabaseSequence.fixDBCompatLevel(session, SPDataSourceMigratorLog.Destinations.ToSPLog);
		string cmdText = string.Format(CultureInfo.InvariantCulture, "IF (SELECT IS_MASTER_KEY_ENCRYPTED_BY_SERVER FROM SYS.DATABASES WHERE NAME=@dbname) = 0 CREATE MASTER KEY ENCRYPTION BY PASSWORD = '{0}'", new object[1] { masterpassword });
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add(new SqlParameter("@dbname", sqlConnectionStringBuilder.InitialCatalog));
			session.ExecuteNonQuery(sqlCommand);
		}
		log.DebugLog("Master key generated");
		string dataSource = sqlConnectionStringBuilder.DataSource;
		int num = dataSource.IndexOf('\\');
		if (num < 1)
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotGetMachineName"));
		}
		string text = dataSource.Substring(0, num);
		string text2 = dataSource.Substring(num + 1);
		log.DebugLog("Arguments to pass to GetWMIFilestreamLevel: machineName={0} instanceName={1}", text, text2);
		string shareName;
		uint wMIFilestreamLevel = SPDataSourceMigratorUtilitiesForTasks.GetWMIFilestreamLevel(text, text2, out shareName);
		log.DebugLog("GetWMIFilestreamLevel return value:{0} sharename={1}", wMIFilestreamLevel, shareName);
		int num2 = (int)((wMIFilestreamLevel >= 2) ? wMIFilestreamLevel : 2);
		if (string.IsNullOrEmpty(shareName))
		{
			shareName = text2;
		}
		long num3 = SPDataSourceMigratorUtilitiesForTasks.SetWMIFilestreamLevel(text, text2, Convert.ToString(num2, CultureInfo.InvariantCulture), shareName);
		log.DebugLog("SetWMIFilestreamLevel return value:{0}", num3);
		cmdText = "sp_configure";
		using (SqlCommand sqlCommand2 = new SqlCommand(cmdText))
		{
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add(new SqlParameter("@configname ", "filestream_access_level"));
			sqlCommand2.Parameters.Add(new SqlParameter("@configvalue ", 2));
			log.DebugLog(sqlCommand2);
			session.ExecuteNonQuery(sqlCommand2);
		}
		cmdText = "RECONFIGURE";
		using (SqlCommand sqlCommand3 = new SqlCommand(cmdText))
		{
			sqlCommand3.CommandType = CommandType.Text;
			log.DebugLog(sqlCommand3);
			session.ExecuteNonQuery(sqlCommand3);
		}
		if (!rbsFilestreamFolder.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			rbsFilestreamFolder += Path.DirectorySeparatorChar;
		}
		string text3 = rbsFilestreamFolder + CutAsFileStreamDirBase(sqlConnectionStringBuilder.InitialCatalog) + "FilestreamDir";
		while (new FileInfo(rbsFilestreamFolder).Exists)
		{
			Guid guid = Guid.NewGuid();
			text3 = rbsFilestreamFolder + "FilestreamDir" + CutAsFileStreamDirBase(guid.ToString("N"));
		}
		cmdText = string.Format(CultureInfo.InvariantCulture, "ALTER DATABASE {0} ADD FILEGROUP RBSFilestreamProviderFileGroup CONTAINS filestream;ALTER DATABASE {1} ADD FILE (NAME = RBSFilestreamFile, FILENAME = '{2}') TO FILEGROUP RBSFilestreamProviderFileGroup", new object[3]
		{
			SqlSession.QuoteIdentifier(sqlConnectionStringBuilder.InitialCatalog),
			SqlSession.QuoteIdentifier(sqlConnectionStringBuilder.InitialCatalog),
			text3
		});
		using (SqlCommand sqlCommand4 = new SqlCommand(cmdText))
		{
			sqlCommand4.CommandType = CommandType.Text;
			log.DebugLog(sqlCommand4);
			session.ExecuteNonQuery(sqlCommand4);
		}
		cmdText = rbsData.RBSEnableScript;
		log.DebugLog("Script file '{0}' will be run.", cmdText);
		session.ExecuteScript(cmdText);
		log.DebugLog("RBSEnableScript is Run");
		using (SqlCommand sqlCommand5 = new SqlCommand("[MSSQLRBS].[RBS_SP_ENABLE_RBS]"))
		{
			sqlCommand5.CommandType = CommandType.StoredProcedure;
			log.DebugLog(sqlCommand5);
			session.ExecuteNonQuery(sqlCommand5);
		}
		session.ExecuteScript(rbsData.RBSFileStreamProviderSetupScript);
		log.DebugLog("RBSFileStreamProviderSetupScript is Run");
		if (providerName == null)
		{
			providerName = "FileStreamProvider";
		}
		using (SqlCommand sqlCommand6 = new SqlCommand("[MSSQLRBS_FILESTREAM].[RBS_FS_SP_SETUP]"))
		{
			sqlCommand6.CommandType = CommandType.StoredProcedure;
			sqlCommand6.Parameters.Add(new SqlParameter("@filegroup_name", "DEFAULT"));
			sqlCommand6.Parameters.Add(new SqlParameter("@schema_suffix", providerName));
			log.DebugLog(sqlCommand6);
			session.ExecuteNonQuery(sqlCommand6);
		}
		using (SqlCommand sqlCommand7 = new SqlCommand("[MSSQLRBS].[RBS_SP_ADD_BLOB_STORE]"))
		{
			sqlCommand7.CommandType = CommandType.StoredProcedure;
			sqlCommand7.Parameters.Add(new SqlParameter("@blob_store_name", providerName));
			SqlParameter sqlParameter = new SqlParameter();
			sqlParameter.SqlDbType = SqlDbType.Xml;
			sqlParameter.ParameterName = "@blob_store_config";
			sqlParameter.Value = string.Format(CultureInfo.InvariantCulture, "<blob_store_config> \r\n    <common>\r\n        <blob_store_type> Filestream </blob_store_type> \r\n        <backend_blob_store_version> 1.0.0.0 </backend_blob_store_version> \r\n        <min_provider_version_supported> 1.0.0.0 </min_provider_version_supported> \r\n        <blob_store_location> Data Source={0};Initial Catalog={1};Integrated Security=True;Application Name=&quot;Remote Blob Storage FILESTREAM Provider&quot; </blob_store_location> \r\n    </common>\r\n    <core>\r\n        <config_item_list>\r\n            <config_item key = \"schema_suffix\" value = \"{2}\" />\r\n            <config_item key = \"max_size_inband_read\" value = \"262144\" />\r\n            <config_item key = \"tran_pool_size\" value = \"5\" />\r\n            <config_item key = \"tran_pool_tran_lifetime\" value = \"time 00:01:00\" />\r\n        </config_item_list>\r\n    </core> \r\n    <extended>\r\n        <config_item_list>\r\n            <config_item key = \"filegroup_name\" value = \"DEFAULT\" />\r\n            <config_item key = \"max_pool_size\" value = \"200000\" />\r\n            <config_item key = \"max_size_inband_write\" value = \"262144\" />\r\n            <config_item key = \"max_size_inline_blob\" value = \"{3}\" />\r\n            <config_item key = \"write_allocation_size\" value = \"0\" />\r\n        </config_item_list>\r\n    </extended> \r\n</blob_store_config>\r\n                ", dataSource, sqlConnectionStringBuilder.InitialCatalog, providerName, RBSThreshold);
			sqlCommand7.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter();
			sqlParameter2.SqlDbType = SqlDbType.SmallInt;
			sqlParameter2.ParameterName = "@blob_store_id";
			sqlParameter2.Direction = ParameterDirection.Output;
			sqlCommand7.Parameters.Add(sqlParameter2);
			session.ExecuteNonQuery(sqlCommand7);
		}
		SetRBSConfigValue(session, "default_blob_store_name", providerName);
		log.DebugLog("Default blob store is set");
		using (SqlCommand sqlCommand8 = new SqlCommand("update mssqlrbs_resources.rbs_internal_collections set delete_pending = 0"))
		{
			log.DebugLog(sqlCommand8);
			session.ExecuteNonQuery(sqlCommand8);
		}
		SetRBSConfigValue(session, "garbage_collection_time_window", "days 1");
		SetRBSConfigValue(session, "delete_scan_period", "days 1");
		log.DebugLog("GC retention period is changed");
		log.LeaveMethod("EnableRBSForDatabase");
	}

	private void SetRBSConfigValue(SqlSession session, string configKey, string configValue)
	{
		using (SqlCommand sqlCommand = new SqlCommand("[mssqlrbs].[rbs_sp_set_config_value]"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@config_key", configKey));
			sqlCommand.Parameters.Add(new SqlParameter("@config_value", configValue));
			log.DebugLog(sqlCommand);
			session.ExecuteNonQuery(sqlCommand);
		}
		log.DebugLog("Config value changed");
	}
}
