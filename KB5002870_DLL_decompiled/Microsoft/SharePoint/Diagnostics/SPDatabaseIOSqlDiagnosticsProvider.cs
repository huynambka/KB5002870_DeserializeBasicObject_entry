using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPDatabaseIOSqlDiagnosticsProvider : SPDiagnosticsSqlProvider
{
	internal static string s_Name = "job-diagnostics-database-io-provider";

	private static string s_tableName = "Database_IO";

	private static string s_queryText = "USE master;\r\nDECLARE @usetext nvarchar(max)\r\nDECLARE @sqltext nvarchar(max)\r\nDECLARE @name sysname\r\nDECLARE @mirroring_role tinyint\r\n\r\nCREATE TABLE #FileSizes(\r\n\tname sysname,\r\n\tdatabase_id int,\r\n\tfile_id int,\r\n\tspaceused int,\r\n\tsize int)\r\n\r\nCREATE TABLE #HelpDB(\r\n\t\t\tname sysname\r\n\t\t  , mirroring_role tinyint)\r\n\t\t\t  \r\nINSERT INTO #HelpDB  SELECT name, mirroring_role FROM sys.databases dbs --EXEC master..sp_helpDB \r\n INNER JOIN sys.database_mirroring AS dbm\r\n\tON dbs.database_id = dbm.database_id\r\n\r\nDECLARE crs CURSOR LOCAL FAST_FORWARD FOR\r\nSELECT Name, mirroring_role FROM #HelpDB\r\nOPEN crs\r\nFETCH crs INTO @name, @mirroring_role\r\nWHILE @@FETCH_STATUS = 0\r\n\tBEGIN\r\n\t\r\n\t\tSET @usetext = CASE @mirroring_role WHEN 1 THEN 'USE ' + QUOTENAME(@name) + ';' ELSE '' END \r\n\r\n\t\tSET @sqltext = '\r\n\t\tINSERT INTO #FileSizes\r\n\t\tSELECT MF.name, MF.database_id, MF.file_id, fileproperty(MF.name, ''SpaceUsed'') AS [spaceused], MF.size\r\n\t\tFROM sys.master_files as MF\r\n\t\tJOIN sys.databases DB\r\n\t\t\tON MF.database_id = DB.database_id\r\n\t\tWHERE DB.name = ' + QUOTENAME(@name,N'''');\r\n\r\n\t\tEXECUTE(@usetext + @sqltext);\r\n\r\n\t\tFETCH crs INTO @name, @mirroring_role\r\n\tEND\r\nCLOSE crs\r\nDEALLOCATE crs\r\n\r\nSELECT db_name(mf.database_id) AS databaseName, \r\n@LastExecutionTime AS [Last_Execution_Time],\r\n(SELECT create_date FROM sys.databases WHERE database_id = 2) AS Create_Date,\r\nnum_of_reads, num_of_bytes_read, num_of_writes, \r\nnum_of_bytes_written, size_on_disk_bytes, mf.physical_name,\r\ndbm.mirroring_role,\r\nfs.spaceused AS PagesUsed, fs.size AS TotalPages\r\nFROM sys.dm_io_virtual_file_stats(null,null) AS divfs\r\n INNER JOIN sys.master_files AS mf\r\n\t ON mf.database_id = divfs.database_id\r\n\tAND mf.file_id = divfs.file_id\r\n INNER JOIN sys.database_mirroring AS dbm\r\n\tON divfs.database_id = dbm.database_id\r\n INNER JOIN #FileSizes fs\r\n\tON mf.database_id = fs.database_id\r\n\tAND mf.file_id = fs.file_id\r\n ORDER BY num_of_writes DESC;\r\n\r\nDROP TABLE #HelpDB\r\nDROP TABLE #FileSizes;";

	public override string Description => SPResource.GetString("SPDatabaseIODiagnosticProviderDescription");

	public override string DisplayName => SPResource.GetString("SPDatabaseIODiagnosticProviderTitle");

	public override string TableName => s_tableName;

	protected override string Query => s_queryText;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("databaseName", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Last_Execution_Time", SqlDbType.DateTime));
			list.Add(new SPColumnDefinition("Create_Date", SqlDbType.DateTime));
			list.Add(new SPColumnDefinition("num_of_reads", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("num_of_bytes_read", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("num_of_writes", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("num_of_bytes_written", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("size_on_disk_bytes", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("physical_name", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("mirroring_role", SqlDbType.TinyInt));
			list.Add(new SPColumnDefinition("PagesUsed", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("TotalPages", SqlDbType.BigInt));
			return list;
		}
	}

	public SPDatabaseIOSqlDiagnosticsProvider()
	{
	}

	public SPDatabaseIOSqlDiagnosticsProvider(SPService service)
		: base(SPResource.GetString("SPDatabaseIODiagnosticProviderDescription"), s_Name, "every 2 minutes", service)
	{
		base.Title = SPResource.GetString("SPDatabaseIODiagnosticProviderTitle");
	}

	public SPDatabaseIOSqlDiagnosticsProvider(string displayTitle, string name, string schedule, SPService service)
		: base(displayTitle, name, schedule, service)
	{
		base.Title = SPResource.GetString("SPDatabaseIODiagnosticProviderTitle");
	}

	protected override void OnPreCreate()
	{
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.GetValue<bool>("Enabledatabaseioprovider"))
			{
				base.IsDisabled = false;
			}
		}
	}
}
