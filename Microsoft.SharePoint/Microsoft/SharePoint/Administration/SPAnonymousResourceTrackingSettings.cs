using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A1C RID: 2588
	internal class SPAnonymousResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C55 RID: 27733 RVA: 0x0032E999 File Offset: 0x0032CB99
		internal SPAnonymousResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C56 RID: 27734 RVA: 0x0032E9A2 File Offset: 0x0032CBA2
		public SPAnonymousResourceTrackingSettings()
		{
		}

		// Token: 0x06006C57 RID: 27735 RVA: 0x0032E9AC File Offset: 0x0032CBAC
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.AnonymousResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB5 RID: 7861
		// (get) Token: 0x06006C58 RID: 27736 RVA: 0x0032E9D1 File Offset: 0x0032CBD1
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.Anonymous;
			}
		}
	}
}
