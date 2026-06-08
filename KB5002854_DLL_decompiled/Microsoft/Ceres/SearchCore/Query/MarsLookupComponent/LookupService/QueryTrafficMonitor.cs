using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class QueryTrafficMonitor
{
	public class ClientTypeInfo
	{
		public string ClientType { get; set; }

		public int Count { get; set; }

		public long TimeSpentWaiting { get; set; }

		public ClientTypeInfo(string clientType)
		{
			ClientType = clientType;
		}
	}

	public class TenantQueryCount
	{
		public Dictionary<string, ClientTypeInfo> ClientTypes = new Dictionary<string, ClientTypeInfo>();

		public string TenantId { get; set; }

		public int TotalQueryCount { get; set; }

		public long TotalQueryTime { get; set; }

		public TenantQueryCount(string tenantId)
		{
			TenantId = tenantId;
		}

		public void IncreaseCount(string clientType, long timeSpentWaiting)
		{
			TotalQueryCount++;
			TotalQueryTime += timeSpentWaiting;
			if (!ClientTypes.ContainsKey(clientType))
			{
				ClientTypes.Add(clientType, new ClientTypeInfo(clientType));
			}
			ClientTypes[clientType].Count++;
			ClientTypes[clientType].TimeSpentWaiting += timeSpentWaiting;
		}

		public List<ClientTypeInfo> GetTopClientTypesByCount(int topNClientTypes)
		{
			return (from x in ClientTypes.Values.ToList()
				orderby x.Count descending
				select x).Take(topNClientTypes).ToList();
		}

		public List<ClientTypeInfo> GetTopClientTypesByTime(int topNClientTypes)
		{
			return (from x in ClientTypes.Values.ToList()
				orderby x.TimeSpentWaiting descending
				select x).Take(topNClientTypes).ToList();
		}
	}

	private class QueryEvent
	{
		public string TenantId { get; private set; }

		public string ClientType { get; private set; }

		public long TimeSpentWaiting { get; private set; }

		public DateTime QueryReceivedTime { get; private set; }

		public QueryEvent(string tenantId, string clientType, long timeSpentWaiting, DateTime queryReceivedTime)
		{
			TenantId = tenantId;
			ClientType = clientType;
			TimeSpentWaiting = timeSpentWaiting;
			QueryReceivedTime = queryReceivedTime;
		}
	}

	private readonly ConcurrentQueue<QueryEvent> currentQueries;

	private readonly TimeSpan maxRetentionTime;

	private static readonly LogContext log = new LogContext(typeof(MarsLookupComponent));

	public QueryTrafficMonitor(TimeSpan retentionTime)
	{
		maxRetentionTime = retentionTime;
		currentQueries = new ConcurrentQueue<QueryEvent>();
		Timer timer = new Timer
		{
			Interval = Math.Max(maxRetentionTime.TotalMilliseconds / 10.0, TimeSpan.FromSeconds(10.0).TotalMilliseconds),
			AutoReset = true
		};
		timer.Elapsed += CleanupEvent;
		timer.Enabled = true;
		Timer timer2 = new Timer
		{
			Interval = TimeSpan.FromMinutes(1.0).TotalMilliseconds,
			AutoReset = true
		};
		timer2.Elapsed += LogEvent;
		timer2.Enabled = true;
	}

	public QueryTrafficMonitor()
		: this(TimeSpan.FromHours(2.0))
	{
	}

	private void CleanupEvent(object source, ElapsedEventArgs e)
	{
		DateTime dateTime = DateTime.UtcNow - maxRetentionTime;
		QueryEvent result;
		while (currentQueries.TryPeek(out result) && result.QueryReceivedTime < dateTime)
		{
			currentQueries.TryDequeue(out var _);
		}
	}

	private void LogEvent(object source, ElapsedEventArgs e)
	{
		if (currentQueries.Count > 0)
		{
			string queryCountsString = GetQueryCountsString(600, 5, 3, sortedByTime: true);
			ULS.SendTraceTag(19256389u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("QueryTrafficMonitor: {0}", new object[1] { queryCountsString }));
		}
	}

	public void Add(string tenantId, string clientType, long timeSpentWaiting)
	{
		QueryEvent item = new QueryEvent(tenantId, clientType, timeSpentWaiting, DateTime.UtcNow);
		currentQueries.Enqueue(item);
	}

	public List<TenantQueryCount> GetQueryCounts(int lastNseconds, out int totalQueries, out long totalQueryTime)
	{
		Dictionary<string, TenantQueryCount> dictionary = new Dictionary<string, TenantQueryCount>();
		DateTime dateTime = DateTime.UtcNow.AddSeconds(-lastNseconds);
		totalQueries = 0;
		totalQueryTime = 0L;
		IEnumerable<QueryEvent> enumerable = currentQueries.ToArray().Reverse();
		foreach (QueryEvent item in enumerable)
		{
			if (!(item.QueryReceivedTime < dateTime))
			{
				if (!dictionary.ContainsKey(item.TenantId))
				{
					dictionary.Add(item.TenantId, new TenantQueryCount(item.TenantId));
				}
				dictionary[item.TenantId].IncreaseCount(item.ClientType, item.TimeSpentWaiting);
				totalQueries++;
				totalQueryTime += item.TimeSpentWaiting;
				continue;
			}
			break;
		}
		return dictionary.Values.ToList();
	}

	public List<TenantQueryCount> GetTopTenantsByCount(int lastNseconds, int topNtenants, out int totalQueries, out long totalQueryTime)
	{
		List<TenantQueryCount> queryCounts = GetQueryCounts(lastNseconds, out totalQueries, out totalQueryTime);
		IEnumerable<TenantQueryCount> source = queryCounts.OrderByDescending((TenantQueryCount x) => x.TotalQueryCount).Take(topNtenants);
		return source.ToList();
	}

	public List<TenantQueryCount> GetTopTenantsByTime(int lastNseconds, int topNtenants, out int totalQueries, out long totalQueryTime)
	{
		List<TenantQueryCount> queryCounts = GetQueryCounts(lastNseconds, out totalQueries, out totalQueryTime);
		IEnumerable<TenantQueryCount> source = queryCounts.OrderByDescending((TenantQueryCount x) => x.TotalQueryTime).Take(topNtenants);
		return source.ToList();
	}

	public string GetQueryCountsString(int lastNseconds, int topNtenants, int topNclientTypes, bool sortedByTime)
	{
		int totalQueries = 0;
		long totalQueryTime = 0L;
		List<TenantQueryCount> list = ((!sortedByTime) ? GetTopTenantsByCount(lastNseconds, topNtenants, out totalQueries, out totalQueryTime) : GetTopTenantsByTime(lastNseconds, topNtenants, out totalQueries, out totalQueryTime));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("queryCount:");
		stringBuilder.Append(totalQueries);
		stringBuilder.Append("(");
		stringBuilder.Append(currentQueries.Count);
		stringBuilder.Append("):");
		stringBuilder.Append(totalQueryTime);
		stringBuilder.Append("ms,lastNseconds:");
		stringBuilder.Append(lastNseconds);
		stringBuilder.Append(",QPS:");
		stringBuilder.Append(((double)totalQueries / (double)lastNseconds).ToString("0.##"));
		stringBuilder.Append(",topNtenants:");
		stringBuilder.Append(list.Count);
		stringBuilder.Append(",");
		foreach (TenantQueryCount item in list)
		{
			stringBuilder.Append("[");
			stringBuilder.Append(item.TenantId);
			stringBuilder.Append(":");
			stringBuilder.Append(item.TotalQueryCount);
			double num = (double)item.TotalQueryCount / (double)totalQueries;
			stringBuilder.Append("(");
			stringBuilder.Append(num.ToString("0.##"));
			stringBuilder.Append("):");
			stringBuilder.Append(item.TotalQueryTime);
			stringBuilder.Append("ms");
			double num2 = (double)item.TotalQueryTime / (double)totalQueryTime;
			stringBuilder.Append("(");
			stringBuilder.Append(num2.ToString("0.##"));
			stringBuilder.Append("),");
			List<ClientTypeInfo> list2 = ((!sortedByTime) ? item.GetTopClientTypesByCount(topNclientTypes) : item.GetTopClientTypesByTime(topNclientTypes));
			foreach (ClientTypeInfo item2 in list2)
			{
				stringBuilder.Append("{");
				stringBuilder.Append(item2.ClientType);
				stringBuilder.Append(":");
				stringBuilder.Append(item2.Count);
				double num3 = (double)item2.Count / (double)item.TotalQueryCount;
				stringBuilder.Append("(");
				stringBuilder.Append(num3.ToString("0.##"));
				stringBuilder.Append("):");
				stringBuilder.Append(item2.TimeSpentWaiting);
				stringBuilder.Append("ms");
				double num4 = (double)item2.TimeSpentWaiting / (double)item.TotalQueryTime;
				stringBuilder.Append("(");
				stringBuilder.Append(num4.ToString("0.##"));
				stringBuilder.Append(")}");
			}
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}
}
