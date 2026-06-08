using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.9.0")]
internal class EnsureHttpThrottleSettings : SPWebApplicationAction
{
	public override string Description => "Ensure default performance monitors exist and the application pool account can \r\n                         read performance counters";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		base.Log.DebugTag(2458720u, string.Format(CultureInfo.InvariantCulture, "Ensure Http Throttle settings for web app {0}", new object[1] { wssWebApplication.Name }));
		if (!(wssWebApplication is SPAdministrationWebApplication))
		{
			SPHttpThrottleSettings.EnsureHttpThrottleSettings(wssWebApplication);
		}
		SPApplicationPool applicationPool = wssWebApplication.ApplicationPool;
		if (applicationPool != null)
		{
			base.Log.DebugTag(2458721u, string.Format(CultureInfo.InvariantCulture, "Ensure application pool account {0} can read performance counters", new object[1] { applicationPool.Username }));
			if (!applicationPool.CanReadPerfCounters())
			{
				applicationPool.CanMonitorPerformanceCounters = true;
			}
		}
	}
}
