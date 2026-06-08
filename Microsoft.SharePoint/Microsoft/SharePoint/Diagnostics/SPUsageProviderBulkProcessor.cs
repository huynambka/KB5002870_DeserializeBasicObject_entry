using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02000C0A RID: 3082
	internal sealed class SPUsageProviderBulkProcessor : SPBulkUsageDBProcessor
	{
		// Token: 0x1700277E RID: 10110
		// (get) Token: 0x060084CC RID: 33996 RVA: 0x003B405C File Offset: 0x003B225C
		// (set) Token: 0x060084CD RID: 33997 RVA: 0x003B4064 File Offset: 0x003B2264
		public SPUsageProvider Provider { get; set; }

		// Token: 0x060084CE RID: 33998 RVA: 0x003B406D File Offset: 0x003B226D
		internal SPUsageProviderBulkProcessor(SPUsageProvider provider, SqlSession sqlSession)
			: base(provider.TableName, sqlSession)
		{
			this.Provider = provider;
		}

		// Token: 0x060084CF RID: 33999 RVA: 0x003B4084 File Offset: 0x003B2284
		public void WriteData(IEnumerator<SPUsageEntry> usageEntries)
		{
			int num = 900;
			if (SPUsageApplication.DefaultApplication != null && SPUsageApplication.DefaultApplication.UsageInsertionTimeOut > 0)
			{
				num = SPUsageApplication.DefaultApplication.UsageInsertionTimeOut;
			}
			IDictionary<short, List<SPUsageEntry>> dictionary = this.ProcessUsageEntries(usageEntries);
			IList<SPColumnDefinition> list = this.CreateFullColumnDefinitions(this.Provider);
			SqlBulkCopyColumnMapping[] array = new SqlBulkCopyColumnMapping[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = new SqlBulkCopyColumnMapping(list[i].Name, list[i].Name);
			}
			DateTime utcNow = DateTime.UtcNow;
			foreach (KeyValuePair<short, List<SPUsageEntry>> keyValuePair in dictionary)
			{
				if (keyValuePair.Value.Count != 0)
				{
					try
					{
						string text = string.Format(CultureInfo.InvariantCulture, "{0}_Partition{1}", new object[]
						{
							this.Provider.TableName,
							keyValuePair.Key
						});
						if (!base.HasExceededMaxBytes(keyValuePair.Key))
						{
							SPBulkUsageEntryReader spbulkUsageEntryReader = new SPBulkUsageEntryReader(keyValuePair.Key, list, keyValuePair.Value, utcNow);
							SqlBulkCopyOptions sqlBulkCopyOptions = SqlBulkCopyOptions.KeepIdentity;
							if (SPUsageManager.Local.TableLockBulkImportEnabled)
							{
								sqlBulkCopyOptions |= SqlBulkCopyOptions.TableLock;
							}
							string text2 = string.Format(CultureInfo.InvariantCulture, "Calling ExecuteBulkCopy() to import data for the usage definition '{0}'", new object[] { this.Provider.TypeName });
							using (new SPMonitoredScope(text2, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
							{
								base.SqlSession.ExecuteBulkCopy(spbulkUsageEntryReader, text, sqlBulkCopyOptions, array, num);
							}
						}
					}
					catch
					{
						ULS.SendTraceTag(4468809U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to import '{0}' entries for the usage definition '{1}'.", new object[]
						{
							keyValuePair.Value.Count,
							this.Provider.TypeName
						});
					}
				}
			}
		}

		// Token: 0x060084D0 RID: 34000 RVA: 0x003B42D4 File Offset: 0x003B24D4
		private IDictionary<short, List<SPUsageEntry>> ProcessUsageEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
			Dictionary<short, List<SPUsageEntry>> dictionary = new Dictionary<short, List<SPUsageEntry>>();
			short num = -1;
			List<SPUsageEntry> list = null;
			DateTime utcNow = DateTime.UtcNow;
			while (usageEntries.MoveNext())
			{
				SPUsageEntry spusageEntry = usageEntries.Current;
				TimeSpan timeSpan = new TimeSpan(utcNow.Ticks - spusageEntry.Timestamp.Ticks);
				if (timeSpan.TotalDays <= (double)this.Provider.RetentionPeriod)
				{
					short partitionId = base.GetPartitionId(usageEntries.Current.TimestampUtc);
					if (partitionId != num)
					{
						if (!dictionary.TryGetValue(partitionId, out list))
						{
							list = new List<SPUsageEntry>(1024);
							dictionary.Add(partitionId, list);
						}
						num = partitionId;
					}
					list.Add(usageEntries.Current);
				}
			}
			return dictionary;
		}

		// Token: 0x060084D1 RID: 34001 RVA: 0x003B4380 File Offset: 0x003B2580
		private IList<SPColumnDefinition> CreateFullColumnDefinitions(SPUsageProvider provider)
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("PartitionId", SqlDbType.TinyInt));
			list.Add(new SPColumnDefinition("LogTime", SqlDbType.DateTime));
			list.Add(new SPColumnDefinition("MachineName", SqlDbType.NVarChar, 128));
			list.Add(new SPColumnDefinition("FarmId", SqlDbType.UniqueIdentifier));
			list.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
			list.Add(new SPColumnDefinition("UserLogin", SqlDbType.NVarChar, 300));
			list.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
			list.AddRange(provider.Columns);
			list.Add(new SPColumnDefinition("RowCreatedTime", SqlDbType.DateTime));
			return list;
		}
	}
}
