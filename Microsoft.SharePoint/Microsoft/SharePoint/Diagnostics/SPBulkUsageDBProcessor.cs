using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02000C08 RID: 3080
	internal class SPBulkUsageDBProcessor : IDisposable
	{
		// Token: 0x17002771 RID: 10097
		// (get) Token: 0x060084A7 RID: 33959 RVA: 0x003B3068 File Offset: 0x003B1268
		// (set) Token: 0x060084A8 RID: 33960 RVA: 0x003B3070 File Offset: 0x003B1270
		protected string TypeName { get; set; }

		// Token: 0x17002772 RID: 10098
		// (get) Token: 0x060084A9 RID: 33961 RVA: 0x003B3079 File Offset: 0x003B1279
		// (set) Token: 0x060084AA RID: 33962 RVA: 0x003B30B9 File Offset: 0x003B12B9
		protected short RetentionPeriod
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
				{
					this.EnsureConfigurationCache(this.TypeName);
					return SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].RetentionPeriod;
				}
				return this.m_RetentionPeriod;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
				{
					SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].RetentionPeriod = value;
					return;
				}
				this.m_RetentionPeriod = value;
			}
		}

		// Token: 0x17002773 RID: 10099
		// (get) Token: 0x060084AB RID: 33963 RVA: 0x003B30EF File Offset: 0x003B12EF
		// (set) Token: 0x060084AC RID: 33964 RVA: 0x003B312F File Offset: 0x003B132F
		protected long MaxBytes
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
				{
					this.EnsureConfigurationCache(this.TypeName);
					return SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].MaxBytes;
				}
				return this.m_MaxBytes;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
				{
					SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].MaxBytes = value;
					return;
				}
				this.m_MaxBytes = value;
			}
		}

		// Token: 0x17002774 RID: 10100
		// (get) Token: 0x060084AD RID: 33965 RVA: 0x003B3168 File Offset: 0x003B1368
		protected double MaxConfigCacheMinutes
		{
			get
			{
				if (SPBulkUsageDBProcessor.m_MaxConfigCacheMinutes == -1.0)
				{
					SPBulkUsageDBProcessor.m_MaxConfigCacheMinutes = 15.0;
					try
					{
						if (SPUsageService.Local.Properties.ContainsKey(SPBulkUsageDBProcessor.UsageBulkProcessConfigCacheRefresh))
						{
							return Convert.ToDouble(SPUsageService.Local.Properties[SPBulkUsageDBProcessor.UsageBulkProcessConfigCacheRefresh]);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(18986049U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "{0} Failed getting Config Cache Refresh value from Farm Properties : {1}", new object[] { this.TypeName, ex.Message });
					}
				}
				return SPBulkUsageDBProcessor.m_MaxConfigCacheMinutes;
			}
		}

		// Token: 0x17002775 RID: 10101
		// (get) Token: 0x060084AE RID: 33966 RVA: 0x003B3214 File Offset: 0x003B1414
		protected double MaxPartitionSizeCacheMinutes
		{
			get
			{
				if (SPBulkUsageDBProcessor.m_MaxPartitionSizeCacheMinutes == -1.0)
				{
					SPBulkUsageDBProcessor.m_MaxPartitionSizeCacheMinutes = 60.0;
					try
					{
						if (SPUsageService.Local.Properties.ContainsKey(SPBulkUsageDBProcessor.UsageBulkProcessParititionSizeCacheRefresh))
						{
							SPBulkUsageDBProcessor.m_MaxPartitionSizeCacheMinutes = Convert.ToDouble(SPUsageService.Local.Properties[SPBulkUsageDBProcessor.UsageBulkProcessParititionSizeCacheRefresh]);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(18986050U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "{0} Failed getting PartitionSize Refresh value from Farm Properties : {1}", new object[] { this.TypeName, ex.Message });
					}
				}
				return SPBulkUsageDBProcessor.m_MaxPartitionSizeCacheMinutes;
			}
		}

		// Token: 0x17002776 RID: 10102
		// (get) Token: 0x060084AF RID: 33967 RVA: 0x003B32C0 File Offset: 0x003B14C0
		internal SqlSession SqlSession
		{
			get
			{
				return this.m_SqlSession;
			}
		}

		// Token: 0x17002777 RID: 10103
		// (get) Token: 0x060084B0 RID: 33968 RVA: 0x003B32C8 File Offset: 0x003B14C8
		internal static DateTime StartTimeInUtc
		{
			get
			{
				return SPBulkUsageDBProcessor.startTime.UtcDateTime;
			}
		}

		// Token: 0x060084B1 RID: 33969 RVA: 0x003B32D4 File Offset: 0x003B14D4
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
			this.m_SqlSession = sqlSession;
			this.TypeName = typeName;
			if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				if (!SPBulkUsageDBProcessor.BulkUsageStats.ContainsKey(typeName))
				{
					SPBulkUsageDBProcessor.BulkUsageStats[typeName] = new SPBulkUsageDBProcessor.BulkUsageStat(typeName);
				}
			}
			else
			{
				this.RetentionPeriod = this.GetRetentionPeriods();
				this.MaxBytes = ((this.RetentionPeriod == 0) ? 0L : (this.GetMaxBytes() / (long)this.RetentionPeriod));
			}
			this.m_CacheDataTables = new Dictionary<short, DataTable>();
		}

		// Token: 0x060084B2 RID: 33970 RVA: 0x003B3388 File Offset: 0x003B1588
		private void EnsureConfigurationCache(string typeName)
		{
			try
			{
				if (DateTime.UtcNow > SPBulkUsageDBProcessor.BulkUsageStats[typeName].ConfigCacheExpirationTimeUtc)
				{
					using (new SPLoggingLockTag(18986051U, SPBulkUsageDBProcessor.BulkUsageStats[typeName]._ConfigCacheLock))
					{
						if (DateTime.UtcNow > SPBulkUsageDBProcessor.BulkUsageStats[typeName].ConfigCacheExpirationTimeUtc)
						{
							ULS.SendTraceTag(18986052U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Getting Config Cache Time exceeded; getting new values for {0}", new object[] { this.TypeName });
							DateTime dateTime = DateTime.UtcNow.AddMinutes(this.MaxConfigCacheMinutes);
							SPBulkUsageDBProcessor.BulkUsageStats[typeName].RetentionPeriod = this.GetRetentionPeriods();
							SPBulkUsageDBProcessor.BulkUsageStats[typeName].MaxBytes = ((SPBulkUsageDBProcessor.BulkUsageStats[typeName].RetentionPeriod == 0) ? 0L : (this.GetMaxBytes() / (long)SPBulkUsageDBProcessor.BulkUsageStats[typeName].RetentionPeriod));
							SPBulkUsageDBProcessor.BulkUsageStats[typeName].ConfigCacheExpirationTimeUtc = dateTime;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18986053U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed to get RetentionPeriod and MaxBytes for {0} : {1}", new object[] { typeName, ex.Message });
			}
		}

		// Token: 0x060084B3 RID: 33971 RVA: 0x003B3504 File Offset: 0x003B1704
		private void AddCacheTable(short partitionId, IList<SPColumnDefinition> columns)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("PartitionId", typeof(short));
			dataTable.Columns.Add(new DataColumn("LogTime", typeof(DateTime)));
			dataTable.Columns.Add(new DataColumn("MachineName", typeof(string)));
			for (int i = 0; i < columns.Count; i++)
			{
				dataTable.Columns.Add(new DataColumn(columns[i].Name, SPBulkUsageDBProcessor.SqlDbTypeToCLRType(columns[i].Type)));
			}
			dataTable.Columns.Add(new DataColumn("RowCreatedTime", typeof(DateTime)));
			this.m_CacheDataTables.Add(partitionId, dataTable);
		}

		// Token: 0x060084B4 RID: 33972 RVA: 0x003B35EC File Offset: 0x003B17EC
		public short GetPartitionId(DateTime time)
		{
			TimeSpan timeSpan = new TimeSpan(time.Ticks - SPBulkUsageDBProcessor.startTime.Ticks);
			return (short)(timeSpan.Days % 32);
		}

		// Token: 0x060084B5 RID: 33973 RVA: 0x003B3620 File Offset: 0x003B1820
		public long GetPartitionSize(short partitionId)
		{
			long num = 0L;
			if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				if (DateTime.UtcNow < SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].PartitionSizeCacheExpirationTimeUtc)
				{
					return SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].LastPartitionSize;
				}
				ULS.SendTraceTag(18986054U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Partition Time exceeded; getting new values for {0}", new object[] { this.TypeName });
			}
			string text = string.Format(CultureInfo.InvariantCulture, "dbo.{0}_Partition{1}", new object[] { this.TypeName, partitionId });
			using (SqlCommand sqlCommand = new SqlCommand("SELECT dbo.fn_GetPartitionSize(@PartitionName)"))
			{
				sqlCommand.Parameters.Add(new SqlParameter("@PartitionName", SqlDbType.NVarChar, 128)).Value = text;
				using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt64(0);
					}
					else
					{
						ULS.SendTraceTag(1802057526U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Failed to get parition size for table {0}", new object[] { text });
					}
				}
			}
			if (!SPKillSwitch.IsActivated(SPBulkUsageDBProcessor.AsyncReceiverExecutionKillSwitch, "5/20/2016", "MI6_UsageBulkProcessor"))
			{
				SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].PartitionSizeCacheExpirationTimeUtc = DateTime.UtcNow.AddMinutes(this.MaxPartitionSizeCacheMinutes);
				SPBulkUsageDBProcessor.BulkUsageStats[this.TypeName].LastPartitionSize = num;
			}
			return num;
		}

		// Token: 0x060084B6 RID: 33974 RVA: 0x003B37D0 File Offset: 0x003B19D0
		public void WriteToCache(DateTime logTime, IList<SPColumnDefinition> columns, string machineName, params object[] rows)
		{
			short partitionId = this.GetPartitionId(logTime);
			if (partitionId != this.m_CurrentWrittenPartitionId)
			{
				if (!this.m_CacheDataTables.ContainsKey(partitionId))
				{
					this.AddCacheTable(partitionId, columns);
				}
				this.m_CurrentWrittenDataTable = this.m_CacheDataTables[partitionId];
			}
			DataRow dataRow = this.m_CurrentWrittenDataTable.NewRow();
			try
			{
				dataRow[0] = partitionId;
				dataRow[1] = logTime;
				dataRow[2] = machineName;
				for (int i = 0; i < columns.Count; i++)
				{
					dataRow[columns[i].Name] = rows[i];
				}
				this.m_CurrentWrittenDataTable.Rows.Add(dataRow);
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x060084B7 RID: 33975 RVA: 0x003B3894 File Offset: 0x003B1A94
		public bool HasExceededMaxBytes(short partitionId)
		{
			if (this.MaxBytes == 9223372036854775807L)
			{
				return false;
			}
			long partitionSize = this.GetPartitionSize(partitionId);
			string text = string.Format(CultureInfo.InvariantCulture, "{0}_Partition{1}", new object[] { this.TypeName, partitionId });
			if (partitionSize >= this.MaxBytes)
			{
				string text2 = "Table {0} has {1} bytes that has exceeded the max bytes {2}";
				ULS.SendTraceTag(1802057527U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, text2, new object[] { text, partitionSize, this.MaxBytes });
				ULS.SendMappedEventTag(1599301U, ULSEvent.eventWSS_UsageTableExceededMaxBytes, new object[] { string.Format(CultureInfo.InvariantCulture, text2, new object[] { text, partitionSize, this.MaxBytes }) });
				return true;
			}
			return false;
		}

		// Token: 0x060084B8 RID: 33976 RVA: 0x003B3988 File Offset: 0x003B1B88
		public void RollOverTable(DateTime utcLogTime)
		{
			using (SqlCommand sqlCommand = new SqlCommand("prc_LogAndRollOverPartition"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = (int)TimeSpan.FromMinutes(30.0).TotalSeconds;
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = this.TypeName;
				sqlCommand.Parameters.Add(new SqlParameter("@UTCDate", SqlDbType.DateTime)).Value = utcLogTime;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x060084B9 RID: 33977 RVA: 0x003B3A34 File Offset: 0x003B1C34
		public void SubmitCacheDataToDatabase()
		{
			foreach (KeyValuePair<short, DataTable> keyValuePair in this.m_CacheDataTables)
			{
				try
				{
					if (keyValuePair.Value.Rows.Count == 0)
					{
						return;
					}
					if (!this.HasExceededMaxBytes(keyValuePair.Key))
					{
						SqlBulkCopyColumnMapping[] array = new SqlBulkCopyColumnMapping[keyValuePair.Value.Columns.Count];
						for (int i = 0; i < keyValuePair.Value.Columns.Count; i++)
						{
							array[i] = new SqlBulkCopyColumnMapping(keyValuePair.Value.Columns[i].ColumnName, keyValuePair.Value.Columns[i].ColumnName);
						}
						DateTime utcNow = DateTime.UtcNow;
						foreach (object obj in keyValuePair.Value.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["RowCreatedTime"] = utcNow;
						}
						SqlBulkCopyOptions sqlBulkCopyOptions = SqlBulkCopyOptions.KeepIdentity;
						if (SPUsageManager.Local.TableLockBulkImportEnabled)
						{
							sqlBulkCopyOptions |= SqlBulkCopyOptions.TableLock;
						}
						this.m_SqlSession.ExecuteBulkCopy(keyValuePair.Value, string.Format(CultureInfo.InvariantCulture, "dbo.{0}_partition{1}", new object[] { this.TypeName, keyValuePair.Key }), array, sqlBulkCopyOptions);
					}
				}
				finally
				{
					keyValuePair.Value.Clear();
					keyValuePair.Value.Dispose();
				}
			}
			this.m_CacheDataTables.Clear();
		}

		// Token: 0x060084BA RID: 33978 RVA: 0x003B3C38 File Offset: 0x003B1E38
		private long GetMaxBytes()
		{
			using (SqlCommand sqlCommand = new SqlCommand("SELECT dbo.fn_GetConfigValue(@ConfigName)"))
			{
				string text = "Max Total Bytes - " + this.TypeName;
				sqlCommand.Parameters.Add(new SqlParameter("@ConfigName", SqlDbType.NVarChar, 255)).Value = text;
				using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						return long.Parse(sqlDataReader.GetString(0), CultureInfo.InvariantCulture);
					}
				}
			}
			return 0L;
		}

		// Token: 0x060084BB RID: 33979 RVA: 0x003B3CE4 File Offset: 0x003B1EE4
		private short GetRetentionPeriods()
		{
			using (SqlCommand sqlCommand = new SqlCommand("SELECT dbo.fn_GetConfigValue(@ConfigName)"))
			{
				sqlCommand.CommandType = CommandType.Text;
				string text = "Retention Period - " + this.TypeName;
				sqlCommand.Parameters.Add(new SqlParameter("@ConfigName", SqlDbType.NVarChar, 255)).Value = text;
				using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						return short.Parse(sqlDataReader.GetString(0), CultureInfo.InvariantCulture);
					}
				}
			}
			return 0;
		}

		// Token: 0x060084BC RID: 33980 RVA: 0x003B3D98 File Offset: 0x003B1F98
		public void Dispose()
		{
			foreach (KeyValuePair<short, DataTable> keyValuePair in this.m_CacheDataTables)
			{
				keyValuePair.Value.Clear();
				keyValuePair.Value.Dispose();
			}
		}

		// Token: 0x060084BD RID: 33981 RVA: 0x003B3DFC File Offset: 0x003B1FFC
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
			case SqlDbType.UniqueIdentifier:
				return typeof(Guid);
			case SqlDbType.SmallInt:
				return typeof(short);
			case SqlDbType.TinyInt:
				return typeof(byte);
			case SqlDbType.Variant:
				return typeof(object);
			case SqlDbType.Time:
				return typeof(TimeSpan);
			case SqlDbType.DateTimeOffset:
				return typeof(DateTimeOffset);
			}
			return typeof(object);
		}

		// Token: 0x04004A78 RID: 19064
		private const string RetentionConfigName = "Retention Period - ";

		// Token: 0x04004A79 RID: 19065
		private const string MaxBytesConfigName = "Max Total Bytes - ";

		// Token: 0x04004A7A RID: 19066
		private const double MAXCONFIGCACHEMINUTESDEFAULT = 15.0;

		// Token: 0x04004A7B RID: 19067
		private const double MAXPARTITIONSIZECACHEMINUTESDEFAULT = 60.0;

		// Token: 0x04004A7C RID: 19068
		private static DateTimeOffset startTime = new DateTimeOffset(2007, 11, 1, 0, 0, 0, new TimeSpan(0L));

		// Token: 0x04004A7D RID: 19069
		private Dictionary<short, DataTable> m_CacheDataTables;

		// Token: 0x04004A7E RID: 19070
		private DataTable m_CurrentWrittenDataTable;

		// Token: 0x04004A7F RID: 19071
		private short m_CurrentWrittenPartitionId = -1;

		// Token: 0x04004A80 RID: 19072
		private SqlSession m_SqlSession;

		// Token: 0x04004A81 RID: 19073
		private static readonly Guid AsyncReceiverExecutionKillSwitch = new Guid("B7CA6E14-DF89-4589-B85F-D363A982D54D");

		// Token: 0x04004A82 RID: 19074
		private short m_RetentionPeriod;

		// Token: 0x04004A83 RID: 19075
		private long m_MaxBytes;

		// Token: 0x04004A84 RID: 19076
		protected static ConcurrentDictionary<string, SPBulkUsageDBProcessor.BulkUsageStat> BulkUsageStats = new ConcurrentDictionary<string, SPBulkUsageDBProcessor.BulkUsageStat>();

		// Token: 0x04004A85 RID: 19077
		private static string UsageBulkProcessConfigCacheRefresh = "UsageBulkProcessConfigCacheRefresh";

		// Token: 0x04004A86 RID: 19078
		private static string UsageBulkProcessParititionSizeCacheRefresh = "UsageBulkProcessParititionSizeCacheRefresh";

		// Token: 0x04004A87 RID: 19079
		private static double m_MaxConfigCacheMinutes = -1.0;

		// Token: 0x04004A88 RID: 19080
		private static double m_MaxPartitionSizeCacheMinutes = -1.0;

		// Token: 0x02000C09 RID: 3081
		internal class BulkUsageStat
		{
			// Token: 0x17002778 RID: 10104
			// (get) Token: 0x060084BF RID: 33983 RVA: 0x003B3FC6 File Offset: 0x003B21C6
			// (set) Token: 0x060084C0 RID: 33984 RVA: 0x003B3FCE File Offset: 0x003B21CE
			internal string TypeName { get; set; }

			// Token: 0x17002779 RID: 10105
			// (get) Token: 0x060084C1 RID: 33985 RVA: 0x003B3FD7 File Offset: 0x003B21D7
			// (set) Token: 0x060084C2 RID: 33986 RVA: 0x003B3FDF File Offset: 0x003B21DF
			internal short RetentionPeriod { get; set; }

			// Token: 0x1700277A RID: 10106
			// (get) Token: 0x060084C3 RID: 33987 RVA: 0x003B3FE8 File Offset: 0x003B21E8
			// (set) Token: 0x060084C4 RID: 33988 RVA: 0x003B3FF0 File Offset: 0x003B21F0
			internal long MaxBytes { get; set; }

			// Token: 0x1700277B RID: 10107
			// (get) Token: 0x060084C5 RID: 33989 RVA: 0x003B3FF9 File Offset: 0x003B21F9
			// (set) Token: 0x060084C6 RID: 33990 RVA: 0x003B4001 File Offset: 0x003B2201
			internal DateTime ConfigCacheExpirationTimeUtc { get; set; }

			// Token: 0x1700277C RID: 10108
			// (get) Token: 0x060084C7 RID: 33991 RVA: 0x003B400A File Offset: 0x003B220A
			// (set) Token: 0x060084C8 RID: 33992 RVA: 0x003B4012 File Offset: 0x003B2212
			internal DateTime PartitionSizeCacheExpirationTimeUtc { get; set; }

			// Token: 0x1700277D RID: 10109
			// (get) Token: 0x060084C9 RID: 33993 RVA: 0x003B401B File Offset: 0x003B221B
			// (set) Token: 0x060084CA RID: 33994 RVA: 0x003B4023 File Offset: 0x003B2223
			internal long LastPartitionSize { get; set; }

			// Token: 0x060084CB RID: 33995 RVA: 0x003B402C File Offset: 0x003B222C
			internal BulkUsageStat(string typeName)
			{
				this.TypeName = typeName;
				this.ConfigCacheExpirationTimeUtc = DateTime.MinValue;
				this.PartitionSizeCacheExpirationTimeUtc = DateTime.MinValue;
			}

			// Token: 0x04004A8A RID: 19082
			internal object _ConfigCacheLock = new object();
		}
	}
}
