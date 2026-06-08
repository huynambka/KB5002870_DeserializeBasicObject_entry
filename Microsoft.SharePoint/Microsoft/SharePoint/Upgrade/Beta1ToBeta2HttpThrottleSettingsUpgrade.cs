using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003281 RID: 12929
	[TargetSchemaVersion("4.0.13.0", FromBuild = "14.0.4006.1000", ToBuild = "14.0.4127.9999")]
	internal class Beta1ToBeta2HttpThrottleSettingsUpgrade : SPWebApplicationAction
	{
		// Token: 0x17009E15 RID: 40469
		// (get) Token: 0x0601E9B2 RID: 125362 RVA: 0x00A883BE File Offset: 0x00A865BE
		public override string Description
		{
			get
			{
				return "Replace Beta 1 Throttle settings to the Beta 2 version";
			}
		}

		// Token: 0x0601E9B3 RID: 125363 RVA: 0x00A883C8 File Offset: 0x00A865C8
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			base.Log.DebugTag(2458755U, string.Format(CultureInfo.InvariantCulture, "Upgrade Http Throttle settings for web app {0} from Beta 1 to Beta 2", new object[] { wssWebApplication.Name }));
			if (!(wssWebApplication is SPAdministrationWebApplication))
			{
				SPHttpThrottleSettings httpThrottleSettings = wssWebApplication.HttpThrottleSettings;
				httpThrottleSettings.Delete();
				SPHttpThrottleSettings.EnsureHttpThrottleSettings(wssWebApplication);
			}
		}
	}
}
