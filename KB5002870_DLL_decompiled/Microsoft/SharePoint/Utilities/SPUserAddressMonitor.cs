using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPUserAddressMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPUserAddressMonitorName");

	public string Name => s_Name;

	public string Address { get; private set; }

	public ushort Port { get; private set; }

	public object Value => Address;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPUserAddressMonitorDescription");

	public bool ValueIsExcessive => false;

	public string Namespace => "ClientUserAddress";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(Namespace, Value));
			return list;
		}
	}

	public SPUserAddressMonitor()
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			HttpRequest request = HttpContext.Current.Request;
			Address = request.UserHostAddress;
			ushort result = 0;
			if (ushort.TryParse(request.ServerVariables["REMOTE_PORT"], out result))
			{
				Port = result;
			}
		}
		else
		{
			Address = string.Empty;
			Port = 0;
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
}
