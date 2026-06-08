using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A1F RID: 2591
	internal class SPDatabaseResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C61 RID: 27745 RVA: 0x0032EA4C File Offset: 0x0032CC4C
		internal SPDatabaseResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C62 RID: 27746 RVA: 0x0032EA55 File Offset: 0x0032CC55
		public SPDatabaseResourceTrackingSettings()
		{
		}

		// Token: 0x06006C63 RID: 27747 RVA: 0x0032EA60 File Offset: 0x0032CC60
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.DatabaseResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB8 RID: 7864
		// (get) Token: 0x06006C64 RID: 27748 RVA: 0x0032EA85 File Offset: 0x0032CC85
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.Database;
			}
		}
	}
}
