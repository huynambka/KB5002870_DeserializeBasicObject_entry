using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal abstract class QueryThrottlingGate<TKey> : IQueryThrottlingGate, IDisposable where TKey : QueryThrottlingInputKey
{
	protected ConcurrentDictionary<Guid, ConcurrentDictionary<QueryThrottlingTier, bool>> m_decisions = new ConcurrentDictionary<Guid, ConcurrentDictionary<QueryThrottlingTier, bool>>();

	private object m_updateDecisionLock = new object();

	protected List<IQueryThrottlingRule> m_rules = new List<IQueryThrottlingRule>();

	private ReaderWriterLockSlim m_ruleLock = new ReaderWriterLockSlim();

	protected QueryThrottlingAggregator<TKey> m_aggregator;

	private int m_disposeState;

	public QueryThrottlingComponent ThrottlingComponent { get; private set; }

	public ThrottlingGateType Type { get; protected set; }

	public QueryThrottlingGate(QueryThrottlingComponent throttlingComponent, ThrottlingGateType gateType)
	{
		Type = gateType;
		ThrottlingComponent = throttlingComponent;
	}

	public virtual void Initialize()
	{
		ULS.SendTraceTag(1439329u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Initializing gate \"{0}\"", Type.ToString());
		CreateAggregator();
	}

	public void SetEventParser(TraceEventParser eventParser)
	{
		ULS.SendTraceTag(1439330u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Setting event parser for gate \"{0}\"", Type.ToString());
		if (m_aggregator != null)
		{
			m_aggregator.SetEventParser(eventParser);
		}
	}

	public IQueryThrottlingAggregator GetAggregator()
	{
		return m_aggregator;
	}

	public void UpdateRules(List<IQueryThrottlingRule> inputRules)
	{
		m_ruleLock.EnterWriteLock();
		try
		{
			m_rules.Clear();
			m_rules = inputRules;
		}
		finally
		{
			m_ruleLock.ExitWriteLock();
		}
	}

	public virtual void UpdateConfiguration()
	{
	}

	public void UpdateThrottleDecisions()
	{
		lock (m_updateDecisionLock)
		{
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1439331u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Updating throttling decisions for gate \"{0}\"", Type.ToString());
				}
				List<KeyValuePair<QueryThrottlingKey, bool>> list = new List<KeyValuePair<QueryThrottlingKey, bool>>();
				Dictionary<TKey, double> values = GetValues();
				foreach (KeyValuePair<TKey, double> item in values)
				{
					TKey key = item.Key;
					QueryThrottlingInputKeyDiagnostics queryThrottlingInputKeyDiagnostics = key.ToDiagnosticsCounter(Type);
					ULSEvent.eventDiagnosticsCounter.Send(ThrottlingComponent.SearchApplicationId.ToString(), queryThrottlingInputKeyDiagnostics.TenantId.ToString(), queryThrottlingInputKeyDiagnostics.KeyString ?? string.Empty, (int)item.Value);
					List<KeyValuePair<QueryThrottlingKey, bool>> collection = RunRules(item);
					list.AddRange(collection);
				}
				UpdateCachedDecisionsLocked(list);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1439360u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Exception while running update of throttle decisions: {0}", Logs.ExceptionInfo(ex));
				throw;
			}
		}
	}

	public bool ShouldThrottleQuery(Guid tenantId, QueryThrottlingTier tier)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439361u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "ShouldThrottleQuery Checking gate {0} for key [{1},{2}]", Type.ToString(), tenantId, tier);
		}
		return GetDecision(tenantId, tier);
	}

	protected abstract void CreateAggregator();

	protected virtual Dictionary<TKey, double> GetValues()
	{
		Dictionary<TKey, double> result = new Dictionary<TKey, double>();
		if (m_aggregator != null)
		{
			result = m_aggregator.GetMonitorValues();
		}
		return result;
	}

	protected bool GetDecision(Guid tenantId, QueryThrottlingTier tier)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		bool value = false;
		ConcurrentDictionary<QueryThrottlingTier, bool> value2 = null;
		bool flag = m_decisions.TryGetValue(tenantId, out value2);
		if (!flag)
		{
			flag = m_decisions.TryGetValue(Guid.Empty, out value2);
		}
		if (flag && !value2.TryGetValue(tier, out value))
		{
			value = false;
		}
		return value;
	}

	private List<KeyValuePair<QueryThrottlingKey, bool>> RunRules(KeyValuePair<TKey, double> monitorValue)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439362u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Running rules for gate {0}", Type.ToString());
		}
		List<KeyValuePair<QueryThrottlingKey, bool>> list = new List<KeyValuePair<QueryThrottlingKey, bool>>();
		m_ruleLock.EnterReadLock();
		try
		{
			foreach (IQueryThrottlingRule rule in m_rules)
			{
				bool throttleDecision;
				QueryThrottlingKey queryThrottlingKey = rule.ApplyRule(monitorValue.Key, (long)monitorValue.Value, out throttleDecision);
				if (queryThrottlingKey != null)
				{
					list.Add(new KeyValuePair<QueryThrottlingKey, bool>(queryThrottlingKey, throttleDecision));
				}
			}
		}
		finally
		{
			m_ruleLock.ExitReadLock();
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<QueryThrottlingKey, bool> item in list)
		{
			stringBuilder.AppendFormat("[{0}]     ", item.ToString());
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1439363u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Keys to throttle for gate {0} are {1}", Type.ToString(), stringBuilder.ToString());
		}
		return list;
	}

	private void UpdateCachedDecisionsLocked(List<KeyValuePair<QueryThrottlingKey, bool>> keysToThrottle)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		ConcurrentDictionary<Guid, ConcurrentDictionary<QueryThrottlingTier, bool>> concurrentDictionary = new ConcurrentDictionary<Guid, ConcurrentDictionary<QueryThrottlingTier, bool>>();
		foreach (KeyValuePair<QueryThrottlingKey, bool> item in keysToThrottle)
		{
			QueryThrottlingKey key = item.Key;
			bool flag = item.Value;
			ConcurrentDictionary<QueryThrottlingTier, bool> value = null;
			if (!concurrentDictionary.TryGetValue(key.TenantId, out value))
			{
				value = new ConcurrentDictionary<QueryThrottlingTier, bool>();
				concurrentDictionary.TryAdd(key.TenantId, value);
			}
			foreach (QueryThrottlingTier tierKey in key.TierKeys)
			{
				if (value.TryGetValue(tierKey, out var value2) && flag)
				{
					flag = value2;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1439364u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Updating decision for key tenant {0} tier {1} to {2}", key.TenantId, tierKey, flag);
				}
				value[tierKey] = flag;
			}
		}
		m_decisions = concurrentDictionary;
	}

	public void Dispose()
	{
		if (Interlocked.CompareExchange(ref m_disposeState, 1, 0) == 0)
		{
			Dispose(userRequested: true);
			GC.SuppressFinalize(this);
		}
	}

	protected virtual void Dispose(bool userRequested)
	{
		if (m_aggregator != null)
		{
			m_aggregator.Dispose();
			m_aggregator = null;
		}
	}
}
