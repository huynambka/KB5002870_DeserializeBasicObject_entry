using System;
using System.Threading;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPCurrentOperationCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, IFlexibleMonitor
{
	internal static int s_CurrentOperations;

	private bool m_Disposed;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentOperationCounterName");

	public string Name => s_Name;

	public string ValueFieldName => "CurrentOperationCount";

	public object Value => s_CurrentOperations;

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPCurrentOperationCounterDescription");

	public bool ValueIsExcessive => false;

	public SPCurrentOperationCounter()
	{
		Interlocked.Increment(ref s_CurrentOperations);
	}

	public void Dispose()
	{
		if (!m_Disposed)
		{
			Interlocked.Decrement(ref s_CurrentOperations);
			m_Disposed = true;
		}
	}

	public string RenderValueForWeb()
	{
		return SPEncode.ScriptEncode(SPEncode.HtmlEncode(Value.ToString()));
	}
}
