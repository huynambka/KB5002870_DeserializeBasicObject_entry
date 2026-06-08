using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200327C RID: 12924
	[TargetSchemaVersion("4.0.6.0")]
	internal class EnsureLargeListThrottleSettings : SPWebApplicationAction
	{
		// Token: 0x17009E11 RID: 40465
		// (get) Token: 0x0601E9A4 RID: 125348 RVA: 0x00A87F4C File Offset: 0x00A8614C
		public override string Description
		{
			get
			{
				return "Ensure that the default LargeList Throttle settings exists for the web application.";
			}
		}

		// Token: 0x0601E9A5 RID: 125349 RVA: 0x00A87F54 File Offset: 0x00A86154
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (!(wssWebApplication is SPAdministrationWebApplication))
			{
				SPLargeListThrottleSettings.EnsureDefaultSettings(wssWebApplication);
			}
		}
	}
}
