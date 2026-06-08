using System;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SearchUXMonitoredScope : SPMonitoredScope
{
	private WebPart CurrentWebPart;

	private bool IsUITime = true;

	private string MethodName = string.Empty;

	internal SearchUXMonitoredScope(WebPart webpart, string name)
		: this(webpart, name, isUITime: true)
	{
	}

	internal SearchUXMonitoredScope(WebPart webpart, string name, bool isUITime)
		: base(name)
	{
		CurrentWebPart = webpart;
		IsUITime = isUITime;
		MethodName = name;
	}

	protected override void OnDisposing()
	{
		try
		{
			if (HttpContext.Current != null && HttpContext.Current.Handler is Page page)
			{
				ScriptApplicationManager current = ScriptApplicationManager.GetCurrent(page);
				SPExecutionTimeCounter monitor = ((SPMonitoredScope)this).GetMonitor<SPExecutionTimeCounter>();
				if (monitor != null && current != null && current.TraceLog != null)
				{
					if (IsUITime)
					{
						current.TraceLog.Report(CurrentWebPart, MethodName, monitor.ElapsedTime);
					}
					else
					{
						current.TraceLog.Report(CurrentWebPart, MethodName, monitor.ElapsedTime, monitor.EndTime, TraceType.ObjectModel);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389263u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchUXMonitoredScope::OnDisposing {0}", ex.GetType());
		}
		((SPMonitoredScope)this).OnDisposing();
	}
}
