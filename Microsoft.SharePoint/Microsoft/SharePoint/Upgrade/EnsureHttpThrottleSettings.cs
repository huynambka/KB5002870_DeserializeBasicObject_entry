using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200327D RID: 12925
	[TargetSchemaVersion("4.0.9.0")]
	internal class EnsureHttpThrottleSettings : SPWebApplicationAction
	{
		// Token: 0x17009E12 RID: 40466
		// (get) Token: 0x0601E9A7 RID: 125351 RVA: 0x00A87F7F File Offset: 0x00A8617F
		public override string Description
		{
			get
			{
				return "Ensure default performance monitors exist and the application pool account can \r\n                         read performance counters";
			}
		}

		// Token: 0x0601E9A8 RID: 125352 RVA: 0x00A87F88 File Offset: 0x00A86188
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			base.Log.DebugTag(2458720U, string.Format(CultureInfo.InvariantCulture, "Ensure Http Throttle settings for web app {0}", new object[] { wssWebApplication.Name }));
			if (!(wssWebApplication is SPAdministrationWebApplication))
			{
				SPHttpThrottleSettings.EnsureHttpThrottleSettings(wssWebApplication);
			}
			SPApplicationPool applicationPool = wssWebApplication.ApplicationPool;
			if (applicationPool != null)
			{
				base.Log.DebugTag(2458721U, string.Format(CultureInfo.InvariantCulture, "Ensure application pool account {0} can read performance counters", new object[] { applicationPool.Username }));
				if (!applicationPool.CanReadPerfCounters())
				{
					applicationPool.CanMonitorPerformanceCounters = true;
				}
			}
		}
	}
}
