using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.PerSpec, ExcludeInterface = typeof(ISupportNameValuePairsSerialization))]
[SubsetCallableType]
public sealed class SPCriticalTraceCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	internal static int s_MaxTracesToRecord = 50;

	internal static List<uint> s_AdditionalTracesToRecord = new List<uint>();

	private List<SPCriticalTraceData> m_CriticalTraces = new List<SPCriticalTraceData>();

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "CriticalEventCounterName");

	public string Name => s_Name;

	public object Value => m_CriticalTraces.Count;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "CriticalEventCounterDescription");

	public bool ValueIsExcessive => m_CriticalTraces.Count > 0;

	internal IList<SPCriticalTraceData> Traces => m_CriticalTraces;

	public static bool IsEnabled => s_MaxTracesToRecord > 0;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string Namespace => "CriticalTrace";

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			foreach (SPCriticalTraceData criticalTrace in m_CriticalTraces)
			{
				stringBuilder.Append(criticalTrace.Message);
				stringBuilder.Append(Environment.NewLine);
			}
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.CriticalTraceCount, Value));
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.CriticalTraceMessages, stringBuilder.ToString()));
			return list;
		}
	}

	public string RenderValueForWeb()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("<table>");
		foreach (SPCriticalTraceData criticalTrace in m_CriticalTraces)
		{
			SPCallCounter.RenderPopupLink(ref sb, ULS.EventIdToString(criticalTrace.TagID), string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				TraceLevelString(criticalTrace.Level),
				criticalTrace.Category
			}), Description, SPResource.GetString(SPGlobal.ServerCulture, "DevDashPopupDetailsSectionTitle"), criticalTrace.Message, criticalTrace.StackTrace.ToString(), string.Empty, string.Empty);
		}
		sb.Append("</table>");
		return sb.ToString();
	}

	public void Dispose()
	{
	}

	private void AddData(uint tagID, string category, ULSTraceLevel level, string message)
	{
		SPCriticalTraceData sPCriticalTraceData = new SPCriticalTraceData();
		sPCriticalTraceData.TagID = tagID;
		sPCriticalTraceData.Level = level;
		sPCriticalTraceData.Category = category;
		sPCriticalTraceData.StackTrace = new StackTrace(6);
		if (m_CriticalTraces.Count <= s_MaxTracesToRecord)
		{
			sPCriticalTraceData.Message = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", category, TraceLevelString(level), ULS.EventIdToString(tagID), message);
		}
		m_CriticalTraces.Add(sPCriticalTraceData);
	}

	public static void Initialize()
	{
		if (IsEnabled && SPSecurity.CurrentProcessIsWebServer())
		{
			DeveloperDashboard.AutoLaunch();
		}
	}

	public static void Initialize(uint tagID, int traceLevel)
	{
		if (IsEnabled && (traceLevel < 20 || s_AdditionalTracesToRecord.Contains(tagID)))
		{
			DeveloperDashboard.AutoLaunch();
		}
	}

	public static void AddDataToScope(uint tagID, string category, int traceLevel, string message)
	{
		if (IsEnabled)
		{
			AddDataToScope(tagID, category, traceLevel, message, SPMonitoredScope.Current);
		}
	}

	private static void AddDataToScope(uint tagID, string category, int traceLevel, string message, SPMonitoredScope scope)
	{
		if (scope != null && IsEnabled && (traceLevel < 20 || s_AdditionalTracesToRecord.Contains(tagID)))
		{
			while (scope != null)
			{
				scope.GetMonitor<SPCriticalTraceCounter>()?.AddData(tagID, category, (ULSTraceLevel)traceLevel, message);
				scope = scope.Parent;
			}
		}
	}

	private string TraceLevelString(ULSTraceLevel level)
	{
		return (int)level switch
		{
			1 => SPResource.GetString("ULSEventLevel_Critical"), 
			4 => "Exception (Watson)", 
			6 => "Assert", 
			8 => SPResource.GetString("ULSEventLevel_Warning"), 
			20 => SPResource.GetString("ULSTraceLevel_High"), 
			50 => SPResource.GetString("ULSTraceLevel_Medium"), 
			15 => SPResource.GetString("ULSTraceLevel_Monitorable"), 
			10 => SPResource.GetString("ULSTraceLevel_Unexpected"), 
			100 => SPResource.GetString("ULSTraceLevel_Verbose"), 
			200 => SPResource.GetString("ULSTraceLevel_VerboseEx"), 
			_ => level.ToString(), 
		};
	}
}
