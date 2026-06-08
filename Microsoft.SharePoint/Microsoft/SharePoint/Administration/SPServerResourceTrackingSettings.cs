using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A20 RID: 2592
	internal class SPServerResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C65 RID: 27749 RVA: 0x0032EA89 File Offset: 0x0032CC89
		internal SPServerResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C66 RID: 27750 RVA: 0x0032EA92 File Offset: 0x0032CC92
		public SPServerResourceTrackingSettings()
		{
		}

		// Token: 0x06006C67 RID: 27751 RVA: 0x0032EA9C File Offset: 0x0032CC9C
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.ServerResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB9 RID: 7865
		// (get) Token: 0x06006C68 RID: 27752 RVA: 0x0032EAC1 File Offset: 0x0032CCC1
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.Server;
			}
		}
	}
}
