using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPBulkUsageDBProcessor : IDisposable
{
	internal class BulkUsageStat
	{
		internal object _ConfigCacheLock = new object();

		internal string TypeName { get; set; }

		internal short RetentionPeriod { get; set; }

		internal long MaxBytes { get; set; }

		internal DateTime ConfigCacheExpirationTimeUtc { get; set; }

		internal DateTime PartitionSizeCacheExpirationTimeUtc { get; set; }

		internal long LastPartitionSize { get; set; }

		internal BulkUsageStat(string typeName)
		{
			TypeName = typeName;
			ConfigCacheExpirationTimeUtc = DateTime.MinValue;
			PartitionSizeCacheExpirationTimeUtc = DateTime.MinValue;
		}
	}

	private const string RetentionConfigName = "Retention Period - ";

	private const string MaxBytesConfigName = "Max Total Bytes - ";

	private const double MAXCONFIGCACHEMINUTESDEFAULT = 15.0;

	private const double MAXPARTITIONSIZECACHEMINUTESDEFAULT = 60.0;

	private static DateTimeOffset startTime = new DateTimeOffset(2007, 11, 1, 0, 0, 0, new TimeSpan(0L));

	private Dictionary<short, DataTable> m_CacheDataTables;

	private DataTable m_CurrentWrittenDataTable;

	private short m_CurrentWrittenPartitionId = -1;

	private SqlSession m_SqlSession;

	private static readonly Guid AsyncReceiverExecutionKillSwitch = new Guid("B7CA6E14-DF89-4589-B85F-D363A982D54D");

	private short m_RetentionPeriod;

	private long m_MaxBytes;

	protected static ConcurrentDictionary<string, BulkUsageStat> BulkUsageStats = new ConcurrentDictionary<string, BulkUsageStat>();

	private static string UsageBulkProcessConfigCacheRefresh = "UsageBulkProcessConfigCacheRefresh";

	private static string UsageBulkProcessParititionSizeCacheRefresh = "UsageBulkProcessParititionSizeCacheRefresh";

	private static double m_MaxConfigCacheMinutes = -1.0;

	private static double m_MaxPartitionSizeCacheMinutes = -1.0;

	protected string TypeName { get; set; }

	protected short RetentionPeriod
	{
		get
		{
			if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				EnsureConfigurationCache(TypeName);
				return BulkUsageStats[TypeName].RetentionPeriod;
			}
			return m_RetentionPeriod;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				BulkUsageStats[TypeName].RetentionPeriod = value;
			}
			else
			{
				m_RetentionPeriod = value;
			}
		}
	}

	protected long MaxBytes
	{
		get
		{
			if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				EnsureConfigurationCache(TypeName);
				return BulkUsageStats[TypeName].MaxBytes;
			}
			return m_MaxBytes;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				BulkUsageStats[TypeName].MaxBytes = value;
			}
			else
			{
				m_MaxBytes = value;
			}
		}
	}

	protected double MaxConfigCacheMinutes
	{
		get
		{
			if (m_MaxConfigCacheMinutes == -1.0)
			{
				m_MaxConfigCacheMinutes = 15.0;
				try
				{
					if (SPUsageService.Local.Properties.ContainsKey(UsageBulkProcessConfigCacheRefresh))
					{
						return Convert.ToDouble(SPUsageService.Local.Properties[UsageBulkProcessConfigCacheRefresh]);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18986049u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "{0} Failed getting Config Cache Refresh value from Farm Properties : {1}", TypeName, ex.Message);
				}
			}
			return m_MaxConfigCacheMinutes;
		}
	}

	protected double MaxPartitionSizeCacheMinutes
	{
		get
		{
			if (m_MaxPartitionSizeCacheMinutes == -1.0)
			{
				m_MaxPartitionSizeCacheMinutes = 60.0;
				try
				{
					if (SPUsageService.Local.Properties.ContainsKey(UsageBulkProcessParititionSizeCacheRefresh))
					{
						m_MaxPartitionSizeCacheMinutes = Convert.ToDouble(SPUsageService.Local.Properties[UsageBulkProcessParititionSizeCacheRefresh]);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18986050u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "{0} Failed getting PartitionSize Refresh value from Farm Properties : {1}", TypeName, ex.Message);
				}
			}
			return m_MaxPartitionSizeCacheMinutes;
		}
	}

	internal SqlSession SqlSession => m_SqlSession;

	internal static DateTime StartTimeInUtc => startTime.UtcDateTime;

	internal SPBulkUsageDBProcessor(string typeName, SqlSession sqlSession)
	{
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		if (sqlSession == null)
		{
			throw new ArgumentException("sqlSession");
		}
		m_SqlSession = sqlSession;
		TypeName = typeName;
		if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
		{
			if (!BulkUsageStats.ContainsKey(typeName))
			{
				BulkUsageStats[typeName] = new BulkUsageStat(typeName);
			}
		}
		else
		{
			RetentionPeriod = GetRetentionPeriods();
			MaxBytes = ((RetentionPeriod == 0) ? 0 : (GetMaxBytes() / RetentionPeriod));
		}
		m_CacheDataTables = new Dictionary<short, DataTable>();
	}

	private void EnsureConfigurationCache(string typeName)
	{
		try
		{
			if (!(DateTime.UtcNow > BulkUsageStats[typeName].ConfigCacheExpirationTimeUtc))
			{
				return;
			}
			using (new SPLoggingLockTag(18986051u, BulkUsageStats[typeName]._ConfigCacheLock))
			{
				if (DateTime.UtcNow > BulkUsageStats[typeName].ConfigCacheExpirationTimeUtc)
				{
					ULS.SendTraceTag(18986052u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Getting Config Cache Time exceeded; getting new values for {0}", TypeName);
					DateTime configCacheExpirationTimeUtc = DateTime.UtcNow.AddMinutes(MaxConfigCacheMinutes);
					BulkUsageStats[typeName].RetentionPeriod = GetRetentionPeriods();
					BulkUsageStats[typeName].MaxBytes = ((BulkUsageStats[typeName].RetentionPeriod == 0) ? 0 : (GetMaxBytes() / BulkUsageStats[typeName].RetentionPeriod));
					BulkUsageStats[typeName].ConfigCacheExpirationTimeUtc = configCacheExpirationTimeUtc;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18986053u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get RetentionPeriod and MaxBytes for {0} : {1}", typeName, ex.Message);
		}
	}

	private void AddCacheTable(short partitionId, IList<SPColumnDefinition> columns)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("PartitionId", typeof(short));
		dataTable.Columns.Add(new DataColumn("LogTime", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("MachineName", typeof(string)));
		for (int i = 0; i < columns.Count; i++)
		{
			dataTable.Columns.Add(new DataColumn(columns[i].Name, SqlDbTypeToCLRType(columns[i].Type)));
		}
		dataTable.Columns.Add(new DataColumn("RowCreatedTime", typeof(DateTime)));
		m_CacheDataTables.Add(partitionId, dataTable);
	}

	public short GetPartitionId(DateTime time)
	{
		return (short)(new TimeSpan(time.Ticks - startTime.Ticks).Days % 32);
	}

	public long GetPartitionSize(short partitionId)
	{
		long num = 0L;
		if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
		{
			if (DateTime.UtcNow < BulkUsageStats[TypeName].PartitionSizeCacheExpirationTimeUtc)
			{
				return BulkUsageStats[TypeName].LastPartitionSize;
			}
			ULS.SendTraceTag(18986054u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Partition Time exceeded; getting new values for {0}", TypeName);
		}
		string text = string.Format(CultureInfo.InvariantCulture, "dbo.{0}_Partition{1}", new object[2] { TypeName, partitionId });
		using (SqlCommand sqlCommand = new SqlCommand("SELECT dbo.fn_GetPartitionSize(@PartitionName)"))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionName", SqlDbType.NVarChar, 128)).Value = text;
			using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				num = sqlDataReader.GetInt64(0);
			}
			else
			{
				ULS.SendTraceTag(1802057526u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Failed to get parition size for table {0}", text);
			}
		}
		if (!SPKillSwitch.IsActivated(AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
		{
			BulkUsageStats[TypeName].PartitionSizeCacheExpirationTimeUtc = DateTime.UtcNow.AddMinutes(MaxPartitionSizeCacheMinutes);
			BulkUsageStats[TypeName].LastPartitionSize = num;
		}
		return num;
	}

	public void WriteToCache(DateTime logTime, IList<SPColumnDefinition> columns, string machineName, params object[] rows)
	{
		short partitionId = GetPartitionId(logTime);
		if (partitionId != m_CurrentWrittenPartitionId)
		{
			if (!m_CacheDataTables.ContainsKey(partitionId))
			{
				AddCacheTable(partitionId, columns);
			}
			m_CurrentWrittenDataTable = m_CacheDataTables[partitionId];
		}
		DataRow dataRow = m_CurrentWrittenDataTable.NewRow();
		try
		{
			dataRow[0] = partitionId;
			dataRow[1] = logTime;
			dataRow[2] = machineName;
			for (int i = 0; i < columns.Count; i++)
			{
				dataRow[columns[i].Name] = rows[i];
			}
			m_CurrentWrittenDataTable.Rows.Add(dataRow);
		}
		catch
		{
			throw;
		}
	}

	public bool HasExceededMaxBytes(short partitionId)
	{
		if (MaxBytes == long.MaxValue)
		{
			return false;
		}
		long partitionSize = GetPartitionSize(partitionId);
		string text = string.Format(CultureInfo.InvariantCulture, "{0}_Partition{1}", new object[2] { TypeName, partitionId });
		if (partitionSize >= MaxBytes)
		{
			string text2 = "Table {0} has {1} bytes that has exceeded the max bytes {2}";
			ULS.SendTraceTag(1802057527u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, text2, text, partitionSize, MaxBytes);
			ULS.SendMappedEventTag(1599301u, ULSEvent.eventWSS_UsageTableExceededMaxBytes, string.Format(CultureInfo.InvariantCulture, text2, new object[3] { text, partitionSize, MaxBytes }));
			return true;
		}
		return false;
	}

	public void RollOverTable(DateTime utcLogTime)
	{
		using SqlCommand sqlCommand = new SqlCommand("prc_LogAndRollOverPartition");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandTimeout = (int)TimeSpan.FromMinutes(30.0).TotalSeconds;
		sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = TypeName;
		sqlCommand.Parameters.Add(new SqlParameter("@UTCDate", SqlDbType.DateTime)).Value = utcLogTime;
		SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public void SubmitCacheDataToDatabase()
	{
		foreach (KeyValuePair<short, DataTable> cacheDataTable in m_CacheDataTables)
		{
			try
			{
				if (cacheDataTable.Value.Rows.Count == 0)
				{
					return;
				}
				if (HasExceededMaxBytes(cacheDataTable.Key))
				{
					continue;
				}
				SqlBulkCopyColumnMapping[] array = new SqlBulkCopyColumnMapping[cacheDataTable.Value.Columns.Count];
				for (int i = 0; i < cacheDataTable.Value.Columns.Count; i++)
				{
					array[i] = new SqlBulkCopyColumnMapping(cacheDataTable.Value.Columns[i].ColumnName, cacheDataTable.Value.Columns[i].ColumnName);
				}
				DateTime utcNow = DateTime.UtcNow;
				foreach (DataRow row in cacheDataTable.Value.Rows)
				{
					row["RowCreatedTime"] = utcNow;
				}
				SqlBulkCopyOptions sqlBulkCopyOptions = SqlBulkCopyOptions.KeepIdentity;
				if (SPUsageManager.Local.TableLockBulkImportEnabled)
				{
					sqlBulkCopyOptions |= SqlBulkCopyOptions.TableLock;
				}
				m_SqlSession.ExecuteBulkCopy(cacheDataTable.Value, string.Format(CultureInfo.InvariantCulture, "dbo.{0}_partition{1}", new object[2] { TypeName, cacheDataTable.Key }), array, sqlBulkCopyOptions);
			}
			finally
			{
				cacheDataTable.Value.Clear();
				cacheDataTable.Value.Dispose();
			}
		}
		m_CacheDataTables.Clear();
	}

	private long GetMaxBytes()
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT dbo.fn_GetConfigValue(@ConfigName)"))
		{
			string value = "Max Total Bytes - " + TypeName;
			sqlCommand.Parameters.Add(new SqlParameter("@ConfigName", SqlDbType.NVarChar, 255)).Value = value;
			using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				return long.Parse(sqlDataReader.GetString(0), CultureInfo.InvariantCulture);
			}
		}
		return 0L;
	}

	private short GetRetentionPeriods()
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT dbo.fn_GetConfigValue(@ConfigName)"))
		{
			sqlCommand.CommandType = CommandType.Text;
			string value = "Retention Period - " + TypeName;
			sqlCommand.Parameters.Add(new SqlParameter("@ConfigName", SqlDbType.NVarChar, 255)).Value = value;
			using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				return short.Parse(sqlDataReader.GetString(0), CultureInfo.InvariantCulture);
			}
		}
		return 0;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<short, DataTable> cacheDataTable in m_CacheDataTables)
		{
			cacheDataTable.Value.Clear();
			cacheDataTable.Value.Dispose();
		}
	}

	public static Type SqlDbTypeToCLRType(SqlDbType dbType)
	{
		switch (dbType)
		{
		case SqlDbType.BigInt:
			return typeof(long);
		case SqlDbType.Binary:
		case SqlDbType.Image:
		case SqlDbType.Timestamp:
		case SqlDbType.VarBinary:
			return typeof(byte[]);
		case SqlDbType.Bit:
			return typeof(bool);
		case SqlDbType.Char:
		case SqlDbType.NChar:
		case SqlDbType.NText:
		case SqlDbType.NVarChar:
		case SqlDbType.Text:
		case SqlDbType.VarChar:
			return typeof(string);
		case SqlDbType.DateTime:
		case SqlDbType.SmallDateTime:
		case SqlDbType.Date:
		case SqlDbType.DateTime2:
			return typeof(DateTime);
		case SqlDbType.DateTimeOffset:
			return typeof(DateTimeOffset);
		case SqlDbType.Decimal:
		case SqlDbType.Money:
		case SqlDbType.SmallMoney:
			return typeof(decimal);
		case SqlDbType.Float:
			return typeof(double);
		case SqlDbType.Int:
			return typeof(int);
		case SqlDbType.Real:
			return typeof(float);
		case SqlDbType.SmallInt:
			return typeof(short);
		case SqlDbType.Time:
			return typeof(TimeSpan);
		case SqlDbType.TinyInt:
			return typeof(byte);
		case SqlDbType.UniqueIdentifier:
			return typeof(Guid);
		case SqlDbType.Variant:
			return typeof(object);
		default:
			return typeof(object);
		}
	}
}
