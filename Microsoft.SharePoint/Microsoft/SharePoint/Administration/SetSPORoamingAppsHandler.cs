using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A54 RID: 2644
	internal class SetSPORoamingAppsHandler : SPUnattendFarmCreationHandler
	{
		// Token: 0x17001F3A RID: 7994
		// (get) Token: 0x06006E47 RID: 28231 RVA: 0x003393DA File Offset: 0x003375DA
		public override string ExpectKey
		{
			get
			{
				return "SPORoamingAppsEnabled";
			}
		}

		// Token: 0x17001F3B RID: 7995
		// (get) Token: 0x06006E48 RID: 28232 RVA: 0x003393E1 File Offset: 0x003375E1
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06006E49 RID: 28233 RVA: 0x003393E8 File Offset: 0x003375E8
		protected override void SPFarm_Creating(object sender, SPFarmCreationEventArgs e)
		{
			if (e != null && e.Farm != null)
			{
				e.Farm.Properties["SPO-RoamingAppsEnabled"] = true;
			}
		}
	}
}
