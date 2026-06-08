using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A1E RID: 2590
	internal class SPSiteResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C5D RID: 27741 RVA: 0x0032EA10 File Offset: 0x0032CC10
		internal SPSiteResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C5E RID: 27742 RVA: 0x0032EA19 File Offset: 0x0032CC19
		public SPSiteResourceTrackingSettings()
		{
		}

		// Token: 0x06006C5F RID: 27743 RVA: 0x0032EA24 File Offset: 0x0032CC24
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.SiteResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB7 RID: 7863
		// (get) Token: 0x06006C60 RID: 27744 RVA: 0x0032EA49 File Offset: 0x0032CC49
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.Site;
			}
		}
	}
}
