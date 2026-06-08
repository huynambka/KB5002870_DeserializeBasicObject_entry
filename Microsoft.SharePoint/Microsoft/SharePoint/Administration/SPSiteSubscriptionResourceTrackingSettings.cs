using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A1D RID: 2589
	internal class SPSiteSubscriptionResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C59 RID: 27737 RVA: 0x0032E9D4 File Offset: 0x0032CBD4
		internal SPSiteSubscriptionResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C5A RID: 27738 RVA: 0x0032E9DD File Offset: 0x0032CBDD
		public SPSiteSubscriptionResourceTrackingSettings()
		{
		}

		// Token: 0x06006C5B RID: 27739 RVA: 0x0032E9E8 File Offset: 0x0032CBE8
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.SiteSubscriptionResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB6 RID: 7862
		// (get) Token: 0x06006C5C RID: 27740 RVA: 0x0032EA0D File Offset: 0x0032CC0D
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.SiteSubscription;
			}
		}
	}
}
