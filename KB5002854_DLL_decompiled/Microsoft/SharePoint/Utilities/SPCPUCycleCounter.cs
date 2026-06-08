using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCPUCycleCounter : ISPRTScopedPerformanceMonitor, ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
{
	private long m_MaxValue;

	private long m_TotalCycles;

	private SPCPUCycleData m_DefaultData;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPCPUCycleCounterName");

	private SPMonitoredScope m_Scope;

	internal SPCPUCycleData DefaultData => m_DefaultData;

	public string Name => s_Name;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPCPUCycleCounterDescription");

	public object Value => m_TotalCycles;

	public string ValueFieldName => "CpuCycles";

	public object ValueInMS => CpuFrequency.MillisecondsFromCycles(m_TotalCycles);

	public bool ValueIsExcessive => m_TotalCycles > m_MaxValue;

	bool ISPRTScopedPerformanceMonitor.ValueIsEgregious => m_TotalCycles > Math.Max(250L, m_MaxValue * 5);

	internal SPMonitoredScope OwnerScope
	{
		get
		{
			return m_Scope;
		}
		set
		{
			if (m_Scope == null)
			{
				m_Scope = value;
				return;
			}
			if (value == null)
			{
				m_Scope = value;
				return;
			}
			ULS.SendTraceTag(594335693u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This CPU counter has already an owner scope : {0}. Owner Scope can only be set once, it is wrong to reuse this counter with other monitored scope: {1}", $"(Name={m_Scope.Name}, ScopeId={m_Scope.ScopeId})", $"(Name={value.Name}, ScopeId={value.ScopeId})");
		}
	}

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>("CPUCycles", Value));
			list.Add(new KeyValuePair<string, object>("CPUDuration", ValueInMS));
			return list;
		}
	}

	public string Namespace => "CPU";

	public string RenderValueForWeb()
	{
		return Value.ToString();
	}

	public void IncrementCycles(long cycles)
	{
		Interlocked.Add(ref m_TotalCycles, cycles);
	}

	public static long CyclesFromMilliseconds(long ms)
	{
		return CpuFrequency.CyclesFromMilliseconds(ms);
	}

	public static long MillisecondsFromCycles(long cycles)
	{
		return CpuFrequency.MillisecondsFromCycles(cycles);
	}

	public SPCPUCycleCounter()
		: this(long.MaxValue)
	{
	}

	public SPCPUCycleCounter(long maxValue)
	{
		m_MaxValue = maxValue;
		m_DefaultData = new SPCPUCycleData(this);
	}

	public void Dispose()
	{
		m_DefaultData.Dispose(checkThreadId: false);
	}
}
