using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreStatistics
{
	private readonly string _databaseConnectionString = string.Empty;

	public double ServerTotalDiskMb { get; private set; }

	public double ServerFreeDiskMb { get; private set; }

	public double SignalStoreDbLogTotalMb { get; private set; }

	public double SignalStoreDbLogUsedMb { get; private set; }

	public double SignalStoreDbLogFreeMb { get; private set; }

	public double SignalStoreDbTotalMb { get; private set; }

	public double SignalStoreDbUsedMb { get; private set; }

	public double SignalStoreDbFreeMb { get; private set; }

	public double SignalCount { get; private set; }

	public double SignalStoreTotalMb { get; private set; }

	public double SignalStoreDataMb { get; private set; }

	public double SignalStoreIndexSizeMb { get; private set; }

	public double SignalStoreFreeMb { get; private set; }

	public int AvgSignalFootPrintInBytes
	{
		get
		{
			if (SignalCount > 0.0)
			{
				return (int)Math.Round((decimal)(SignalStoreDataMb / SignalCount) * 1048576m);
			}
			return 0;
		}
	}

	public string LinksStoreName { get; private set; }

	public SignalStoreStatistics(string name, double serverTotalDiskMb = 0.0, double serverFreeDiskMb = 0.0, double signalStoreDbTotalMb = 0.0, double signalStoreDbUsedMb = 0.0, double signalStoreDbFreeMb = 0.0, double signalStoreDbLogTotalMb = 0.0, double signalStoreDbLogUsedMb = 0.0, double signalStoreDbLogFreeMb = 0.0, double signalCount = 0.0, double signalStoreTotalMb = 0.0, double signalStoreDataMb = 0.0, double signalStoreIndexSizeMb = 0.0, double signalStoreFreeMb = 0.0)
	{
		LinksStoreName = name;
		ServerTotalDiskMb = serverTotalDiskMb;
		ServerFreeDiskMb = serverFreeDiskMb;
		SignalStoreDbTotalMb = signalStoreDbTotalMb;
		SignalStoreDbUsedMb = signalStoreDbUsedMb;
		SignalStoreDbFreeMb = signalStoreDbFreeMb;
		SignalStoreDbLogTotalMb = signalStoreDbLogTotalMb;
		SignalStoreDbLogUsedMb = signalStoreDbLogUsedMb;
		SignalStoreDbLogFreeMb = signalStoreDbLogFreeMb;
		SignalCount = signalCount;
		SignalStoreTotalMb = signalStoreTotalMb;
		SignalStoreDataMb = signalStoreDataMb;
		SignalStoreIndexSizeMb = signalStoreIndexSizeMb;
		SignalStoreFreeMb = signalStoreFreeMb;
	}

	public SignalStoreStatistics(ISignalStorePartition signalStoreParam, string name)
	{
		LinksStoreName = name;
		_databaseConnectionString = signalStoreParam.DatabaseConnectionString;
		Tuple<double, double> tuple = SqlServerFreeDisk();
		ServerTotalDiskMb = tuple.Item1;
		ServerFreeDiskMb = tuple.Item2;
		Tuple<double, double, double, double, double, double> tuple2 = SignalStoreDbSpaceUsed();
		SignalStoreDbTotalMb = tuple2.Item1;
		SignalStoreDbUsedMb = tuple2.Item2;
		SignalStoreDbFreeMb = tuple2.Item3;
		SignalStoreDbLogTotalMb = tuple2.Item4;
		SignalStoreDbLogUsedMb = tuple2.Item5;
		SignalStoreDbLogFreeMb = tuple2.Item6;
		Tuple<double, double, double, double, double> tuple3 = SignalStoreSpaceUsed();
		SignalCount = tuple3.Item1;
		SignalStoreTotalMb = tuple3.Item2;
		SignalStoreDataMb = tuple3.Item3;
		SignalStoreIndexSizeMb = tuple3.Item4;
		SignalStoreFreeMb = tuple3.Item5;
	}

	public void AddValues(SignalStoreStatistics other)
	{
		ServerTotalDiskMb += other.ServerTotalDiskMb;
		ServerFreeDiskMb += other.ServerFreeDiskMb;
		SignalStoreDbTotalMb += other.SignalStoreDbTotalMb;
		SignalStoreDbUsedMb += other.SignalStoreDbUsedMb;
		SignalStoreDbFreeMb += other.SignalStoreDbFreeMb;
		SignalStoreDbLogTotalMb += other.SignalStoreDbLogTotalMb;
		SignalStoreDbLogUsedMb += other.SignalStoreDbLogUsedMb;
		SignalStoreDbLogFreeMb += other.SignalStoreDbLogFreeMb;
		SignalCount += other.SignalCount;
		SignalStoreTotalMb += other.SignalStoreTotalMb;
		SignalStoreDataMb += other.SignalStoreDataMb;
		SignalStoreIndexSizeMb += other.SignalStoreIndexSizeMb;
		SignalStoreFreeMb += other.SignalStoreFreeMb;
	}

	private static double ConvertKbStringToMbDouble(string sizeInKb)
	{
		string value = sizeInKb.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries)[0];
		return Convert.ToDouble(value) / 1024.0;
	}

	private DataTable ExecuteSql(string queryString)
	{
		using SqlConnection sqlConnection = new SqlConnection(_databaseConnectionString);
		using DataTable dataTable = new DataTable();
		SqlCommand selectCommand = new SqlCommand(queryString, sqlConnection);
		sqlConnection.Open();
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
		sqlDataAdapter.Fill(dataTable);
		return dataTable;
	}

	private Tuple<double, double> SqlServerFreeDisk()
	{
		double item = 0.0;
		double item2 = 0.0;
		DataTable dataTable = ExecuteSql("SELECT   \r\n\t\t\tdatabase_id, f.file_id, volume_mount_point, total_bytes, available_bytes,  \r\n\t\t\tcast(total_bytes as decimal)/1048576 as [ServerTotalDiskMB],  \r\n\t\t\tcast(available_bytes as decimal)/1048576 as [ServerFreeDiskMB]  \r\n\t\t\tFROM sys.database_files AS f  \r\n\t\t\tCROSS APPLY sys.dm_os_volume_stats(DB_ID(f.name), f.file_id);");
		IEnumerator enumerator = dataTable.Rows.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				DataRow dataRow = (DataRow)enumerator.Current;
				item = (double)Math.Round((decimal)dataRow["ServerTotalDiskMB"], 1);
				item2 = (double)Math.Round((decimal)dataRow["ServerFreeDiskMB"], 1);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return new Tuple<double, double>(item, item2);
	}

	private Tuple<double, double, double, double, double, double> SignalStoreDbSpaceUsed()
	{
		DataTable dataTable = ExecuteSql("SELECT type_desc, SUM(TotalMB) as TotalMB, SUM(UsedMB) as UsedMB, SUM(FreeMB) as FreeMB FROM   \r\n\t\t\t(  \r\n\t\t\t\tSELECT  \r\n\t\t\t\t\ttype_desc,  \r\n\t\t\t\t\t[TotalMB] = CONVERT(DECIMAL(12, 4), ROUND(a.size / 128.000, 4)),  \r\n\t\t\t\t\t[UsedMB] = CONVERT(DECIMAL(12, 4), ROUND(fileproperty(a.NAME, 'SpaceUsed') / 128.000, 4)),  \r\n\t\t\t\t\t[FreeMB] = CONVERT(DECIMAL(12, 4), ROUND((a.size - fileproperty(a.NAME, 'SpaceUsed')) / 128.000, 4))  \r\n\t\t\t\tFROM sys.database_files a  \r\n\t\t\t) t GROUP BY type_desc;");
		double item = 0.0;
		double item2 = 0.0;
		double item3 = 0.0;
		double item4 = 0.0;
		double item5 = 0.0;
		double item6 = 0.0;
		foreach (DataRow row in dataTable.Rows)
		{
			if ((string)row["type_desc"] == "ROWS")
			{
				item = Convert.ToDouble(row["TotalMB"]);
				item2 = Convert.ToDouble(row["UsedMB"]);
				item3 = Convert.ToDouble(row["FreeMB"]);
			}
			else if ((string)row["type_desc"] == "LOG")
			{
				item4 = Convert.ToDouble(row["TotalMB"]);
				item5 = Convert.ToDouble(row["UsedMB"]);
				item6 = Convert.ToDouble(row["FreeMB"]);
			}
		}
		return new Tuple<double, double, double, double, double, double>(item, item2, item3, item4, item5, item6);
	}

	private DataTable FindSignalStoreTables()
	{
		return ExecuteSql(SignalStoreSqlScripts.SqlQueryStringGetWeekTables);
	}

	private DataTable GetSpaceUsedByTable(string tableName)
	{
		string queryString = $"EXEC sp_spaceused '{tableName}'";
		return ExecuteSql(queryString);
	}

	private Tuple<double, double, double, double, double> SignalStoreSpaceUsed()
	{
		DataTable dataTable = FindSignalStoreTables();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		foreach (DataRow row in dataTable.Rows)
		{
			string tableName = (string)row["name"];
			DataTable spaceUsedByTable = GetSpaceUsedByTable(tableName);
			foreach (DataRow row2 in spaceUsedByTable.Rows)
			{
				num += Convert.ToDouble(row2["rows"]);
				num2 += ConvertKbStringToMbDouble((string)row2["reserved"]);
				num3 += ConvertKbStringToMbDouble((string)row2["data"]);
				num4 += ConvertKbStringToMbDouble((string)row2["index_size"]);
				num5 += ConvertKbStringToMbDouble((string)row2["unused"]);
			}
		}
		return new Tuple<double, double, double, double, double>(num, num2, num3, num4, num5);
	}
}
