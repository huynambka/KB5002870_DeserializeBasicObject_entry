using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A18 RID: 2584
	internal class SPUserResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C44 RID: 27716 RVA: 0x0032E85C File Offset: 0x0032CA5C
		internal SPUserResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C45 RID: 27717 RVA: 0x0032E865 File Offset: 0x0032CA65
		public SPUserResourceTrackingSettings()
		{
		}

		// Token: 0x06006C46 RID: 27718 RVA: 0x0032E870 File Offset: 0x0032CA70
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.UserResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB1 RID: 7857
		// (get) Token: 0x06006C47 RID: 27719 RVA: 0x0032E895 File Offset: 0x0032CA95
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.User;
			}
		}
	}
}
