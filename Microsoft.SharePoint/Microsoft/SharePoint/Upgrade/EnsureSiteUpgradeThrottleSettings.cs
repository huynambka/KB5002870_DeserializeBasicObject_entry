using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003289 RID: 12937
	[TargetSchemaVersion("15.0.5.0")]
	internal class EnsureSiteUpgradeThrottleSettings : SPWebApplicationAction
	{
		// Token: 0x17009E1B RID: 40475
		// (get) Token: 0x0601E9C8 RID: 125384 RVA: 0x00A88684 File Offset: 0x00A86884
		public override string Description
		{
			get
			{
				return "Ensure that the default Site Upgrade Throttle settings exists for the web application.";
			}
		}

		// Token: 0x0601E9C9 RID: 125385 RVA: 0x00A8868C File Offset: 0x00A8688C
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			SPSiteUpgradeThrottleSettings.EnsureDefaultSettings(wssWebApplication);
		}
	}
}
