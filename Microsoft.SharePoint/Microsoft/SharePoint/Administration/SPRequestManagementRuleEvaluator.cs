using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF9 RID: 2809
	internal abstract class SPRequestManagementRuleEvaluator<T> where T : SPRequestManagementRule
	{
		// Token: 0x17002337 RID: 9015
		// (get) Token: 0x060078E1 RID: 30945 RVA: 0x0037EF18 File Offset: 0x0037D118
		internal bool IsInitialized
		{
			get
			{
				bool flag = true;
				if (this.IsUpdateEnabled())
				{
					this.InitializeData(true);
					this.EnsureUpdatedDataSwap();
					flag = this.m_Initialized;
				}
				return flag;
			}
		}

		// Token: 0x060078E2 RID: 30946 RVA: 0x0037EF44 File Offset: 0x0037D144
		public SPRequestManagementRuleEvaluator(SPRequestManagementSettings settings)
		{
			this.m_Settings = settings;
		}

		// Token: 0x060078E3 RID: 30947
		protected abstract SPRequestManagementRuleLookupHelper<T> CreateLookupHelper();

		// Token: 0x060078E4 RID: 30948
		protected abstract SPRequestManagementRuleCollection<T> GetPersistedRules();

		// Token: 0x060078E5 RID: 30949
		protected abstract bool IsUpdateEnabled();

		// Token: 0x060078E6 RID: 30950 RVA: 0x0037EF7F File Offset: 0x0037D17F
		internal void EnsureFreshData()
		{
			this.InitializeData(false);
			this.EnsureUpdatedDataSwap();
		}

		// Token: 0x060078E7 RID: 30951 RVA: 0x0037EF90 File Offset: 0x0037D190
		private void InitializeData(bool backgroundLoad)
		{
			if (!this.m_Initialized && !this.m_BackgroundInitialized)
			{
				lock (this.m_InitializeLock)
				{
					if (!this.m_Initialized && !this.m_BackgroundInitialized)
					{
						if (backgroundLoad)
						{
							this.CreateUpdateTimer(0L);
							this.m_BackgroundInitialized = true;
						}
						else
						{
							this.m_LookupHelpers = new SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>>();
							SPRequestManagementRuleCollection<T> persistedRules = this.GetPersistedRules();
							if (persistedRules != null && persistedRules.LastUpdateInfo.Time > this.m_RuleModifiedTime)
							{
								foreach (T t in persistedRules)
								{
									this.Add(t, this.m_LookupHelpers);
								}
								this.m_RuleModifiedTime = persistedRules.LastUpdateInfo.Time;
								this.m_UpdatedRuleModifiedTime = this.m_RuleModifiedTime;
							}
							this.CreateUpdateTimer((long)this.m_Settings.MinimumCacheRefreshTime.TotalMilliseconds);
							this.m_Initialized = true;
						}
					}
				}
			}
		}

		// Token: 0x060078E8 RID: 30952 RVA: 0x0037F0C4 File Offset: 0x0037D2C4
		private void EnsureUpdatedDataSwap()
		{
			if (this.m_UpdatedRuleModifiedTime > this.m_RuleModifiedTime)
			{
				lock (this.m_UpdateLock)
				{
					if (this.m_UpdatedRuleModifiedTime > this.m_RuleModifiedTime)
					{
						if (this.m_UpdatedLookupHelpers != null)
						{
							this.m_LookupHelpers = this.m_UpdatedLookupHelpers;
							this.m_UpdatedLookupHelpers = null;
							this.m_Initialized = true;
						}
						this.m_RuleModifiedTime = this.m_UpdatedRuleModifiedTime;
					}
				}
			}
		}

		// Token: 0x060078E9 RID: 30953 RVA: 0x0037F154 File Offset: 0x0037D354
		private void CreateUpdateTimer(long dueTime)
		{
			if (this.m_UpdateTimer != null)
			{
				this.m_UpdateTimer.Dispose();
			}
			this.m_UpdateTimer = new Timer(new TimerCallback(this.UpdateDataTimerCallBack), null, dueTime, -1L);
		}

		// Token: 0x060078EA RID: 30954 RVA: 0x0037F184 File Offset: 0x0037D384
		private void UpdateDataTimerCallBack(object state)
		{
			try
			{
				using (new SPMonitoredScope(true, "SPRequestManagementRuleEvaluator Callback", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[0]))
				{
					if (this.IsUpdateEnabled())
					{
						lock (this.m_UpdateLock)
						{
							this.m_UpdatedLookupHelpers = new SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>>();
							SPRequestManagementRuleCollection<T> persistedRules = this.GetPersistedRules();
							if (persistedRules != null && persistedRules.LastUpdateInfo.Time > this.m_RuleModifiedTime)
							{
								foreach (T t in persistedRules)
								{
									this.Add(t, this.m_UpdatedLookupHelpers);
								}
								this.m_UpdatedRuleModifiedTime = persistedRules.LastUpdateInfo.Time;
							}
							if (this.m_UpdatedRuleModifiedTime == DateTime.MinValue)
							{
								this.m_UpdatedRuleModifiedTime = DateTime.Now.AddDays(-1.0);
							}
						}
					}
					this.m_UpdateTimer.Change((long)this.m_Settings.MinimumCacheRefreshTime.TotalMilliseconds, -1L);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060078EB RID: 30955 RVA: 0x0037F310 File Offset: 0x0037D510
		private void Add(T rule, SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>> collection)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			if (!collection.ContainsKey(rule.ExecutionGroup))
			{
				ULS.SendTraceTag(1120154U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Adding new execution group to evaluator '{0}'", new object[] { rule.ExecutionGroup });
				collection.Add(rule.ExecutionGroup, this.CreateLookupHelper());
			}
			collection[rule.ExecutionGroup].Add(rule);
		}

		// Token: 0x040044B5 RID: 17589
		protected SPRequestManagementSettings m_Settings;

		// Token: 0x040044B6 RID: 17590
		protected SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>> m_LookupHelpers;

		// Token: 0x040044B7 RID: 17591
		protected SortedDictionary<int, SPRequestManagementRuleLookupHelper<T>> m_UpdatedLookupHelpers;

		// Token: 0x040044B8 RID: 17592
		private bool m_BackgroundInitialized;

		// Token: 0x040044B9 RID: 17593
		private bool m_Initialized;

		// Token: 0x040044BA RID: 17594
		private DateTime m_RuleModifiedTime = DateTime.MinValue;

		// Token: 0x040044BB RID: 17595
		private DateTime m_UpdatedRuleModifiedTime = DateTime.MinValue;

		// Token: 0x040044BC RID: 17596
		private Timer m_UpdateTimer;

		// Token: 0x040044BD RID: 17597
		private object m_InitializeLock = new object();

		// Token: 0x040044BE RID: 17598
		private object m_UpdateLock = new object();
	}
}
