using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPCallCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	internal class SPCallInfo
	{
		public StackTrace m_StackTrace;

		public string CallStack
		{
			get
			{
				if (m_StackTrace == null)
				{
					return string.Empty;
				}
				return m_StackTrace.ToString();
			}
		}

		public string Name { get; set; }

		public object Value { get; set; }

		public string Details { get; set; }

		public double Duration { get; set; }

		public bool ExcludeFromTotal { get; set; }

		public SPCallInfo()
		{
			Name = "Call";
			Value = (Details = string.Empty);
			ExcludeFromTotal = false;
		}
	}

	internal const int s_MaxNumOfCallsLogged = 100;

	private int m_MaxValue;

	private int m_NumOfCalls;

	private long m_TotalDuration;

	private volatile SPCallInfo m_SlowestCall;

	private ConcurrentQueue<SPCallInfo> m_CallInfos;

	public abstract string Name { get; }

	public abstract string Description { get; }

	public virtual object Value => m_NumOfCalls;

	public bool ValueIsExcessive => m_NumOfCalls > m_MaxValue;

	internal IProducerConsumerCollection<SPCallInfo> Calls
	{
		get
		{
			if (m_CallInfos == null)
			{
				m_CallInfos = new ConcurrentQueue<SPCallInfo>();
			}
			return m_CallInfos;
		}
	}

	internal long TotalDuration => m_TotalDuration;

	internal string SlowestCallName
	{
		get
		{
			SPCallInfo slowestCall = m_SlowestCall;
			if (slowestCall == null)
			{
				return string.Empty;
			}
			return slowestCall.Name;
		}
	}

	internal long SlowestCallDuration
	{
		get
		{
			SPCallInfo slowestCall = m_SlowestCall;
			if (slowestCall == null)
			{
				return 0L;
			}
			return (long)slowestCall.Duration;
		}
	}

	public abstract string Namespace { get; }

	public abstract IList<KeyValuePair<string, object>> NameValuePairs { get; }

	protected SPCallCounter()
		: this(1)
	{
	}

	protected SPCallCounter(int maxValue)
	{
		m_MaxValue = maxValue;
	}

	public void Dispose()
	{
		Dispose(disposed: true);
	}

	protected virtual void Dispose(bool disposed)
	{
	}

	public string RenderValueForWeb()
	{
		if (Calls.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("<table>");
		foreach (SPCallInfo call in Calls)
		{
			RenderPopupLink(ref sb, call.Name, call.Value.ToString(), Description, SPResource.GetString(SPGlobal.ServerCulture, "DevDashPopupDetailsSectionTitle"), call.Details, call.CallStack, string.Empty, string.Empty);
		}
		sb.Append("</table>");
		return sb.ToString();
	}

	internal static void RenderPopupLink(ref StringBuilder sb, string linkText, string linkValue, string linkDescription, string popupTextTitle, string popupText, string popupCallstack, string thirdBoxTitle, string thirdBoxText)
	{
		sb.AppendLine("<tr><td>");
		sb.AppendLine("<a href=\"javascript:\"");
		sb.AppendFormat("onclick=\"SetSqlWindowText('{0}','{1}','{2}','{3}','{4}','{5}');", SPEncode.ScriptEncode(SPEncode.HtmlEncode(popupTextTitle)), SPEncode.ScriptEncode(popupText), SPEncode.ScriptEncode(SPEncode.HtmlEncode(SPResource.GetString(SPGlobal.ServerCulture, "DevDashSqlCallstackTitle"))), SPEncode.ScriptEncode(popupCallstack), SPEncode.ScriptEncode(SPEncode.HtmlEncode(thirdBoxTitle)), SPEncode.ScriptEncode(thirdBoxText));
		sb.AppendLine();
		sb.AppendLine("return false;\">");
		sb.AppendFormat("{0}</a>", SPEncode.HtmlEncode(linkText));
		sb.AppendLine("</td><td nowrap>");
		sb.AppendFormat("<span title=\"{0}\">", SPEncode.HtmlEncode(linkDescription));
		sb.Append(SPEncode.HtmlEncode(linkValue));
		sb.AppendLine("</span>");
		sb.AppendLine("</td></tr>");
	}

	internal static void IncrementValue<T>(SPCallInfo info, string counterNamespace) where T : SPCallCounter
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(5646081u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Allocation recorded from {1} at: ({0})", info.CallStack, typeof(T));
		}
		RecordAllocation<T>(info, counterNamespace);
		IncrementValue<T>(SPMonitoredScope.Current, info);
	}

	private static void IncrementValue<T>(SPMonitoredScope scope, SPCallInfo info) where T : SPCallCounter
	{
		while (scope != null)
		{
			T monitor = scope.GetMonitor<T>();
			monitor?.UpdateCallCounter(info);
			scope = scope.Parent;
		}
	}

	private void UpdateCallCounter(SPCallInfo info)
	{
		if (Calls.Count < 100)
		{
			Calls.TryAdd(info);
		}
		Interlocked.Increment(ref m_NumOfCalls);
		if (!info.ExcludeFromTotal)
		{
			Interlocked.Add(ref m_TotalDuration, (long)info.Duration);
		}
		SPCallInfo slowestCall = m_SlowestCall;
		if (slowestCall == null || (slowestCall != null && slowestCall.Duration < info.Duration))
		{
			m_SlowestCall = info;
		}
	}

	private static void RecordAllocation<T>(SPCallInfo info, string counterNamespace)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose) && DeveloperDashboard.IsEnabled)
		{
			info.m_StackTrace = new StackTrace(4);
		}
		string name = info.Name;
		int num = 256 - counterNamespace.Length - "CallStack".Length;
		if (name.Length > num)
		{
			name = name.Substring(0, 256 - num);
		}
		SPMonitoredScope current = SPMonitoredScope.Current;
		long scopeId = 0L;
		if (current != null)
		{
			scopeId = current.ScopeId;
		}
		if (typeof(T) != typeof(SPRequestUsageCounter))
		{
			SPDiagnosticsEventProvider.Local.WriteSPDiagnosticData(scopeId, DiagnosticsDataNamespaceFactory.BuildName(counterNamespace, info.Name, "Duration"), info.Duration);
		}
		if (info.CallStack != null)
		{
			SPDiagnosticsEventProvider.Local.WriteSPDiagnosticData(scopeId, DiagnosticsDataNamespaceFactory.BuildName(counterNamespace, info.Name, "CallStack"), info.CallStack);
		}
	}
}
