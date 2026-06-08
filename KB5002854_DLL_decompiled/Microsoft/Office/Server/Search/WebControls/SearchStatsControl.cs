using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchStatsControl : Control
{
	private QueryManager _Qdra;

	private DateTime _StartTime;

	private bool _RenderInUI;

	public bool RenderInUI
	{
		get
		{
			return _RenderInUI;
		}
		set
		{
			_RenderInUI = value;
		}
	}

	public SearchStatsControl(QueryManager qdra, DateTime startTime)
	{
		_Qdra = qdra;
		_StartTime = startTime;
	}

	protected override void Render(HtmlTextWriter output)
	{
		TimeSpan timeSpan = DateTime.Now - _StartTime;
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Append("<!-- ");
			if (_Qdra != null)
			{
				LogTimingsToETW();
				double webpartTime = _Qdra.TraceLog.WebpartTime;
				double engineTime = _Qdra.TraceLog.EngineTime;
				stringBuilder.Append($"Page latency: {timeSpan.TotalMilliseconds:0.000} (Webparts: {webpartTime:0.000} Engine(s): {engineTime:0.000} Rest: {timeSpan.TotalMilliseconds - (webpartTime + engineTime):0.000})");
				stringBuilder.Append(_Qdra.TraceLog.ToString());
			}
			else
			{
				stringBuilder.Append("Query Manager not found");
			}
		}
		catch (Exception ex)
		{
			stringBuilder.Append(ex.ToString());
		}
		stringBuilder.Append(" -->");
		if (RenderInUI)
		{
			output.WriteLine(stringBuilder.ToString());
		}
	}

	internal void LogTimingsToETW()
	{
		_Qdra.TraceLog.LogTimingsToETW();
	}
}
