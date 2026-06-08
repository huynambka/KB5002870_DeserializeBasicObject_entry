using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class QueryStatistics : IComponentHealthService
{
	private const int TenantPedningSessionsWarningLimit = 20;

	private int activeExecuteQuerySessions;

	private int activeDocSumResultsSessions;

	private int activeTermFrequencySessions;

	private readonly ConcurrentDictionary<Guid, DateTime> pendingQueriesStartTime = new ConcurrentDictionary<Guid, DateTime>();

	private readonly ConcurrentDictionary<Guid, DateTime> pendingDocSumsStartTime = new ConcurrentDictionary<Guid, DateTime>();

	private readonly ConcurrentDictionary<Guid, DateTime> pendingTermFrequencyStartTime = new ConcurrentDictionary<Guid, DateTime>();

	private readonly ConcurrentDictionary<Guid, int> tenantQuerySessions = new ConcurrentDictionary<Guid, int>();

	private readonly ConcurrentDictionary<Guid, int> tenantDocSumSessions = new ConcurrentDictionary<Guid, int>();

	private readonly ConcurrentDictionary<Guid, int> tenantTermFrequencySessions = new ConcurrentDictionary<Guid, int>();

	private readonly QueryTrafficMonitor queryTrafficMonitor;

	public QueryStatistics()
	{
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)809445364))
		{
			queryTrafficMonitor = new QueryTrafficMonitor(TimeSpan.FromHours(2.0));
		}
	}

	private static int AddOneToSessionCount(Guid tenantId, int oldValue)
	{
		return oldValue + 1;
	}

	private static int SubtractOneFromSessionCount(Guid tenantId, int oldValue)
	{
		return oldValue - 1;
	}

	public void ExecuteQueryInitiated(Guid correlationId, Guid tenantId)
	{
		Interlocked.Increment(ref activeExecuteQuerySessions);
		if (correlationId != Guid.Empty)
		{
			pendingQueriesStartTime.TryAdd(correlationId, DateTime.UtcNow);
		}
		tenantQuerySessions.AddOrUpdate(tenantId, 1, AddOneToSessionCount);
	}

	public void ExecuteQueryFinished(Guid correlationId, Guid tenantId, IDictionary<string, object> extendedPropertyBag, QuerySession session)
	{
		Interlocked.Decrement(ref activeExecuteQuerySessions);
		if (correlationId != Guid.Empty)
		{
			pendingQueriesStartTime.TryRemove(correlationId, out var _);
		}
		tenantQuerySessions.AddOrUpdate(tenantId, 0, SubtractOneFromSessionCount);
		if (queryTrafficMonitor != null)
		{
			string clientType = default(string);
			ExtendedPropertyBagHelpers.TryExtractValuesFromExtendedProperties<string>(extendedPropertyBag, ExtendedPropertyDefinitions.ClientTypePropertyName, "Unknown", ref clientType);
			queryTrafficMonitor.Add(tenantId.ToString(), clientType, session.TaskCompletionBlockTime);
		}
	}

	public void DocSumInitiated(Guid correlationId, Guid tenantId)
	{
		Interlocked.Increment(ref activeDocSumResultsSessions);
		if (correlationId != Guid.Empty)
		{
			pendingDocSumsStartTime.TryAdd(correlationId, DateTime.UtcNow);
		}
		tenantDocSumSessions.AddOrUpdate(tenantId, 1, AddOneToSessionCount);
	}

	public void DocSumFinished(Guid correlationId, Guid tenantId)
	{
		Interlocked.Decrement(ref activeDocSumResultsSessions);
		if (correlationId != Guid.Empty)
		{
			pendingDocSumsStartTime.TryRemove(correlationId, out var _);
		}
		tenantDocSumSessions.AddOrUpdate(tenantId, 0, SubtractOneFromSessionCount);
	}

	public void TermFrequencyInitiated(Guid correlationId, Guid tenantId)
	{
		Interlocked.Increment(ref activeTermFrequencySessions);
		if (correlationId != Guid.Empty)
		{
			pendingTermFrequencyStartTime.TryAdd(correlationId, DateTime.UtcNow);
		}
		tenantTermFrequencySessions.AddOrUpdate(tenantId, 1, AddOneToSessionCount);
	}

	public void TermFrequencyFinished(Guid correlationId, Guid tenantId)
	{
		Interlocked.Decrement(ref activeTermFrequencySessions);
		if (correlationId != Guid.Empty)
		{
			pendingDocSumsStartTime.TryRemove(correlationId, out var _);
		}
		tenantTermFrequencySessions.AddOrUpdate(tenantId, 0, SubtractOneFromSessionCount);
	}

	public ComponentHealthInfo GetComponentHealthInfo(bool verbose)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		ComponentHealthInfo val = new ComponentHealthInfo();
		int num = Thread.VolatileRead(ref activeExecuteQuerySessions);
		if (num > 0)
		{
			val.AddMessage("queries_executing", (ItemSeverity)1, num.ToString(CultureInfo.InvariantCulture));
		}
		int num2 = Thread.VolatileRead(ref activeDocSumResultsSessions);
		if (num2 > 0)
		{
			val.AddMessage("docsums_executing", (ItemSeverity)1, num2.ToString(CultureInfo.InvariantCulture));
		}
		int num3 = Thread.VolatileRead(ref activeTermFrequencySessions);
		if (num3 > 0)
		{
			val.AddMessage("term_frequency_executing", (ItemSeverity)1, num3.ToString(CultureInfo.InvariantCulture));
		}
		int num4 = tenantQuerySessions.Count((KeyValuePair<Guid, int> sessions) => sessions.Value > 0);
		if (num4 > 0)
		{
			val.AddMessage("active_tenants", (ItemSeverity)1, num4.ToString(CultureInfo.InvariantCulture));
		}
		if (verbose)
		{
			if (pendingQueriesStartTime.Count > 0)
			{
				val.AddMessage("pending_queries", (ItemSeverity)0, QueryAgeString(pendingQueriesStartTime));
			}
			if (pendingDocSumsStartTime.Count > 0)
			{
				val.AddMessage("pending_docsums", (ItemSeverity)0, QueryAgeString(pendingDocSumsStartTime));
			}
			if (pendingTermFrequencyStartTime.Count > 0)
			{
				val.AddMessage("pending_termfrequency", (ItemSeverity)0, QueryAgeString(pendingTermFrequencyStartTime));
			}
		}
		ItemSeverity severity;
		if (tenantQuerySessions.Count > 0)
		{
			string text = TenantPendingString(tenantQuerySessions, out severity);
			if (verbose || (int)severity != 0)
			{
				val.AddMessage("tenant_pending_queries", severity, text);
			}
		}
		if (tenantDocSumSessions.Count > 0)
		{
			string text2 = TenantPendingString(tenantDocSumSessions, out severity);
			if (verbose || (int)severity != 0)
			{
				val.AddMessage("tenant_pending_docsum", severity, text2);
			}
		}
		if (tenantTermFrequencySessions.Count > 0)
		{
			string text3 = TenantPendingString(tenantTermFrequencySessions, out severity);
			if (verbose || (int)severity != 0)
			{
				val.AddMessage("tenant_pending_termfrequency", severity, text3);
			}
		}
		if (queryTrafficMonitor != null)
		{
			string queryCountsString = queryTrafficMonitor.GetQueryCountsString(300, 5, 3, sortedByTime: true);
			val.AddMessage("top_query_intense_tenants", (ItemSeverity)1, queryCountsString);
		}
		return val;
	}

	private static ItemSeverity TenantPendingSeverity(int maxTenantCount)
	{
		if (maxTenantCount > 20)
		{
			return (ItemSeverity)2;
		}
		return (ItemSeverity)0;
	}

	private static string QueryAgeString(IEnumerable<KeyValuePair<Guid, DateTime>> queryStartTimes)
	{
		return string.Join(", ", from query in queryStartTimes
			orderby query.Value
			select string.Format(CultureInfo.InvariantCulture, "({0}, time spent: {1} ms", new object[2]
			{
				query.Key,
				(DateTime.UtcNow - query.Value).TotalMilliseconds
			}));
	}

	private static string TenantPendingString(IEnumerable<KeyValuePair<Guid, int>> tenantSessions, out ItemSeverity severity)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		KeyValuePair<Guid, int>[] array = tenantSessions.OrderByDescending((KeyValuePair<Guid, int> tenant) => tenant.Value).ToArray();
		severity = (ItemSeverity)(int)TenantPendingSeverity((array.Length > 0) ? array[0].Value : 0);
		return string.Join(", ", from tenant in array.TakeWhile((KeyValuePair<Guid, int> tenant) => tenant.Value > 0)
			select $"({tenant.Key}: {tenant.Value})");
	}
}
