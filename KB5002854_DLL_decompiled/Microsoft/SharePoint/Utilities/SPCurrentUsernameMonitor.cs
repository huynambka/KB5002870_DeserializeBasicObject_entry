using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public sealed class SPCurrentUsernameMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	private string m_CachedValue = string.Empty;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentUsernameMonitorName");

	public string Name => s_Name;

	public object Value
	{
		get
		{
			try
			{
				return GetCurrentUserName();
			}
			catch (ObjectDisposedException)
			{
			}
			return m_CachedValue;
		}
	}

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentUsernameMonitorDescription");

	public bool ValueIsExcessive => false;

	public string Namespace => "CurrentUser";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(Namespace, Value));
			return list;
		}
	}

	public SPCurrentUsernameMonitor()
	{
		try
		{
			m_CachedValue = GetCurrentUserName();
		}
		catch (ObjectDisposedException)
		{
			ULS.SendTraceTag(2200646u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "The CurrentUserName monitor is constructed on a thread with disposed identity");
		}
	}

	public string RenderValueForWeb()
	{
		string str = Value.ToString();
		return SPEncode.ScriptEncode(SPEncode.HtmlEncode(str));
	}

	public void Dispose()
	{
	}

	internal static string GetCurrentUserName()
	{
		string text = SPUtility.GetCurrentThreadUserLogin();
		if (string.IsNullOrEmpty(text))
		{
			text = ((HttpContext.Current == null || HttpContext.Current.User == null || !HttpContext.Current.User.Identity.IsAuthenticated) ? string.Empty : HttpContext.Current.User.Identity.Name);
		}
		else if (text.Equals("sharepoint\\system", StringComparison.OrdinalIgnoreCase) && HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated)
		{
			text = HttpContext.Current.User.Identity.Name;
		}
		return text;
	}
}
