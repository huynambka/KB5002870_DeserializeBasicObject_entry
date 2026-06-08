using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPAppRequestMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, IFlexibleMonitor
{
	private static string s_Name = string.Empty;

	private Dictionary<string, object> requestData;

	public string Name => s_Name;

	public object Value
	{
		get
		{
			object obj = this["X-MS-WF-RequestorId"];
			if (obj != null)
			{
				return obj;
			}
			return Guid.Empty;
		}
	}

	public string ValueFieldName => "AppRequestId";

	public object this[string name]
	{
		get
		{
			if (requestData == null || !requestData.ContainsKey(name))
			{
				return null;
			}
			return requestData[name];
		}
		set
		{
			if (requestData == null)
			{
				requestData = new Dictionary<string, object>();
			}
			requestData[name] = value;
		}
	}

	public string Description => string.Empty;

	public bool ValueIsExcessive => false;

	public string RenderValueForWeb()
	{
		return SPEncode.ScriptEncode(SPEncode.HtmlEncode(Value.ToString()));
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}
}
