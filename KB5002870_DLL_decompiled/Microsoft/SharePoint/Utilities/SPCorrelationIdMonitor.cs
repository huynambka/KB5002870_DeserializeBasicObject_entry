using System;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPCorrelationIdMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	private Guid m_CorrelationId;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPLogCorrelationMonitorName");

	public string Name => s_Name;

	public object Value => m_CorrelationId.ToString();

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPLogCorrelationMonitorDescription");

	public bool ValueIsExcessive => false;

	public SPCorrelationIdMonitor(Guid correlationId)
	{
		m_CorrelationId = correlationId;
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
