using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMemoryCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
{
	private long m_MaxValue;

	private long m_ManagedBytes;

	private long m_ManagedBytesLOH;

	private long m_NativeBytes;

	private SPMemoryData m_Data;

	private SPMonitoredScope m_Scope;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPMemoryCounterName");

	public string Name => s_Name;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPMemoryCounterDescription");

	public object Value => TotalBytes;

	public string ValueFieldName => "MemoryUsage";

	public bool ValueIsExcessive
	{
		get
		{
			if (TotalBytes < m_MaxValue)
			{
				return ManagedBytesLOH > 0;
			}
			return true;
		}
	}

	internal long TotalBytes => ManagedBytes + NativeBytes;

	internal long ManagedBytes => m_ManagedBytes;

	internal long ManagedBytesLOH => m_ManagedBytesLOH;

	internal long NativeBytes => m_NativeBytes;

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
			ULS.SendTraceTag(594335692u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This Memory counter has already an owner scope : {0}. Owner Scope can only be set once, it is wrong to reuse this counter with other monitored scope: {1}", $"(Name={m_Scope.Name}, ScopeId={m_Scope.ScopeId})", $"(Name={value.Name}, ScopeId={value.ScopeId})");
		}
	}

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>("Memory_ManagedBytes", ManagedBytes));
			list.Add(new KeyValuePair<string, object>("Memory_ManagedBytesLOH", ManagedBytesLOH));
			return list;
		}
	}

	public string Namespace => "Memory";

	public string RenderValueForWeb()
	{
		return Value.ToString();
	}

	internal void IncrementManagedBytes(long bytes)
	{
		Interlocked.Add(ref m_ManagedBytes, bytes);
	}

	internal void IncrementManagedBytesLOH(long bytes)
	{
		Interlocked.Add(ref m_ManagedBytesLOH, bytes);
	}

	internal void IncrementNativeBytes(long bytes)
	{
		Interlocked.Add(ref m_NativeBytes, bytes);
	}

	public SPMemoryCounter()
		: this(104857600L)
	{
	}

	public SPMemoryCounter(long maxValue)
	{
		m_MaxValue = maxValue;
		m_Data = new SPMemoryData(this);
	}

	public void Dispose()
	{
		m_Data.Dispose();
	}
}
