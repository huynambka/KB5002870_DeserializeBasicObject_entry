using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPFileLevelMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
{
	private SPFileLevel m_Level = SPFileLevel.Published;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPFileLevelMonitorName");

	public string Name => s_Name;

	public object Value => m_Level.ToString();

	public string ValueFieldName => "FileLevel";

	public SPFileLevel Level
	{
		set
		{
			m_Level = value;
		}
	}

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPFileLevelMonitorDescription");

	public bool ValueIsExcessive => false;

	public string Namespace => "FileLevel";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(Namespace, Value));
			return list;
		}
	}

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
