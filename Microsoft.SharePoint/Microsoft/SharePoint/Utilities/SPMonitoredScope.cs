using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Cil.Context;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02000764 RID: 1892
	[SubsetCallableType(Internal = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMonitoredScope : IDisposable
	{
		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06004984 RID: 18820 RVA: 0x0023FA73 File Offset: 0x0023DC73
		// (set) Token: 0x06004985 RID: 18821 RVA: 0x0023FA7C File Offset: 0x0023DC7C
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				if (this.m_Id != Guid.Empty)
				{
					SPMonitoredScope spmonitoredScope;
					SPMonitoredScope.s_GlobalCurrentScopes.TryRemove(this.m_Id, out spmonitoredScope);
				}
				this.m_Id = value;
				if (this.m_Id != Guid.Empty)
				{
					SPMonitoredScope.s_GlobalCurrentScopes[this.m_Id] = this;
				}
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x06004986 RID: 18822 RVA: 0x0023FAD8 File Offset: 0x0023DCD8
		// (set) Token: 0x06004987 RID: 18823 RVA: 0x0023FAE0 File Offset: 0x0023DCE0
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = (string.IsNullOrEmpty(value) ? string.Empty : value);
			}
		}

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06004988 RID: 18824 RVA: 0x0023FAF8 File Offset: 0x0023DCF8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IEnumerable<ISPPerformanceMonitor> Monitors
		{
			get
			{
				return this.m_Monitors.Values;
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06004989 RID: 18825 RVA: 0x0023FB05 File Offset: 0x0023DD05
		public SPMonitoredScope Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x0600498A RID: 18826 RVA: 0x0023FB0D File Offset: 0x0023DD0D
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IEnumerable<SPMonitoredScope> Children
		{
			get
			{
				return this.m_Children;
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x0600498B RID: 18827 RVA: 0x0023FB15 File Offset: 0x0023DD15
		public long ScopeId
		{
			get
			{
				return this.m_ScopeId;
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x0600498C RID: 18828 RVA: 0x0023FB1D File Offset: 0x0023DD1D
		// (set) Token: 0x0600498D RID: 18829 RVA: 0x0023FB25 File Offset: 0x0023DD25
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public long ParentScopeId
		{
			get
			{
				return this.m_ParentScopeId;
			}
			set
			{
				this.m_ParentScopeId = value;
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x0600498E RID: 18830 RVA: 0x0023FB2E File Offset: 0x0023DD2E
		internal int ThreadId
		{
			get
			{
				return this.m_ThreadId;
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x0600498F RID: 18831 RVA: 0x0023FB36 File Offset: 0x0023DD36
		// (set) Token: 0x06004990 RID: 18832 RVA: 0x0023FB3E File Offset: 0x0023DD3E
		internal bool Disposed
		{
			get
			{
				return this.m_Disposed;
			}
			set
			{
				this.m_Disposed = value;
			}
		}

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x06004991 RID: 18833 RVA: 0x0023FB47 File Offset: 0x0023DD47
		// (set) Token: 0x06004992 RID: 18834 RVA: 0x0023FB4F File Offset: 0x0023DD4F
		public bool IsDeveloperDashboardEnabled { get; internal set; }

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06004993 RID: 18835 RVA: 0x0023FB58 File Offset: 0x0023DD58
		// (set) Token: 0x06004994 RID: 18836 RVA: 0x0023FB60 File Offset: 0x0023DD60
		internal ULSTraceLevel TraceLevel
		{
			get
			{
				return this.m_TraceLevel;
			}
			set
			{
				this.m_TraceLevel = value;
			}
		}

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x06004995 RID: 18837 RVA: 0x0023FB69 File Offset: 0x0023DD69
		internal ULSCatBase Category
		{
			get
			{
				return this.m_Category;
			}
		}

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06004996 RID: 18838 RVA: 0x0023FB71 File Offset: 0x0023DD71
		internal uint TagId
		{
			get
			{
				return this.m_TagId;
			}
		}

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x06004997 RID: 18839 RVA: 0x0023FB79 File Offset: 0x0023DD79
		// (set) Token: 0x06004998 RID: 18840 RVA: 0x0023FB81 File Offset: 0x0023DD81
		protected internal bool ShouldTrace
		{
			get
			{
				return this.m_ShouldTraceThis;
			}
			set
			{
				this.m_ShouldTraceThis = value;
			}
		}

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x06004999 RID: 18841 RVA: 0x0023FB8A File Offset: 0x0023DD8A
		internal bool ShouldTraceMonitors
		{
			get
			{
				return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Monitoring, this.m_TraceLevel);
			}
		}

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x0600499A RID: 18842 RVA: 0x0023FB9C File Offset: 0x0023DD9C
		// (set) Token: 0x0600499B RID: 18843 RVA: 0x0023FBA4 File Offset: 0x0023DDA4
		internal CorrelationVector Vector
		{
			get
			{
				return this.m_CorrelationVector;
			}
			set
			{
				this.m_CorrelationVector = value;
			}
		}

		// Token: 0x0600499C RID: 18844 RVA: 0x0023FBAD File Offset: 0x0023DDAD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: this(name, TraceSeverity.Verbose, monitors)
		{
			this.m_ExecutionTime.MaximumValue = maximumExecutionTime;
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x0023FBC8 File Offset: 0x0023DDC8
		internal SPMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: this(clearCorrelationId, uint.MaxValue, ULSCat.msoulscat_WSS_Monitoring, SPMonitoredScope.TraceSeverityToULSTraceSeverity(TraceSeverity.Verbose), name, true, true, true, null, monitors)
		{
			this.m_ExecutionTime.MaximumValue = maximumExecutionTime;
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x0023FBFC File Offset: 0x0023DDFC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: this(false, uint.MaxValue, ULSCat.msoulscat_WSS_Monitoring, SPMonitoredScope.TraceSeverityToULSTraceSeverity(traceLevel), name, true, true, true, null, monitors)
		{
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x0023FC24 File Offset: 0x0023DE24
		internal SPMonitoredScope(bool clearCorrelationId, string name, TraceSeverity severity, params ISPScopedPerformanceMonitor[] monitors)
			: this(clearCorrelationId, uint.MaxValue, ULSCat.msoulscat_WSS_Monitoring, SPMonitoredScope.TraceSeverityToULSTraceSeverity(severity), name, true, true, true, null, monitors)
		{
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x0023FC4C File Offset: 0x0023DE4C
		internal SPMonitoredScope(uint tagId, ULSCatBase category, TraceSeverity severity, string name, params ISPScopedPerformanceMonitor[] monitors)
			: this(false, tagId, category, SPMonitoredScope.TraceSeverityToULSTraceSeverity(severity), name, true, true, true, null, monitors)
		{
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x0023FC70 File Offset: 0x0023DE70
		internal SPMonitoredScope(bool clearCorrelationId, ULSCatBase category, TraceSeverity severity, string name, bool autoAddCounters, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
			: this(clearCorrelationId, TaggingUtilities.ReserveTag(7193797U), category, SPMonitoredScope.TraceSeverityToULSTraceSeverity(severity), name, autoAddCounters, shouldTraceStart, disposeChildren, parentScope, monitors)
		{
		}

		// Token: 0x060049A2 RID: 18850 RVA: 0x0023FCA4 File Offset: 0x0023DEA4
		internal SPMonitoredScope(bool clearCorrelationId, uint tagId, ULSCatBase category, ULSTraceLevel traceLevel, string name, bool autoAddCounters, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
			: this(clearCorrelationId, 0U, tagId, category, traceLevel, name, autoAddCounters, shouldTraceStart, disposeChildren, parentScope, monitors)
		{
		}

		// Token: 0x060049A3 RID: 18851 RVA: 0x0023FCCC File Offset: 0x0023DECC
		internal SPMonitoredScope(bool clearCorrelationId, uint maximumExecutionTime, uint tagId, ULSCatBase category, ULSTraceLevel traceLevel, string name, bool autoAddCounters, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
		{
			if (disposeChildren)
			{
				this.m_Children = new ConcurrentQueue<SPMonitoredScope>();
			}
			if (clearCorrelationId && SPThreadContext.GetWithoutCreating<SPMonitoredScope>() == null)
			{
				SPMonitoredScope.ClearThreadContext();
			}
			this.m_Name = (string.IsNullOrEmpty(name) ? string.Empty : name);
			this.m_TraceLevel = traceLevel;
			this.m_ThreadId = Thread.CurrentThread.ManagedThreadId;
			this.m_Category = category;
			this.m_TagId = tagId;
			this.m_ShouldTraceThis = ULS.ShouldTrace(this.Category, this.TraceLevel);
			this.m_disposeChildren = disposeChildren;
			this.PushParent(parentScope);
			if (shouldTraceStart || this.ShouldTrace)
			{
				if (this.m_CorrelationVector == null)
				{
					this.m_CorrelationVector = SPMonitoredScope.GenerateCorrelationVector(this.Id);
					ULS.SendTraceTag(24928605U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Generated correlation vector: {0}", new object[] { this.m_CorrelationVector });
				}
				string text = ((this.Parent != null) ? this.Parent.Name : "None");
				ULS.SendTraceTag(this.GetTagId(TaggingUtilities.ReserveTag(1851880305U)), this.Category, this.TraceLevel, "Entering Monitored Scope ({0}). Parent={1}", new object[] { this.Name, text });
			}
			if (monitors != null)
			{
				foreach (ISPScopedPerformanceMonitor ispscopedPerformanceMonitor in monitors)
				{
					ispscopedPerformanceMonitor.GetType();
					this.m_Monitors[ispscopedPerformanceMonitor.GetType()] = ispscopedPerformanceMonitor;
					if (ispscopedPerformanceMonitor.GetType() == typeof(SPExecutionTimeCounter))
					{
						this.m_ExecutionTime = ispscopedPerformanceMonitor as SPExecutionTimeCounter;
					}
					else if (ispscopedPerformanceMonitor.GetType() == typeof(SPCPUCycleCounter))
					{
						this.m_CPUCycleCounter = ispscopedPerformanceMonitor as SPCPUCycleCounter;
					}
					else if (ispscopedPerformanceMonitor.GetType() == typeof(SPMemoryCounter))
					{
						this.m_MemoryCounter = ispscopedPerformanceMonitor as SPMemoryCounter;
					}
					else if (ispscopedPerformanceMonitor.GetType() == typeof(SPSqlQueryCounter))
					{
						this.m_SqlQueryCounter = ispscopedPerformanceMonitor as SPSqlQueryCounter;
					}
				}
			}
			if (autoAddCounters)
			{
				if (this.m_ExecutionTime == null)
				{
					this.m_Monitors[typeof(SPExecutionTimeCounter)] = (this.m_ExecutionTime = new SPExecutionTimeCounter(100U));
				}
				if (this.m_CPUCycleCounter == null)
				{
					this.m_Monitors[typeof(SPCPUCycleCounter)] = (this.m_CPUCycleCounter = new SPCPUCycleCounter(CpuFrequency.CyclesFromMilliseconds(50L)));
				}
				if (this.m_SqlQueryCounter == null)
				{
					this.m_Monitors[typeof(SPSqlQueryCounter)] = (this.m_SqlQueryCounter = new SPSqlQueryCounter(5));
				}
				if (ManagedMemoryCounting.IsManagedMemoryCountingEnabled && this.m_MemoryCounter == null)
				{
					this.m_Monitors[typeof(SPMemoryCounter)] = (this.m_MemoryCounter = new SPMemoryCounter());
				}
			}
			if (this.m_CPUCycleCounter != null)
			{
				this.m_CPUCycleCounter.OwnerScope = this;
			}
			if (this.m_MemoryCounter != null)
			{
				this.m_MemoryCounter.OwnerScope = this;
			}
			if (this.m_ExecutionTime != null && maximumExecutionTime != 0U)
			{
				this.m_ExecutionTime.MaximumValue = maximumExecutionTime;
			}
			SPMonitoredScope.s_GlobalCurrentScopes[this.Id] = this;
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
		}

		// Token: 0x060049A4 RID: 18852 RVA: 0x00240015 File Offset: 0x0023E215
		public SPMonitoredScope(string name)
			: this(name, TraceSeverity.Verbose, null)
		{
		}

		// Token: 0x060049A5 RID: 18853 RVA: 0x00240024 File Offset: 0x0023E224
		[Conditional("DEBUG")]
		internal void WriteNestedDebugSpewToConsole(string value)
		{
			if (SPThreadContext.Items["WRITE_SCOPES_TO_CONSOLE"] != null)
			{
				for (int i = 0; i < this.m_NestingLevel - 1; i++)
				{
					Console.Write("  ");
				}
				Console.WriteLine(value);
			}
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x00240068 File Offset: 0x0023E268
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		public T GetMonitor<T>() where T : ISPScopedPerformanceMonitor
		{
			ISPScopedPerformanceMonitor ispscopedPerformanceMonitor;
			if (this.m_Monitors.TryGetValue(typeof(T), out ispscopedPerformanceMonitor))
			{
				return (T)((object)ispscopedPerformanceMonitor);
			}
			return default(T);
		}

		// Token: 0x060049A7 RID: 18855 RVA: 0x0024009E File Offset: 0x0023E29E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		public T GetMonitorRecursive<T>() where T : ISPScopedPerformanceMonitor
		{
			return SPMonitoredScope.GetMonitorRecursive<T>(this);
		}

		// Token: 0x060049A8 RID: 18856 RVA: 0x002400A8 File Offset: 0x0023E2A8
		private static T GetMonitorRecursive<T>(SPMonitoredScope scope) where T : ISPScopedPerformanceMonitor
		{
			if (scope == null)
			{
				return default(T);
			}
			T monitor = scope.GetMonitor<T>();
			if (monitor != null)
			{
				return monitor;
			}
			return SPMonitoredScope.GetMonitorRecursive<T>(scope.Parent);
		}

		// Token: 0x060049A9 RID: 18857 RVA: 0x002400DE File Offset: 0x0023E2DE
		internal static T GetScopeRecursive<T>(SPMonitoredScope scope) where T : SPMonitoredScope
		{
			while (scope != null && !(scope is T))
			{
				scope = scope.Parent;
			}
			return scope as T;
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x00240100 File Offset: 0x0023E300
		internal static Guid CreateUlsCorrelationId(bool markDebug = false)
		{
			return CorrelationId.NewCorrelationGuid(SPFarm.RegistryEncodedFarmId, SPServer.RegistryEncodedServerId, markDebug);
		}

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x060049AB RID: 18859 RVA: 0x00240114 File Offset: 0x0023E314
		public static SPMonitoredScope Current
		{
			get
			{
				SPMonitoredScope withoutCreating = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
				if (withoutCreating == null)
				{
					Guid guid = ULS.CorrelationGetVisibleID();
					if (guid != Guid.Empty)
					{
						SPMonitoredScope.s_GlobalCurrentScopes.TryGetValue(guid, out withoutCreating);
					}
				}
				return withoutCreating;
			}
		}

		// Token: 0x060049AC RID: 18860 RVA: 0x0024014C File Offset: 0x0023E34C
		internal static SPMonitoredScope GetCurrentNotLike(string name)
		{
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			while (spmonitoredScope != null && spmonitoredScope.Name.Contains(name))
			{
				spmonitoredScope = spmonitoredScope.Parent;
			}
			return spmonitoredScope;
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x0024017A File Offset: 0x0023E37A
		internal static void SetNullChildrenReferencesOnDispose(bool flag)
		{
			if (flag)
			{
				SPThreadContext.Items["NULL_CHILDREN_REFERENCES_ON_DISPOSE"] = true;
				return;
			}
			SPThreadContext.Items["NULL_CHILDREN_REFERENCES_ON_DISPOSE"] = null;
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x002401A5 File Offset: 0x0023E3A5
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060049AF RID: 18863 RVA: 0x002401B0 File Offset: 0x0023E3B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void Dispose(bool disposing)
		{
			if (this.Disposed)
			{
				return;
			}
			ULS.SendTraceTag(20484832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} dispose is starting", new object[] { this.Name });
			this.OnDisposing();
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
			ULS.SendTraceTag(20484833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} dispose is completing", new object[] { this.Name });
		}

		// Token: 0x060049B0 RID: 18864 RVA: 0x00240229 File Offset: 0x0023E429
		internal virtual IList<KeyValuePair<string, object>> GetNVPMonitorValues()
		{
			if (this.m_NVPValues != null)
			{
				return this.m_NVPValues;
			}
			this.m_NVPValues = this.GetNVPValueFromMonitors(this.Monitors);
			return this.m_NVPValues;
		}

		// Token: 0x060049B1 RID: 18865 RVA: 0x00240254 File Offset: 0x0023E454
		internal uint GetTagId(uint alternateTag)
		{
			uint num = alternateTag;
			if (this.TagId == 0U)
			{
				num = alternateTag;
			}
			else if (4294967295U != this.TagId)
			{
				num = this.TagId;
			}
			return num;
		}

		// Token: 0x060049B2 RID: 18866 RVA: 0x00240280 File Offset: 0x0023E480
		internal static ULSTraceLevel TraceSeverityToULSTraceSeverity(TraceSeverity traceSeverity)
		{
			return SPDiagnosticsService.TraceSeverityToULSTraceSeverity(traceSeverity);
		}

		// Token: 0x060049B3 RID: 18867 RVA: 0x00240288 File Offset: 0x0023E488
		private IList<KeyValuePair<string, object>> GetNVPValueFromMonitors(IEnumerable<ISPPerformanceMonitor> monitors)
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>(5);
			foreach (ISPPerformanceMonitor ispperformanceMonitor in monitors)
			{
				ISupportNameValuePairsSerialization supportNameValuePairsSerialization = ispperformanceMonitor as ISupportNameValuePairsSerialization;
				if (supportNameValuePairsSerialization != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in supportNameValuePairsSerialization.NameValuePairs)
					{
						list.Add(keyValuePair);
					}
				}
			}
			return list;
		}

		// Token: 0x060049B4 RID: 18868 RVA: 0x00240324 File Offset: 0x0023E524
		private void PushParent(SPMonitoredScope specificParent)
		{
			if (specificParent != null)
			{
				this.m_Parent = specificParent;
			}
			else
			{
				this.m_Parent = SPMonitoredScope.Current;
			}
			if (this.m_Parent != null)
			{
				object obj = SPThreadContext.Get("ScopeId");
				this.m_ScopeId = ((obj == null) ? SPMonitoredScope.CreateScopeId() : (Convert.ToInt64(obj, CultureInfo.InvariantCulture) + 1L));
				if (this.m_Parent.m_Children != null && (this.ScopeId & 1048575L) < 10000L && this.m_Parent.m_Children.Count < 5000)
				{
					this.m_Parent.m_Children.Enqueue(this);
				}
				this.m_NestingLevel = this.m_Parent.m_NestingLevel + 1;
				this.Id = this.m_Parent.Id;
				this.m_CorrelationVector = this.m_Parent.m_CorrelationVector;
				this.m_ParentScopeId = this.m_Parent.ScopeId;
				this.IsDeveloperDashboardEnabled = this.Parent.IsDeveloperDashboardEnabled;
				if (this.ThreadId != this.m_Parent.ThreadId)
				{
					ULS.SendTraceTag(this.GetTagId(TaggingUtilities.ReserveTag(291037U)), this.Category, ULSTraceLevel.Verbose, "MonitoredScope {0} is created in new Thread {1} where the parent {2} is on {3}", new object[]
					{
						this.Name,
						this.ThreadId,
						this.m_Parent.Name,
						this.m_Parent.ThreadId
					});
				}
			}
			else
			{
				this.Id = SPMonitoredScope.CreateUlsCorrelationId(false);
				this.IsDeveloperDashboardEnabled = DeveloperDashboard.IsEnabled;
				this.m_ScopeId = SPMonitoredScope.CreateScopeId();
				this.m_ParentScopeId = -1L;
			}
			this.SetScopeInContext(this);
			SPThreadContext.Set("ScopeId", this.m_ScopeId);
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x002404E0 File Offset: 0x0023E6E0
		private void PopParent()
		{
			SPMonitoredScope spmonitoredScope = this.m_Parent;
			int num = 1000;
			while (spmonitoredScope != null && spmonitoredScope.Disposed && num-- > 0)
			{
				spmonitoredScope = spmonitoredScope.Parent;
			}
			this.SetScopeInContext(spmonitoredScope);
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x0024051D File Offset: 0x0023E71D
		private void SetScopeInContext(SPMonitoredScope scope)
		{
			SPThreadContext.Set<SPMonitoredScope>(scope);
		}

		// Token: 0x060049B7 RID: 18871 RVA: 0x002405C0 File Offset: 0x0023E7C0
		internal virtual void LogStatistics(IEnumerable<ISPPerformanceMonitor> monitors)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} LogStatistics is starting", new object[] { this.Name });
			bool flag = false;
			bool flag2 = false;
			foreach (ISPPerformanceMonitor ispperformanceMonitor in monitors)
			{
				ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
				if (!this.m_suppressEgregiousLogging)
				{
					ISPRTScopedPerformanceMonitor isprtscopedPerformanceMonitor = ispscopedPerformanceMonitor as ISPRTScopedPerformanceMonitor;
					if (isprtscopedPerformanceMonitor != null && isprtscopedPerformanceMonitor.ValueIsEgregious)
					{
						flag2 = true;
						flag = true;
						break;
					}
				}
				if (ispscopedPerformanceMonitor != null && ispscopedPerformanceMonitor.ValueIsExcessive)
				{
					flag = true;
					if (this.m_suppressEgregiousLogging)
					{
						break;
					}
				}
			}
			if (flag || this.ShouldTrace)
			{
				int managedThreadId = Thread.CurrentThread.ManagedThreadId;
				string text = string.Empty;
				string empty = string.Empty;
				if (this.m_CPUCycleCounter != null)
				{
					text = Convert.ToString(this.m_CPUCycleCounter.ValueInMS, CultureInfo.InvariantCulture);
				}
				string text2 = string.Empty;
				if (this.m_MemoryCounter != null && this.m_MemoryCounter.TotalBytes > 0L)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("; Managed Bytes=");
					stringBuilder.Append(this.m_MemoryCounter.ManagedBytes.ToString(CultureInfo.InvariantCulture));
					if (this.m_MemoryCounter.ManagedBytesLOH > 0L)
					{
						stringBuilder.Append(" [LOH Bytes=");
						stringBuilder.Append(this.m_MemoryCounter.ManagedBytesLOH.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append("]");
					}
					text2 = stringBuilder.ToString();
				}
				string text3 = ((this.Parent != null) ? this.Parent.Name : "None");
				ULS.SendTraceTag(this.GetTagId(TaggingUtilities.ReserveTag(1647602809U)), this.Category, flag ? ULSTraceLevel.High : this.TraceLevel, "Leaving Monitored Scope: ({0}) {1}; Parent={2}", new object[]
				{
					this.Name,
					string.Format(CultureInfo.InvariantCulture, "{0}={1}; CPU Milliseconds={2}{3}; {4}={5}", new object[]
					{
						(this.m_ExecutionTime != null) ? this.m_ExecutionTime.Name : string.Empty,
						(this.m_ExecutionTime != null) ? this.m_ExecutionTime.Value : string.Empty,
						text,
						text2,
						(this.m_SqlQueryCounter != null) ? this.m_SqlQueryCounter.Name : string.Empty,
						(this.m_SqlQueryCounter != null) ? this.m_SqlQueryCounter.Value : string.Empty
					}),
					text3
				});
			}
			if (flag && this.ShouldTraceMonitors)
			{
				foreach (ISPPerformanceMonitor ispperformanceMonitor2 in monitors)
				{
					ISPScopedPerformanceMonitor ispscopedPerformanceMonitor2 = (ISPScopedPerformanceMonitor)ispperformanceMonitor2;
					if (ispscopedPerformanceMonitor2 != null)
					{
						SPCPUCycleCounter spcpucycleCounter = ispscopedPerformanceMonitor2 as SPCPUCycleCounter;
						SPMemoryCounter spmemoryCounter = ispscopedPerformanceMonitor2 as SPMemoryCounter;
						if (spcpucycleCounter == null && spmemoryCounter == null)
						{
							string text4 = ((ispscopedPerformanceMonitor2.Value != null) ? Convert.ToString(ispscopedPerformanceMonitor2.Value, CultureInfo.InvariantCulture) : null);
							ULS.SendTraceTag(this.GetTagId(TaggingUtilities.ReserveTag(1851880307U)), this.Category, ispscopedPerformanceMonitor2.ValueIsExcessive ? ULSTraceLevel.High : this.TraceLevel, "____{0}={1}", new object[] { ispscopedPerformanceMonitor2.Name, text4 });
						}
						else if (spcpucycleCounter != null)
						{
							string text5 = string.Empty;
							text5 = Convert.ToString(spcpucycleCounter.ValueInMS, CultureInfo.InvariantCulture);
							ULS.SendTraceTag(this.GetTagId(TaggingUtilities.ReserveTag(4507458U)), this.Category, ispscopedPerformanceMonitor2.ValueIsExcessive ? ULSTraceLevel.High : this.TraceLevel, "____{0}={1}", new object[] { "CPU Milliseconds", text5 });
						}
						else if (spmemoryCounter != null)
						{
							uint num = TaggingUtilities.ReserveTag(7439114U);
							ULS.SendTraceTag(this.GetTagId(num), this.Category, ispscopedPerformanceMonitor2.ValueIsExcessive ? ULSTraceLevel.High : this.TraceLevel, "____{0}={1}", new object[]
							{
								"Managed Bytes",
								spmemoryCounter.ManagedBytes.ToString(CultureInfo.InvariantCulture)
							});
							if (spmemoryCounter.ManagedBytesLOH > 0L)
							{
								uint num2 = TaggingUtilities.ReserveTag(7439115U);
								ULS.SendTraceTag(this.GetTagId(num2), this.Category, ispscopedPerformanceMonitor2.ValueIsExcessive ? ULSTraceLevel.High : this.TraceLevel, "____{0}={1}", new object[]
								{
									"Managed Bytes LOH",
									spmemoryCounter.ManagedBytesLOH.ToString(CultureInfo.InvariantCulture)
								});
							}
						}
					}
				}
			}
			if (flag2)
			{
				bool flag3 = false;
				for (SPMonitoredScope spmonitoredScope = this.Parent; spmonitoredScope != null; spmonitoredScope = spmonitoredScope.Parent)
				{
					if (spmonitoredScope is SPRequestUsageMonitoredScope)
					{
						flag3 = true;
					}
					spmonitoredScope.m_suppressEgregiousLogging = true;
				}
				if (flag3)
				{
					ULS.SendTraceTag(8761367U, this.Category, ULSTraceLevel.Verbose, "Scope is egregious", new object[] { this.Name });
					SPRecursionGuard.Execute("EgregiousMonitoredScope.WriteLog", delegate
					{
						EgregiousMonitoredScope egregiousMonitoredScope = new EgregiousMonitoredScope(this.Name, (this.Parent == null) ? null : this.Parent.Name, (this.m_ExecutionTime == null) ? (-1L) : Convert.ToInt64(this.m_ExecutionTime.Value, CultureInfo.InvariantCulture), (this.m_CPUCycleCounter == null) ? (-1L) : Convert.ToInt64(this.m_CPUCycleCounter.ValueInMS, CultureInfo.InvariantCulture), (this.m_SqlQueryCounter == null) ? (-1) : Convert.ToInt32(this.m_SqlQueryCounter.Value, CultureInfo.InvariantCulture));
						SPSimpleUsageEventLog.WriteLog(egregiousMonitoredScope);
					});
				}
			}
			ULS.SendTraceTag(20484834U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} LogStatistics is completing", new object[] { this.Name });
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x00240B58 File Offset: 0x0023ED58
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void OnDisposing()
		{
			if (this.m_disposeChildren && this.Children != null)
			{
				foreach (SPMonitoredScope spmonitoredScope in this.Children)
				{
					if (spmonitoredScope != null)
					{
						spmonitoredScope.Dispose();
					}
				}
				try
				{
					if (SPThreadContext.Items["NULL_CHILDREN_REFERENCES_ON_DISPOSE"] != null)
					{
						this.m_Children = new ConcurrentQueue<SPMonitoredScope>();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9311453U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Exception thrown while calling SPThreadContext.Items: {0}", new object[] { ex.ToString() });
				}
			}
			IEnumerable<ISPPerformanceMonitor> monitors = this.Monitors;
			foreach (ISPPerformanceMonitor ispperformanceMonitor in monitors)
			{
				ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
				if (ispscopedPerformanceMonitor != null)
				{
					ispscopedPerformanceMonitor.Dispose();
				}
			}
			this.PopParent();
			this.LogStatistics(monitors);
			if (this.Parent == null)
			{
				SPMonitoredScope spmonitoredScope2;
				SPMonitoredScope.s_GlobalCurrentScopes.TryRemove(this.Id, out spmonitoredScope2);
				if (!(SPMonitoredScope.s_LastCheckCacheTimeUtc.AddMinutes(10.0) < DateTime.UtcNow))
				{
					goto IL_0299;
				}
				SPMonitoredScope.s_LastCheckCacheTimeUtc = DateTime.UtcNow;
				if (SPMonitoredScope.s_GlobalCurrentScopes.Count <= 500)
				{
					goto IL_0299;
				}
				ULS.SendTraceTag(291038U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "We have large number of cached request scopes. We might have a leak here. The total count of scopes is {0} ", new object[] { SPMonitoredScope.s_GlobalCurrentScopes.Count });
				Dictionary<Guid, SPMonitoredScope> dictionary = new Dictionary<Guid, SPMonitoredScope>();
				DateTime dateTime = DateTime.Now.AddMinutes(-10.0);
				foreach (KeyValuePair<Guid, SPMonitoredScope> keyValuePair in SPMonitoredScope.s_GlobalCurrentScopes)
				{
					if (keyValuePair.Value.m_ExecutionTime.StartTime <= dateTime)
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				int num = 0;
				using (Dictionary<Guid, SPMonitoredScope>.KeyCollection.Enumerator enumerator4 = dictionary.Keys.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						Guid guid = enumerator4.Current;
						SPMonitoredScope spmonitoredScope3;
						bool flag = SPMonitoredScope.s_GlobalCurrentScopes.TryRemove(guid, out spmonitoredScope3);
						if (flag && spmonitoredScope3 != null && num++ < 5)
						{
							ULS.SendTraceTag(291039U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Request Scope {0} with correlation id {1} was cleared ", new object[] { spmonitoredScope3.Name, spmonitoredScope3.Id });
						}
					}
					goto IL_0299;
				}
			}
			SPMonitoredScope.s_GlobalCurrentScopes[this.Id] = this.Parent;
			IL_0299:
			this.m_NVPValues = this.GetNVPValueFromMonitors(monitors);
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(this);
			this.m_Parent = null;
			this.Disposed = true;
		}

		// Token: 0x060049B9 RID: 18873 RVA: 0x00240E64 File Offset: 0x0023F064
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		protected T AddMonitor<T>(T monitor) where T : ISPScopedPerformanceMonitor
		{
			if (monitor == null)
			{
				throw new ArgumentNullException("monitor");
			}
			lock (this.m_Monitors)
			{
				this.m_Monitors[typeof(T)] = monitor;
			}
			return monitor;
		}

		// Token: 0x060049BA RID: 18874 RVA: 0x00240ED0 File Offset: 0x0023F0D0
		internal static CorrelationVector GenerateCorrelationVector(Guid correlationid)
		{
			try
			{
				string text = Convert.ToBase64String(correlationid.ToByteArray()).Substring(0, 22);
				CorrelationVector correlationVector;
				if (CorrelationVector.TryParse(text + ".0", out correlationVector))
				{
					return correlationVector;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24928606U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Exception thrown while parsing vector generated off of correlation id {0}: {1}", new object[] { correlationid, ex });
			}
			ULS.SendTraceTag(24928607U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Failed to generate vector off of correlation id {0}, generating new vector", new object[] { correlationid });
			return new CorrelationVector();
		}

		// Token: 0x060049BB RID: 18875 RVA: 0x00240F80 File Offset: 0x0023F180
		private static long CreateScopeId()
		{
			byte[] array = Guid.NewGuid().ToByteArray();
			long num = (Convert.ToInt64(array[0]) << 52) + (Convert.ToInt64(array[1]) << 44) + (Convert.ToInt64(array[2]) << 36) + (Convert.ToInt64(array[3]) << 28) + (Convert.ToInt64(array[4]) << 20);
			return num & 9007199254740991L;
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x00240FE4 File Offset: 0x0023F1E4
		private static void ClearThreadContext()
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (guid != Guid.Empty)
			{
				SPMonitoredScope spmonitoredScope;
				SPMonitoredScope.s_GlobalCurrentScopes.TryRemove(guid, out spmonitoredScope);
				SPMonitoredScope.ClearCorrelationIds();
			}
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x00241018 File Offset: 0x0023F218
		internal static Stack<Guid> SaveAndClearCorrelationIdOnThread()
		{
			Stack<Guid> stack = new Stack<Guid>();
			int num = 100;
			while (0 < num--)
			{
				Guid guid = ULS.CorrelationGet();
				if (guid == Guid.Empty)
				{
					break;
				}
				stack.Push(guid);
				ULS.CorrelationEnd();
			}
			return stack;
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x00241058 File Offset: 0x0023F258
		internal static void RestoreSavedCorrelationIds(Stack<Guid> correlationIds)
		{
			if (correlationIds == null)
			{
				return;
			}
			SPMonitoredScope.ClearCorrelationIds();
			while (correlationIds.Count > 0)
			{
				ULS.CorrelationStart(correlationIds.Pop());
			}
		}

		// Token: 0x060049BF RID: 18879 RVA: 0x0024107C File Offset: 0x0023F27C
		internal static void ClearCorrelationIds()
		{
			int num = 100;
			while (ULS.CorrelationGet() != Guid.Empty && num-- > 0)
			{
				ULS.CorrelationEnd();
			}
		}

		// Token: 0x04002DE9 RID: 11753
		private ULSTraceLevel m_TraceLevel;

		// Token: 0x04002DEA RID: 11754
		private uint m_TagId;

		// Token: 0x04002DEB RID: 11755
		private ULSCatBase m_Category;

		// Token: 0x04002DEC RID: 11756
		private ConcurrentDictionary<Type, ISPScopedPerformanceMonitor> m_Monitors = new ConcurrentDictionary<Type, ISPScopedPerformanceMonitor>(4, 8);

		// Token: 0x04002DED RID: 11757
		private SPMonitoredScope m_Parent;

		// Token: 0x04002DEE RID: 11758
		private bool m_disposeChildren;

		// Token: 0x04002DEF RID: 11759
		private bool m_suppressEgregiousLogging;

		// Token: 0x04002DF0 RID: 11760
		private ConcurrentQueue<SPMonitoredScope> m_Children;

		// Token: 0x04002DF1 RID: 11761
		internal SPExecutionTimeCounter m_ExecutionTime;

		// Token: 0x04002DF2 RID: 11762
		internal SPCPUCycleCounter m_CPUCycleCounter;

		// Token: 0x04002DF3 RID: 11763
		internal SPMemoryCounter m_MemoryCounter;

		// Token: 0x04002DF4 RID: 11764
		internal SPSqlQueryCounter m_SqlQueryCounter;

		// Token: 0x04002DF5 RID: 11765
		private string m_Name;

		// Token: 0x04002DF6 RID: 11766
		private bool m_Disposed;

		// Token: 0x04002DF7 RID: 11767
		private int m_NestingLevel;

		// Token: 0x04002DF8 RID: 11768
		private bool m_ShouldTraceThis;

		// Token: 0x04002DF9 RID: 11769
		private long m_ScopeId;

		// Token: 0x04002DFA RID: 11770
		private int m_ThreadId;

		// Token: 0x04002DFB RID: 11771
		private long m_ParentScopeId;

		// Token: 0x04002DFC RID: 11772
		private Guid m_Id;

		// Token: 0x04002DFD RID: 11773
		private CorrelationVector m_CorrelationVector;

		// Token: 0x04002DFE RID: 11774
		private IList<KeyValuePair<string, object>> m_NVPValues;

		// Token: 0x04002DFF RID: 11775
		internal static string LocalMachine = Environment.MachineName;

		// Token: 0x04002E00 RID: 11776
		internal static ConcurrentDictionary<Guid, SPMonitoredScope> s_GlobalCurrentScopes = new ConcurrentDictionary<Guid, SPMonitoredScope>();

		// Token: 0x04002E01 RID: 11777
		internal static DateTime s_LastCheckCacheTimeUtc = DateTime.UtcNow;
	}
}
