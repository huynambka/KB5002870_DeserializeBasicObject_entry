using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SharePointDiagnosticsProviderTraceEventParser
{
	public enum Keywords : long
	{
		RealTimeDebug = 1L
	}

	public const TraceEventID SPMonitoredScopeStartEventID = (TraceEventID)1;

	public const TraceEventID SPMonitoredScopeStopEventID = (TraceEventID)2;

	public const TraceEventID SPDiagnosticsDataEventEventID = (TraceEventID)3;

	public static string ProviderName = "SharePointDiagnosticsProvider";

	public static Guid ProviderGuid = new Guid(132834317, -20588, 18649, 140, 138, 9, 218, 51, 111, 133, 91);

	private RealTimeETWTraceSource source;

	public event Action<SPMonitorScopeStartTraceData> SPMonitoredScopeStart
	{
		add
		{
			source.RegisterEventTemplate(new SPMonitorScopeStartTraceData(value, 1, 1, "HttpRequest", default(Guid), 0, "Info", ProviderGuid, ProviderName));
		}
		remove
		{
			source.UnRegisterEventTemplate(new SPMonitorScopeStartTraceData(value, 1, 1, "HttpRequest", default(Guid), 0, "Info", ProviderGuid, ProviderName));
		}
	}

	public event Action<SPMonitoredScopeStopTraceData> SPMonitoredScopeStop
	{
		add
		{
			source.RegisterEventTemplate(new SPMonitoredScopeStopTraceData(value, 2, 1, "HttpRequest", default(Guid), 0, "Info", ProviderGuid, ProviderName));
		}
		remove
		{
			source.UnRegisterEventTemplate(new SPMonitoredScopeStopTraceData(value, 2, 1, "HttpRequest", default(Guid), 0, "Info", ProviderGuid, ProviderName));
		}
	}

	public event Action<SPDiagnosticsDataTraceData> SPDiagnosticsDataEvent
	{
		add
		{
			source.RegisterEventTemplate(new SPDiagnosticsDataTraceData(value, 3, 1, "HttpRequest", default(Guid), 0, "Info", ProviderGuid, ProviderName));
		}
		remove
		{
			source.UnRegisterEventTemplate(new SPDiagnosticsDataTraceData(value, 3, 1, "HttpRequest", default(Guid), 0, "Info", ProviderGuid, ProviderName));
		}
	}

	public SharePointDiagnosticsProviderTraceEventParser(RealTimeETWTraceSource source)
	{
		this.source = source;
	}
}
