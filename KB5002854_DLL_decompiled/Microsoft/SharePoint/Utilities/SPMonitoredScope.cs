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

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType(Internal = true)]
public class SPMonitoredScope : IDisposable
{
	private ULSTraceLevel m_TraceLevel;

	private uint m_TagId;

	private ULSCatBase m_Category;

	private ConcurrentDictionary<Type, ISPScopedPerformanceMonitor> m_Monitors = new ConcurrentDictionary<Type, ISPScopedPerformanceMonitor>(4, 8);

	private SPMonitoredScope m_Parent;

	private bool m_disposeChildren;

	private bool m_suppressEgregiousLogging;

	private ConcurrentQueue<SPMonitoredScope> m_Children;

	internal SPExecutionTimeCounter m_ExecutionTime;

	internal SPCPUCycleCounter m_CPUCycleCounter;

	internal SPMemoryCounter m_MemoryCounter;

	internal SPSqlQueryCounter m_SqlQueryCounter;

	private string m_Name;

	private bool m_Disposed;

	private int m_NestingLevel;

	private bool m_ShouldTraceThis;

	private long m_ScopeId;

	private int m_ThreadId;

	private long m_ParentScopeId;

	private Guid m_Id;

	private CorrelationVector m_CorrelationVector;

	private IList<KeyValuePair<string, object>> m_NVPValues;

	internal static string LocalMachine = Environment.MachineName;

	internal static ConcurrentDictionary<Guid, SPMonitoredScope> s_GlobalCurrentScopes = new ConcurrentDictionary<Guid, SPMonitoredScope>();

	internal static DateTime s_LastCheckCacheTimeUtc = DateTime.UtcNow;

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			if (m_Id != Guid.Empty)
			{
				s_GlobalCurrentScopes.TryRemove(m_Id, out var _);
			}
			m_Id = value;
			if (m_Id != Guid.Empty)
			{
				s_GlobalCurrentScopes[m_Id] = this;
			}
		}
	}

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = (string.IsNullOrEmpty(value) ? string.Empty : value);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	public IEnumerable<ISPPerformanceMonitor> Monitors => m_Monitors.Values;

	public SPMonitoredScope Parent => m_Parent;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	public IEnumerable<SPMonitoredScope> Children => m_Children;

	public long ScopeId => m_ScopeId;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public long ParentScopeId
	{
		get
		{
			return m_ParentScopeId;
		}
		set
		{
			m_ParentScopeId = value;
		}
	}

	internal int ThreadId => m_ThreadId;

	internal bool Disposed
	{
		get
		{
			return m_Disposed;
		}
		set
		{
			m_Disposed = value;
		}
	}

	public bool IsDeveloperDashboardEnabled { get; internal set; }

	internal ULSTraceLevel TraceLevel
	{
		get
		{
			return m_TraceLevel;
		}
		set
		{
			m_TraceLevel = value;
		}
	}

	internal ULSCatBase Category => m_Category;

	internal uint TagId => m_TagId;

	protected internal bool ShouldTrace
	{
		get
		{
			return m_ShouldTraceThis;
		}
		set
		{
			m_ShouldTraceThis = value;
		}
	}

	internal bool ShouldTraceMonitors => ULS.ShouldTrace(ULSCat.msoulscat_WSS_Monitoring, m_TraceLevel);

	internal CorrelationVector Vector
	{
		get
		{
			return m_CorrelationVector;
		}
		set
		{
			m_CorrelationVector = value;
		}
	}

	public static SPMonitoredScope Current
	{
		get
		{
			SPMonitoredScope value = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
			if (value == null)
			{
				Guid guid = ULS.CorrelationGetVisibleID();
				if (guid != Guid.Empty)
				{
					s_GlobalCurrentScopes.TryGetValue(guid, out value);
				}
			}
			return value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: this(name, TraceSeverity.Verbose, monitors)
	{
		m_ExecutionTime.MaximumValue = maximumExecutionTime;
	}

	internal SPMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: this(clearCorrelationId, uint.MaxValue, ULSCat.msoulscat_WSS_Monitoring, TraceSeverityToULSTraceSeverity(TraceSeverity.Verbose), name, autoAddCounters: true, shouldTraceStart: true, disposeChildren: true, null, monitors)
	{
		m_ExecutionTime.MaximumValue = maximumExecutionTime;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: this(clearCorrelationId: false, uint.MaxValue, ULSCat.msoulscat_WSS_Monitoring, TraceSeverityToULSTraceSeverity(traceLevel), name, autoAddCounters: true, shouldTraceStart: true, disposeChildren: true, null, monitors)
	{
	}

	internal SPMonitoredScope(bool clearCorrelationId, string name, TraceSeverity severity, params ISPScopedPerformanceMonitor[] monitors)
		: this(clearCorrelationId, uint.MaxValue, ULSCat.msoulscat_WSS_Monitoring, TraceSeverityToULSTraceSeverity(severity), name, autoAddCounters: true, shouldTraceStart: true, disposeChildren: true, null, monitors)
	{
	}

	internal SPMonitoredScope(uint tagId, ULSCatBase category, TraceSeverity severity, string name, params ISPScopedPerformanceMonitor[] monitors)
		: this(clearCorrelationId: false, tagId, category, TraceSeverityToULSTraceSeverity(severity), name, autoAddCounters: true, shouldTraceStart: true, disposeChildren: true, null, monitors)
	{
	}

	internal SPMonitoredScope(bool clearCorrelationId, ULSCatBase category, TraceSeverity severity, string name, bool autoAddCounters, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
		: this(clearCorrelationId, TaggingUtilities.ReserveTag(7193797u), category, TraceSeverityToULSTraceSeverity(severity), name, autoAddCounters, shouldTraceStart, disposeChildren, parentScope, monitors)
	{
	}

	internal SPMonitoredScope(bool clearCorrelationId, uint tagId, ULSCatBase category, ULSTraceLevel traceLevel, string name, bool autoAddCounters, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
		: this(clearCorrelationId, 0u, tagId, category, traceLevel, name, autoAddCounters, shouldTraceStart, disposeChildren, parentScope, monitors)
	{
	}

	internal SPMonitoredScope(bool clearCorrelationId, uint maximumExecutionTime, uint tagId, ULSCatBase category, ULSTraceLevel traceLevel, string name, bool autoAddCounters, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
	{
		if (disposeChildren)
		{
			m_Children = new ConcurrentQueue<SPMonitoredScope>();
		}
		if (clearCorrelationId && SPThreadContext.GetWithoutCreating<SPMonitoredScope>() == null)
		{
			ClearThreadContext();
		}
		m_Name = (string.IsNullOrEmpty(name) ? string.Empty : name);
		m_TraceLevel = traceLevel;
		m_ThreadId = Thread.CurrentThread.ManagedThreadId;
		m_Category = category;
		m_TagId = tagId;
		m_ShouldTraceThis = ULS.ShouldTrace(Category, TraceLevel);
		m_disposeChildren = disposeChildren;
		PushParent(parentScope);
		if (shouldTraceStart || ShouldTrace)
		{
			if (m_CorrelationVector == null)
			{
				m_CorrelationVector = GenerateCorrelationVector(Id);
				ULS.SendTraceTag(24928605u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.VerboseEx, "Generated correlation vector: {0}", m_CorrelationVector);
			}
			string text = ((Parent != null) ? Parent.Name : "None");
			ULS.SendTraceTag(GetTagId(TaggingUtilities.ReserveTag(1851880305u)), Category, TraceLevel, "Entering Monitored Scope ({0}). Parent={1}", Name, text);
		}
		if (monitors != null)
		{
			foreach (ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor in monitors)
			{
				iSPScopedPerformanceMonitor.GetType();
				m_Monitors[iSPScopedPerformanceMonitor.GetType()] = iSPScopedPerformanceMonitor;
				if (iSPScopedPerformanceMonitor.GetType() == typeof(SPExecutionTimeCounter))
				{
					m_ExecutionTime = iSPScopedPerformanceMonitor as SPExecutionTimeCounter;
				}
				else if (iSPScopedPerformanceMonitor.GetType() == typeof(SPCPUCycleCounter))
				{
					m_CPUCycleCounter = iSPScopedPerformanceMonitor as SPCPUCycleCounter;
				}
				else if (iSPScopedPerformanceMonitor.GetType() == typeof(SPMemoryCounter))
				{
					m_MemoryCounter = iSPScopedPerformanceMonitor as SPMemoryCounter;
				}
				else if (iSPScopedPerformanceMonitor.GetType() == typeof(SPSqlQueryCounter))
				{
					m_SqlQueryCounter = iSPScopedPerformanceMonitor as SPSqlQueryCounter;
				}
			}
		}
		if (autoAddCounters)
		{
			if (m_ExecutionTime == null)
			{
				m_Monitors[typeof(SPExecutionTimeCounter)] = (m_ExecutionTime = new SPExecutionTimeCounter(100u));
			}
			if (m_CPUCycleCounter == null)
			{
				m_Monitors[typeof(SPCPUCycleCounter)] = (m_CPUCycleCounter = new SPCPUCycleCounter(CpuFrequency.CyclesFromMilliseconds(50L)));
			}
			if (m_SqlQueryCounter == null)
			{
				m_Monitors[typeof(SPSqlQueryCounter)] = (m_SqlQueryCounter = new SPSqlQueryCounter(5));
			}
			if (ManagedMemoryCounting.IsManagedMemoryCountingEnabled && m_MemoryCounter == null)
			{
				m_Monitors[typeof(SPMemoryCounter)] = (m_MemoryCounter = new SPMemoryCounter());
			}
		}
		if (m_CPUCycleCounter != null)
		{
			m_CPUCycleCounter.OwnerScope = this;
		}
		if (m_MemoryCounter != null)
		{
			m_MemoryCounter.OwnerScope = this;
		}
		if (m_ExecutionTime != null && maximumExecutionTime != 0)
		{
			m_ExecutionTime.MaximumValue = maximumExecutionTime;
		}
		s_GlobalCurrentScopes[Id] = this;
		SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
	}

	public SPMonitoredScope(string name)
		: this(name, TraceSeverity.Verbose, (ISPScopedPerformanceMonitor[])null)
	{
	}

	[Conditional("DEBUG")]
	internal void WriteNestedDebugSpewToConsole(string value)
	{
		if (SPThreadContext.Items["WRITE_SCOPES_TO_CONSOLE"] != null)
		{
			for (int i = 0; i < m_NestingLevel - 1; i++)
			{
				Console.Write("  ");
			}
			Console.WriteLine(value);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	public T GetMonitor<T>() where T : ISPScopedPerformanceMonitor
	{
		if (m_Monitors.TryGetValue(typeof(T), out var value))
		{
			return (T)value;
		}
		return default(T);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	public T GetMonitorRecursive<T>() where T : ISPScopedPerformanceMonitor
	{
		return GetMonitorRecursive<T>(this);
	}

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
		return GetMonitorRecursive<T>(scope.Parent);
	}

	internal static T GetScopeRecursive<T>(SPMonitoredScope scope) where T : SPMonitoredScope
	{
		while (scope != null && !(scope is T))
		{
			scope = scope.Parent;
		}
		return scope as T;
	}

	internal static Guid CreateUlsCorrelationId(bool markDebug = false)
	{
		return CorrelationId.NewCorrelationGuid(SPFarm.RegistryEncodedFarmId, SPServer.RegistryEncodedServerId, markDebug);
	}

	internal static SPMonitoredScope GetCurrentNotLike(string name)
	{
		SPMonitoredScope sPMonitoredScope = Current;
		while (sPMonitoredScope != null && sPMonitoredScope.Name.Contains(name))
		{
			sPMonitoredScope = sPMonitoredScope.Parent;
		}
		return sPMonitoredScope;
	}

	internal static void SetNullChildrenReferencesOnDispose(bool flag)
	{
		if (flag)
		{
			SPThreadContext.Items["NULL_CHILDREN_REFERENCES_ON_DISPOSE"] = true;
		}
		else
		{
			SPThreadContext.Items["NULL_CHILDREN_REFERENCES_ON_DISPOSE"] = null;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void Dispose(bool disposing)
	{
		if (!Disposed)
		{
			ULS.SendTraceTag(20484832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} dispose is starting", Name);
			OnDisposing();
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
			ULS.SendTraceTag(20484833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} dispose is completing", Name);
		}
	}

	internal virtual IList<KeyValuePair<string, object>> GetNVPMonitorValues()
	{
		if (m_NVPValues != null)
		{
			return m_NVPValues;
		}
		m_NVPValues = GetNVPValueFromMonitors(Monitors);
		return m_NVPValues;
	}

	internal uint GetTagId(uint alternateTag)
	{
		uint result = alternateTag;
		if (TagId == 0)
		{
			result = alternateTag;
		}
		else if (-1 != (int)TagId)
		{
			result = TagId;
		}
		return result;
	}

	internal static ULSTraceLevel TraceSeverityToULSTraceSeverity(TraceSeverity traceSeverity)
	{
		return SPDiagnosticsService.TraceSeverityToULSTraceSeverity(traceSeverity);
	}

	private IList<KeyValuePair<string, object>> GetNVPValueFromMonitors(IEnumerable<ISPPerformanceMonitor> monitors)
	{
		List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>(5);
		foreach (ISPPerformanceMonitor monitor in monitors)
		{
			if (!(monitor is ISupportNameValuePairsSerialization supportNameValuePairsSerialization))
			{
				continue;
			}
			foreach (KeyValuePair<string, object> nameValuePair in supportNameValuePairsSerialization.NameValuePairs)
			{
				list.Add(nameValuePair);
			}
		}
		return list;
	}

	private void PushParent(SPMonitoredScope specificParent)
	{
		if (specificParent != null)
		{
			m_Parent = specificParent;
		}
		else
		{
			m_Parent = Current;
		}
		if (m_Parent != null)
		{
			object obj = SPThreadContext.Get("ScopeId");
			m_ScopeId = ((obj == null) ? CreateScopeId() : (Convert.ToInt64(obj, CultureInfo.InvariantCulture) + 1));
			if (m_Parent.m_Children != null && (ScopeId & 0xFFFFF) < 10000 && m_Parent.m_Children.Count < 5000)
			{
				m_Parent.m_Children.Enqueue(this);
			}
			m_NestingLevel = m_Parent.m_NestingLevel + 1;
			Id = m_Parent.Id;
			m_CorrelationVector = m_Parent.m_CorrelationVector;
			m_ParentScopeId = m_Parent.ScopeId;
			IsDeveloperDashboardEnabled = Parent.IsDeveloperDashboardEnabled;
			if (ThreadId != m_Parent.ThreadId)
			{
				ULS.SendTraceTag(GetTagId(TaggingUtilities.ReserveTag(291037u)), Category, ULSTraceLevel.Verbose, "MonitoredScope {0} is created in new Thread {1} where the parent {2} is on {3}", Name, ThreadId, m_Parent.Name, m_Parent.ThreadId);
			}
		}
		else
		{
			Id = CreateUlsCorrelationId();
			IsDeveloperDashboardEnabled = DeveloperDashboard.IsEnabled;
			m_ScopeId = CreateScopeId();
			m_ParentScopeId = -1L;
		}
		SetScopeInContext(this);
		SPThreadContext.Set("ScopeId", m_ScopeId);
	}

	private void PopParent()
	{
		SPMonitoredScope parent = m_Parent;
		int num = 1000;
		while (parent != null && parent.Disposed && num-- > 0)
		{
			parent = parent.Parent;
		}
		SetScopeInContext(parent);
	}

	private void SetScopeInContext(SPMonitoredScope scope)
	{
		SPThreadContext.Set(scope);
	}

	internal virtual void LogStatistics(IEnumerable<ISPPerformanceMonitor> monitors)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} LogStatistics is starting", Name);
		bool flag = false;
		bool flag2 = false;
		foreach (ISPScopedPerformanceMonitor monitor in monitors)
		{
			if (!m_suppressEgregiousLogging && monitor is ISPRTScopedPerformanceMonitor { ValueIsEgregious: not false })
			{
				flag2 = true;
				flag = true;
				break;
			}
			if (monitor != null && monitor.ValueIsExcessive)
			{
				flag = true;
				if (m_suppressEgregiousLogging)
				{
					break;
				}
			}
		}
		if (flag || ShouldTrace)
		{
			_ = Thread.CurrentThread.ManagedThreadId;
			string text = string.Empty;
			_ = string.Empty;
			if (m_CPUCycleCounter != null)
			{
				text = Convert.ToString(m_CPUCycleCounter.ValueInMS, CultureInfo.InvariantCulture);
			}
			string text2 = string.Empty;
			if (m_MemoryCounter != null && m_MemoryCounter.TotalBytes > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("; Managed Bytes=");
				stringBuilder.Append(m_MemoryCounter.ManagedBytes.ToString(CultureInfo.InvariantCulture));
				if (m_MemoryCounter.ManagedBytesLOH > 0)
				{
					stringBuilder.Append(" [LOH Bytes=");
					stringBuilder.Append(m_MemoryCounter.ManagedBytesLOH.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append("]");
				}
				text2 = stringBuilder.ToString();
			}
			string text3 = ((Parent != null) ? Parent.Name : "None");
			ULS.SendTraceTag(GetTagId(TaggingUtilities.ReserveTag(1647602809u)), Category, flag ? ULSTraceLevel.High : TraceLevel, "Leaving Monitored Scope: ({0}) {1}; Parent={2}", Name, string.Format(CultureInfo.InvariantCulture, "{0}={1}; CPU Milliseconds={2}{3}; {4}={5}", (m_ExecutionTime != null) ? m_ExecutionTime.Name : string.Empty, (m_ExecutionTime != null) ? m_ExecutionTime.Value : string.Empty, text, text2, (m_SqlQueryCounter != null) ? m_SqlQueryCounter.Name : string.Empty, (m_SqlQueryCounter != null) ? m_SqlQueryCounter.Value : string.Empty), text3);
		}
		if (flag && ShouldTraceMonitors)
		{
			foreach (ISPScopedPerformanceMonitor monitor2 in monitors)
			{
				if (monitor2 == null)
				{
					continue;
				}
				SPCPUCycleCounter sPCPUCycleCounter = monitor2 as SPCPUCycleCounter;
				SPMemoryCounter sPMemoryCounter = monitor2 as SPMemoryCounter;
				if (sPCPUCycleCounter == null && sPMemoryCounter == null)
				{
					string text4 = ((monitor2.Value != null) ? Convert.ToString(monitor2.Value, CultureInfo.InvariantCulture) : null);
					ULS.SendTraceTag(GetTagId(TaggingUtilities.ReserveTag(1851880307u)), Category, monitor2.ValueIsExcessive ? ULSTraceLevel.High : TraceLevel, "____{0}={1}", monitor2.Name, text4);
				}
				else if (sPCPUCycleCounter != null)
				{
					string empty = string.Empty;
					empty = Convert.ToString(sPCPUCycleCounter.ValueInMS, CultureInfo.InvariantCulture);
					ULS.SendTraceTag(GetTagId(TaggingUtilities.ReserveTag(4507458u)), Category, monitor2.ValueIsExcessive ? ULSTraceLevel.High : TraceLevel, "____{0}={1}", "CPU Milliseconds", empty);
				}
				else if (sPMemoryCounter != null)
				{
					uint alternateTag = TaggingUtilities.ReserveTag(7439114u);
					ULS.SendTraceTag(GetTagId(alternateTag), Category, monitor2.ValueIsExcessive ? ULSTraceLevel.High : TraceLevel, "____{0}={1}", "Managed Bytes", sPMemoryCounter.ManagedBytes.ToString(CultureInfo.InvariantCulture));
					if (sPMemoryCounter.ManagedBytesLOH > 0)
					{
						uint alternateTag2 = TaggingUtilities.ReserveTag(7439115u);
						ULS.SendTraceTag(GetTagId(alternateTag2), Category, monitor2.ValueIsExcessive ? ULSTraceLevel.High : TraceLevel, "____{0}={1}", "Managed Bytes LOH", sPMemoryCounter.ManagedBytesLOH.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
		}
		if (flag2)
		{
			bool flag3 = false;
			for (SPMonitoredScope parent = Parent; parent != null; parent = parent.Parent)
			{
				if (parent is SPRequestUsageMonitoredScope)
				{
					flag3 = true;
				}
				parent.m_suppressEgregiousLogging = true;
			}
			if (flag3)
			{
				ULS.SendTraceTag(8761367u, Category, ULSTraceLevel.Verbose, "Scope is egregious", Name);
				SPRecursionGuard.Execute("EgregiousMonitoredScope.WriteLog", delegate
				{
					EgregiousMonitoredScope usageEvent = new EgregiousMonitoredScope(Name, (Parent == null) ? null : Parent.Name, (m_ExecutionTime == null) ? (-1) : Convert.ToInt64(m_ExecutionTime.Value, CultureInfo.InvariantCulture), (m_CPUCycleCounter == null) ? (-1) : Convert.ToInt64(m_CPUCycleCounter.ValueInMS, CultureInfo.InvariantCulture), (m_SqlQueryCounter == null) ? (-1) : Convert.ToInt32(m_SqlQueryCounter.Value, CultureInfo.InvariantCulture));
					SPSimpleUsageEventLog.WriteLog(usageEvent);
				});
			}
		}
		ULS.SendTraceTag(20484834u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPMonitoredScope {0} LogStatistics is completing", Name);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void OnDisposing()
	{
		if (m_disposeChildren && Children != null)
		{
			foreach (SPMonitoredScope child in Children)
			{
				child?.Dispose();
			}
			try
			{
				if (SPThreadContext.Items["NULL_CHILDREN_REFERENCES_ON_DISPOSE"] != null)
				{
					m_Children = new ConcurrentQueue<SPMonitoredScope>();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9311453u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Exception thrown while calling SPThreadContext.Items: {0}", ex.ToString());
			}
		}
		IEnumerable<ISPPerformanceMonitor> monitors = Monitors;
		foreach (ISPScopedPerformanceMonitor item in monitors)
		{
			item?.Dispose();
		}
		PopParent();
		LogStatistics(monitors);
		if (Parent == null)
		{
			s_GlobalCurrentScopes.TryRemove(Id, out var _);
			if (s_LastCheckCacheTimeUtc.AddMinutes(10.0) < DateTime.UtcNow)
			{
				s_LastCheckCacheTimeUtc = DateTime.UtcNow;
				if (s_GlobalCurrentScopes.Count > 500)
				{
					ULS.SendTraceTag(291038u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "We have large number of cached request scopes. We might have a leak here. The total count of scopes is {0} ", s_GlobalCurrentScopes.Count);
					Dictionary<Guid, SPMonitoredScope> dictionary = new Dictionary<Guid, SPMonitoredScope>();
					DateTime dateTime = DateTime.Now.AddMinutes(-10.0);
					foreach (KeyValuePair<Guid, SPMonitoredScope> s_GlobalCurrentScope in s_GlobalCurrentScopes)
					{
						if (s_GlobalCurrentScope.Value.m_ExecutionTime.StartTime <= dateTime)
						{
							dictionary.Add(s_GlobalCurrentScope.Key, s_GlobalCurrentScope.Value);
						}
					}
					int num = 0;
					foreach (Guid key in dictionary.Keys)
					{
						if (s_GlobalCurrentScopes.TryRemove(key, out var value2) && value2 != null && num++ < 5)
						{
							ULS.SendTraceTag(291039u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Request Scope {0} with correlation id {1} was cleared ", value2.Name, value2.Id);
						}
					}
				}
			}
		}
		else
		{
			s_GlobalCurrentScopes[Id] = Parent;
		}
		m_NVPValues = GetNVPValueFromMonitors(monitors);
		SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(this);
		m_Parent = null;
		Disposed = true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	protected T AddMonitor<T>(T monitor) where T : ISPScopedPerformanceMonitor
	{
		if (monitor == null)
		{
			throw new ArgumentNullException("monitor");
		}
		lock (m_Monitors)
		{
			m_Monitors[typeof(T)] = monitor;
			return monitor;
		}
	}

	internal static CorrelationVector GenerateCorrelationVector(Guid correlationid)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		try
		{
			string text = Convert.ToBase64String(correlationid.ToByteArray()).Substring(0, 22);
			CorrelationVector result = default(CorrelationVector);
			if (CorrelationVector.TryParse(text + ".0", ref result))
			{
				return result;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24928606u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Exception thrown while parsing vector generated off of correlation id {0}: {1}", correlationid, ex);
		}
		ULS.SendTraceTag(24928607u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Unexpected, "Failed to generate vector off of correlation id {0}, generating new vector", correlationid);
		return new CorrelationVector();
	}

	private static long CreateScopeId()
	{
		byte[] array = Guid.NewGuid().ToByteArray();
		long num = (Convert.ToInt64(array[0]) << 52) + (Convert.ToInt64(array[1]) << 44) + (Convert.ToInt64(array[2]) << 36) + (Convert.ToInt64(array[3]) << 28) + (Convert.ToInt64(array[4]) << 20);
		return num & 0x1FFFFFFFFFFFFFL;
	}

	private static void ClearThreadContext()
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid != Guid.Empty)
		{
			s_GlobalCurrentScopes.TryRemove(guid, out var _);
			ClearCorrelationIds();
		}
	}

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

	internal static void RestoreSavedCorrelationIds(Stack<Guid> correlationIds)
	{
		if (correlationIds != null)
		{
			ClearCorrelationIds();
			while (correlationIds.Count > 0)
			{
				ULS.CorrelationStart(correlationIds.Pop());
			}
		}
	}

	internal static void ClearCorrelationIds()
	{
		int num = 100;
		while (ULS.CorrelationGet() != Guid.Empty && num-- > 0)
		{
			ULS.CorrelationEnd();
		}
	}
}
