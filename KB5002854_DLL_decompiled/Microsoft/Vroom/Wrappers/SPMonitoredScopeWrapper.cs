using System;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPMonitoredScope))]
internal class SPMonitoredScopeWrapper : SPWrapperBase<SPMonitoredScope>, ISPMonitoredScope, IDisposable
{
	public SPMonitoredScopeWrapper(string name, ISelma selma)
		: base(new SPMonitoredScope(name, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]), selma)
	{
	}//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	//IL_0015: Expected O, but got Unknown


	public void Dispose()
	{
		base.Underlying.Dispose();
	}
}
