using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SPUsageProviderBulkProcessor : SPBulkUsageDBProcessor
{
	public SPUsageProvider Provider { get; set; }

	internal SPUsageProviderBulkProcessor(SPUsageProvider provider, SqlSession sqlSession)
		: base(provider.TableName, sqlSession)
	{
		Provider = provider;
	}

	public void WriteData(IEnumerator<SPUsageEntry> usageEntries)
	{
		int timeOut = 900;
		if (SPUsageApplication.DefaultApplication != null && SPUsageApplication.DefaultApplication.UsageInsertionTimeOut > 0)
		{
			timeOut = SPUsageApplication.DefaultApplication.UsageInsertionTimeOut;
		}
		IDictionary<short, List<SPUsageEntry>> dictionary = ProcessUsageEntries(usageEntries);
		IList<SPColumnDefinition> list = CreateFullColumnDefinitions(Provider);
		SqlBulkCopyColumnMapping[] array = new SqlBulkCopyColumnMapping[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = new SqlBulkCopyColumnMapping(list[i].Name, list[i].Name);
		}
		DateTime utcNow = DateTime.UtcNow;
		foreach (KeyValuePair<short, List<SPUsageEntry>> item in dictionary)
		{
			if (item.Value.Count == 0)
			{
				continue;
			}
			try
			{
				string tableName = string.Format(CultureInfo.InvariantCulture, "{0}_Partition{1}", new object[2] { Provider.TableName, item.Key });
				if (!HasExceededMaxBytes(item.Key))
				{
					SPBulkUsageEntryReader reader = new SPBulkUsageEntryReader(item.Key, list, item.Value, utcNow);
					SqlBulkCopyOptions sqlBulkCopyOptions = SqlBulkCopyOptions.KeepIdentity;
					if (SPUsageManager.Local.TableLockBulkImportEnabled)
					{
						sqlBulkCopyOptions |= SqlBulkCopyOptions.TableLock;
					}
					string name = string.Format(CultureInfo.InvariantCulture, "Calling ExecuteBulkCopy() to import data for the usage definition '{0}'", new object[1] { Provider.TypeName });
					using (new SPMonitoredScope(name, TraceSeverity.Medium))
					{
						base.SqlSession.ExecuteBulkCopy(reader, tableName, sqlBulkCopyOptions, array, timeOut);
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(4468809u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to import '{0}' entries for the usage definition '{1}'.", item.Value.Count, Provider.TypeName);
			}
		}
	}

	private IDictionary<short, List<SPUsageEntry>> ProcessUsageEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
		Dictionary<short, List<SPUsageEntry>> dictionary = new Dictionary<short, List<SPUsageEntry>>();
		short num = -1;
		List<SPUsageEntry> value = null;
		DateTime utcNow = DateTime.UtcNow;
		while (usageEntries.MoveNext())
		{
			TimeSpan timeSpan = new TimeSpan(utcNow.Ticks - usageEntries.Current.Timestamp.Ticks);
			if (timeSpan.TotalDays > (double)(int)Provider.RetentionPeriod)
			{
				continue;
			}
			short partitionId = GetPartitionId(usageEntries.Current.TimestampUtc);
			if (partitionId != num)
			{
				if (!dictionary.TryGetValue(partitionId, out value))
				{
					value = new List<SPUsageEntry>(1024);
					dictionary.Add(partitionId, value);
				}
				num = partitionId;
			}
			value.Add(usageEntries.Current);
		}
		return dictionary;
	}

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
