using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPMondoSequence : SPSequence
{
	protected virtual void DoUpgrade()
	{
	}

	public override void Upgrade()
	{
		bool flag = this is SPFarmSequence2 || this is SPWssWebApplicationSequence2 || this is SPSiteWssSequence2 || this is SPWebWssSequence2;
		bool flag2 = this is SPWebTemplateSequence;
		try
		{
			if (flag)
			{
				base.Log.DebugTag(2941853u, "Entering feature upgrade sequence");
			}
			else if (flag2)
			{
				base.Log.DebugTag(2941854u, "Entering template upgrade sequence");
			}
			else
			{
				base.Log.DebugTag(2941855u, "Entering non-action-based upgrade sequence");
			}
			using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope(base.Type.Name, TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter());
			try
			{
				DoUpgrade();
			}
			finally
			{
				foreach (ISPScopedPerformanceMonitor monitor in sPMonitoredScope.Monitors)
				{
					base.Log.DebugTag(2459036u, string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
					{
						monitor.Name,
						monitor.Value.ToString()
					}));
				}
			}
		}
		finally
		{
			if (flag)
			{
				base.Log.DebugTag(2941856u, "Exiting feature upgrade sequence");
			}
			else if (flag2)
			{
				base.Log.DebugTag(2941857u, "Exiting template upgrade sequence");
			}
			else
			{
				base.Log.DebugTag(2941858u, "Exiting non-action-based upgrade sequence");
			}
		}
	}
}
