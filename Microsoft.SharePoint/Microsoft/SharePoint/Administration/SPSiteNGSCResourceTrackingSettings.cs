using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A21 RID: 2593
	internal class SPSiteNGSCResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C69 RID: 27753 RVA: 0x0032EAC5 File Offset: 0x0032CCC5
		internal SPSiteNGSCResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C6A RID: 27754 RVA: 0x0032EACE File Offset: 0x0032CCCE
		public SPSiteNGSCResourceTrackingSettings()
		{
		}

		// Token: 0x06006C6B RID: 27755 RVA: 0x0032EAD8 File Offset: 0x0032CCD8
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.SyncClientThrottlingSettings.SiteResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EBA RID: 7866
		// (get) Token: 0x06006C6C RID: 27756 RVA: 0x0032EB02 File Offset: 0x0032CD02
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.SiteNGSC;
			}
		}
	}
}
