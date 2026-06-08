using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPRequestManagementRuleEvaluator<T> where T : SPRequestManagementRule
{
	protected SPRequestManagementSettings m_Settings;

	protected SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>> m_LookupHelpers;

	protected SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>> m_UpdatedLookupHelpers;

	private bool m_BackgroundInitialized;

	private bool m_Initialized;

	private DateTime m_RuleModifiedTime = DateTime.MinValue;

	private DateTime m_UpdatedRuleModifiedTime = DateTime.MinValue;

	private Timer m_UpdateTimer;

	private object m_InitializeLock = new object();

	private object m_UpdateLock = new object();

	internal bool IsInitialized
	{
		get
		{
			bool result = true;
			if (IsUpdateEnabled())
			{
				InitializeData(backgroundLoad: true);
				EnsureUpdatedDataSwap();
				result = m_Initialized;
			}
			return result;
		}
	}

	public SPRequestManagementRuleEvaluator(SPRequestManagementSettings settings)
	{
		m_Settings = settings;
	}

	protected abstract SPRequestManagementRuleLookupHelper<T> CreateLookupHelper();

	protected abstract SPRequestManagementRuleCollection<T> GetPersistedRules();

	protected abstract bool IsUpdateEnabled();

	internal void EnsureFreshData()
	{
		InitializeData(backgroundLoad: false);
		EnsureUpdatedDataSwap();
	}

	private void InitializeData(bool backgroundLoad)
	{
		if (m_Initialized || m_BackgroundInitialized)
		{
			return;
		}
		lock (m_InitializeLock)
		{
			if (m_Initialized || m_BackgroundInitialized)
			{
				return;
			}
			if (backgroundLoad)
			{
				CreateUpdateTimer(0L);
				m_BackgroundInitialized = true;
				return;
			}
			m_LookupHelpers = new SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>>();
			SPRequestManagementRuleCollection<T> persistedRules = GetPersistedRules();
			if (persistedRules != null && persistedRules.LastUpdateInfo.Time > m_RuleModifiedTime)
			{
				foreach (T item in persistedRules)
				{
					Add(item, m_LookupHelpers);
				}
				m_RuleModifiedTime = persistedRules.LastUpdateInfo.Time;
				m_UpdatedRuleModifiedTime = m_RuleModifiedTime;
			}
			CreateUpdateTimer((long)m_Settings.MinimumCacheRefreshTime.TotalMilliseconds);
			m_Initialized = true;
		}
	}

	private void EnsureUpdatedDataSwap()
	{
		if (!(m_UpdatedRuleModifiedTime > m_RuleModifiedTime))
		{
			return;
		}
		lock (m_UpdateLock)
		{
			if (m_UpdatedRuleModifiedTime > m_RuleModifiedTime)
			{
				if (m_UpdatedLookupHelpers != null)
				{
					m_LookupHelpers = m_UpdatedLookupHelpers;
					m_UpdatedLookupHelpers = null;
					m_Initialized = true;
				}
				m_RuleModifiedTime = m_UpdatedRuleModifiedTime;
			}
		}
	}

	private void CreateUpdateTimer(long dueTime)
	{
		if (m_UpdateTimer != null)
		{
			m_UpdateTimer.Dispose();
		}
		m_UpdateTimer = new Timer(UpdateDataTimerCallBack, null, dueTime, -1L);
	}

	private void UpdateDataTimerCallBack(object state)
	{
		try
		{
			using (new SPMonitoredScope(true, "SPRequestManagementRuleEvaluator Callback", TraceSeverity.Verbose))
			{
				if (IsUpdateEnabled())
				{
					lock (m_UpdateLock)
					{
						m_UpdatedLookupHelpers = new SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>>();
						SPRequestManagementRuleCollection<T> persistedRules = GetPersistedRules();
						if (persistedRules != null && persistedRules.LastUpdateInfo.Time > m_RuleModifiedTime)
						{
							foreach (T item in persistedRules)
							{
								Add(item, m_UpdatedLookupHelpers);
							}
							m_UpdatedRuleModifiedTime = persistedRules.LastUpdateInfo.Time;
						}
						if (m_UpdatedRuleModifiedTime == DateTime.MinValue)
						{
							m_UpdatedRuleModifiedTime = DateTime.Now.AddDays(-1.0);
						}
					}
				}
				m_UpdateTimer.Change((long)m_Settings.MinimumCacheRefreshTime.TotalMilliseconds, -1L);
			}
		}
		catch
		{
		}
	}

	private void Add(T rule, SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>> collection)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (!collection.ContainsKey(rule.ExecutionGroup))
		{
			ULS.SendTraceTag(1120154u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Adding new execution group to evaluator '{0}'", rule.ExecutionGroup);
			collection.Add(rule.ExecutionGroup, CreateLookupHelper());
		}
		collection[rule.ExecutionGroup].Add(rule);
	}
}
