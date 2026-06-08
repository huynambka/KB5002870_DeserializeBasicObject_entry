using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003354 RID: 13140
	[Guid("6FF9FC58-D664-41b3-B4C4-B35AB051353A")]
	[TargetUpgradableObject(typeof(SPSubscriptionSettingsServiceApplication))]
	internal sealed class SPSubscriptionSettingsServiceApplicationSequence : SPSequence
	{
		// Token: 0x17009F45 RID: 40773
		// (get) Token: 0x0601ED2D RID: 126253 RVA: 0x00A9D031 File Offset: 0x00A9B231
		private SPSubscriptionSettingsServiceApplication ServiceApplication
		{
			get
			{
				if (this.m_serviceApp == null)
				{
					this.m_serviceApp = base.UpgradableObject as SPSubscriptionSettingsServiceApplication;
				}
				return this.m_serviceApp;
			}
		}

		// Token: 0x0601ED2E RID: 126254 RVA: 0x00A9D058 File Offset: 0x00A9B258
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			if (null != this.ServiceApplication.Database)
			{
				base.HierarchyManager.AddNextLevelObject(this.ServiceApplication, this.ServiceApplication.Database);
			}
		}

		// Token: 0x040195D9 RID: 103897
		private SPSubscriptionSettingsServiceApplication m_serviceApp;
	}
}
