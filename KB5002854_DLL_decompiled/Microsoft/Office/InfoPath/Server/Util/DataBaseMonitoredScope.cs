using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class DataBaseMonitoredScope : SPMonitoredScope
{
	public DataBaseMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, maximumExecutionTime, monitors)
	{
	}

	protected override void OnDisposing()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		((SPMonitoredScope)this).OnDisposing();
		foreach (ISPScopedPerformanceMonitor monitor in ((SPMonitoredScope)this).Monitors)
		{
			ISPScopedPerformanceMonitor val = monitor;
			if (((ISPPerformanceMonitor)val).ValueIsExcessive)
			{
				ULS.SendTraceTag(1831958071u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, ((ISPPerformanceMonitor)val).Name + " " + ((ISPPerformanceMonitor)val).Description, null);
			}
		}
	}
}
