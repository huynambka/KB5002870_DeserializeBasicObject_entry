using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A19 RID: 2585
	internal class SPUserResourceTrackingSettings2 : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C48 RID: 27720 RVA: 0x0032E898 File Offset: 0x0032CA98
		internal SPUserResourceTrackingSettings2(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C49 RID: 27721 RVA: 0x0032E8A1 File Offset: 0x0032CAA1
		public SPUserResourceTrackingSettings2()
		{
		}

		// Token: 0x06006C4A RID: 27722 RVA: 0x0032E8AC File Offset: 0x0032CAAC
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.UserResourceTrackingSettings2;
			}
			return null;
		}

		// Token: 0x17001EB2 RID: 7858
		// (get) Token: 0x06006C4B RID: 27723 RVA: 0x0032E8D1 File Offset: 0x0032CAD1
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.User2;
			}
		}
	}
}
