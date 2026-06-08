using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPResourceBudget : SPMonitoredScope
{
	private static SPVolatileCache<string, bool> s_PreviouslyEnteredScopes;

	private static SPVolatileCache<string, bool> PreviouslyEnteredScopes
	{
		get
		{
			SPVolatileCache<string, bool> sPVolatileCache = s_PreviouslyEnteredScopes;
			if (sPVolatileCache == null)
			{
				sPVolatileCache = (s_PreviouslyEnteredScopes = new SPVolatileCache<string, bool>("SPResourceBudget First Use Cache"));
			}
			return sPVolatileCache;
		}
	}

	public SPResourceBudget(string name, TraceSeverity severity, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, severity, monitors)
	{
	}

	public SPResourceBudget(bool ensureRootScope, string name, TraceSeverity severity, params ISPScopedPerformanceMonitor[] monitors)
		: base(ensureRootScope, name, severity, monitors)
	{
	}

	protected virtual bool PreviouslyEnteredScope(string scopeName)
	{
		return PreviouslyEnteredScopes.ContainsKey(scopeName);
	}

	protected override void OnDisposing()
	{
		if (PreviouslyEnteredScope(base.Name))
		{
			foreach (ISPScopedPerformanceMonitor monitor in base.Monitors)
			{
				_ = monitor.ValueIsExcessive;
			}
		}
		else
		{
			PreviouslyEnteredScopes[base.Name] = true;
		}
		base.OnDisposing();
	}
}
