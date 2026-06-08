using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A1A RID: 2586
	internal class SPAppResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C4C RID: 27724 RVA: 0x0032E8D4 File Offset: 0x0032CAD4
		internal SPAppResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C4D RID: 27725 RVA: 0x0032E8DD File Offset: 0x0032CADD
		public SPAppResourceTrackingSettings()
		{
		}

		// Token: 0x06006C4E RID: 27726 RVA: 0x0032E8E8 File Offset: 0x0032CAE8
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.AppResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x06006C4F RID: 27727 RVA: 0x0032E910 File Offset: 0x0032CB10
		internal static SPAppResourceTrackingSettings CreateDefaultSettings(SPFarm farm)
		{
			SPAppResourceTrackingSettings spappResourceTrackingSettings = new SPAppResourceTrackingSettings(farm);
			Dictionary<SPResourceKind, SPResourceTrackingRuleValue> dictionary = new Dictionary<SPResourceKind, SPResourceTrackingRuleValue>();
			SPResourceTrackingRuleValue spresourceTrackingRuleValue = new SPResourceTrackingRuleValue(150000, 150000, null);
			dictionary.Add(SPResourceKind.ClientServiceRequestDuration, spresourceTrackingRuleValue);
			spappResourceTrackingSettings.Init(TimeSpan.FromSeconds(30.0), 10, dictionary);
			return spappResourceTrackingSettings;
		}

		// Token: 0x17001EB3 RID: 7859
		// (get) Token: 0x06006C50 RID: 27728 RVA: 0x0032E95B File Offset: 0x0032CB5B
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.Application;
			}
		}

		// Token: 0x04003F9D RID: 16285
		private const int DefaultWindowSizeSeconds = 30;

		// Token: 0x04003F9E RID: 16286
		private const int DefaultWindowCount = 10;

		// Token: 0x04003F9F RID: 16287
		private const int DefaultExecutionTimeMilliSeconds = 150000;
	}
}
