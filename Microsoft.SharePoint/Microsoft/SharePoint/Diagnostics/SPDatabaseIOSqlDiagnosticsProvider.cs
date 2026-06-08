using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D8 RID: 6616
	internal class SPDatabaseIOSqlDiagnosticsProvider : SPDiagnosticsSqlProvider
	{
		// Token: 0x06010AC0 RID: 68288 RVA: 0x00665370 File Offset: 0x00663570
		public SPDatabaseIOSqlDiagnosticsProvider()
		{
		}

		// Token: 0x06010AC1 RID: 68289 RVA: 0x00665378 File Offset: 0x00663578
		public SPDatabaseIOSqlDiagnosticsProvider(SPService service)
			: base(SPResource.GetString("SPDatabaseIODiagnosticProviderDescription", new object[0]), SPDatabaseIOSqlDiagnosticsProvider.s_Name, "every 2 minutes", service)
		{
			base.Title = SPResource.GetString("SPDatabaseIODiagnosticProviderTitle", new object[0]);
		}

		// Token: 0x06010AC2 RID: 68290 RVA: 0x006653B1 File Offset: 0x006635B1
		public SPDatabaseIOSqlDiagnosticsProvider(string displayTitle, string name, string schedule, SPService service)
			: base(displayTitle, name, schedule, service)
		{
			base.Title = SPResource.GetString("SPDatabaseIODiagnosticProviderTitle", new object[0]);
		}

		// Token: 0x170052B5 RID: 21173
		// (get) Token: 0x06010AC3 RID: 68291 RVA: 0x006653D4 File Offset: 0x006635D4
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDatabaseIODiagnosticProviderDescription", new object[0]);
			}
		}

		// Token: 0x170052B6 RID: 21174
		// (get) Token: 0x06010AC4 RID: 68292 RVA: 0x006653E6 File Offset: 0x006635E6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPDatabaseIODiagnosticProviderTitle", new object[0]);
			}
		}

		// Token: 0x170052B7 RID: 21175
		// (get) Token: 0x06010AC5 RID: 68293 RVA: 0x006653F8 File Offset: 0x006635F8
		public override string TableName
		{
			get
			{
				return SPDatabaseIOSqlDiagnosticsProvider.s_tableName;
			}
		}

		// Token: 0x170052B8 RID: 21176
		// (get) Token: 0x06010AC6 RID: 68294 RVA: 0x006653FF File Offset: 0x006635FF
		protected override string Query
		{
			get
			{
				return SPDatabaseIOSqlDiagnosticsProvider.s_queryText;
			}
		}

		// Token: 0x170052B9 RID: 21177
		// (get) Token: 0x06010AC7 RID: 68295 RVA: 0x00665408 File Offset: 0x00663608
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("databaseName", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Last_Execution_Time", SqlDbType.DateTime),
					new SPColumnDefinition("Create_Date", SqlDbType.DateTime),
					new SPColumnDefinition("num_of_reads", SqlDbType.BigInt),
					new SPColumnDefinition("num_of_bytes_read", SqlDbType.BigInt),
					new SPColumnDefinition("num_of_writes", SqlDbType.BigInt),
					new SPColumnDefinition("num_of_bytes_written", SqlDbType.BigInt),
					new SPColumnDefinition("size_on_disk_bytes", SqlDbType.BigInt),
					new SPColumnDefinition("physical_name", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("mirroring_role", SqlDbType.TinyInt),
					new SPColumnDefinition("PagesUsed", SqlDbType.BigInt),
					new SPColumnDefinition("TotalPages", SqlDbType.BigInt)
				};
			}
		}

		// Token: 0x06010AC8 RID: 68296 RVA: 0x006654F0 File Offset: 0x006636F0
		protected override void OnPreCreate()
		{
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("Enabledatabaseioprovider");
				if (value)
				{
					base.IsDisabled = false;
				}
			}
		}

		// Token: 0x0400AA8A RID: 43658
		internal static string s_Name = "job-diagnostics-database-io-provider";

		// Token: 0x0400AA8B RID: 43659
		private static string s_tableName = "Database_IO";

		// Token: 0x0400AA8C RID: 43660
		private static string s_queryText = "USE master;\r\nDECLARE @usetext nvarchar(max)\r\nDECLARE @sqltext nvarchar(max)\r\nDECLARE @name sysname\r\nDECLARE @mirroring_role tinyint\r\n\r\nCREATE TABLE #FileSizes(\r\n\tname sysname,\r\n\tdatabase_id int,\r\n\tfile_id int,\r\n\tspaceused int,\r\n\tsize int)\r\n\r\nCREATE TABLE #HelpDB(\r\n\t\t\tname sysname\r\n\t\t  , mirroring_role tinyint)\r\n\t\t\t  \r\nINSERT INTO #HelpDB  SELECT name, mirroring_role FROM sys.databases dbs --EXEC master..sp_helpDB \r\n INNER JOIN sys.database_mirroring AS dbm\r\n\tON dbs.database_id = dbm.database_id\r\n\r\nDECLARE crs CURSOR LOCAL FAST_FORWARD FOR\r\nSELECT Name, mirroring_role FROM #HelpDB\r\nOPEN crs\r\nFETCH crs INTO @name, @mirroring_role\r\nWHILE @@FETCH_STATUS = 0\r\n\tBEGIN\r\n\t\r\n\t\tSET @usetext = CASE @mirroring_role WHEN 1 THEN 'USE ' + QUOTENAME(@name) + ';' ELSE '' END \r\n\r\n\t\tSET @sqltext = '\r\n\t\tINSERT INTO #FileSizes\r\n\t\tSELECT MF.name, MF.database_id, MF.file_id, fileproperty(MF.name, ''SpaceUsed'') AS [spaceused], MF.size\r\n\t\tFROM sys.master_files as MF\r\n\t\tJOIN sys.databases DB\r\n\t\t\tON MF.database_id = DB.database_id\r\n\t\tWHERE DB.name = ' + QUOTENAME(@name,N'''');\r\n\r\n\t\tEXECUTE(@usetext + @sqltext);\r\n\r\n\t\tFETCH crs INTO @name, @mirroring_role\r\n\tEND\r\nCLOSE crs\r\nDEALLOCATE crs\r\n\r\nSELECT db_name(mf.database_id) AS databaseName, \r\n@LastExecutionTime AS [Last_Execution_Time],\r\n(SELECT create_date FROM sys.databases WHERE database_id = 2) AS Create_Date,\r\nnum_of_reads, num_of_bytes_read, num_of_writes, \r\nnum_of_bytes_written, size_on_disk_bytes, mf.physical_name,\r\ndbm.mirroring_role,\r\nfs.spaceused AS PagesUsed, fs.size AS TotalPages\r\nFROM sys.dm_io_virtual_file_stats(null,null) AS divfs\r\n INNER JOIN sys.master_files AS mf\r\n\t ON mf.database_id = divfs.database_id\r\n\tAND mf.file_id = divfs.file_id\r\n INNER JOIN sys.database_mirroring AS dbm\r\n\tON divfs.database_id = dbm.database_id\r\n INNER JOIN #FileSizes fs\r\n\tON mf.database_id = fs.database_id\r\n\tAND mf.file_id = fs.file_id\r\n ORDER BY num_of_writes DESC;\r\n\r\nDROP TABLE #HelpDB\r\nDROP TABLE #FileSizes;";
	}
}
