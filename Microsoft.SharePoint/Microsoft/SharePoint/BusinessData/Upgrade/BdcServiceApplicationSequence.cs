using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x02003336 RID: 13110
	[TargetUpgradableObject(typeof(BdcServiceApplication))]
	[Guid("F5035E23-C5C3-4DD7-9873-66C7C5D3584B")]
	internal sealed class BdcServiceApplicationSequence : SPSequence
	{
		// Token: 0x17009EEA RID: 40682
		// (get) Token: 0x0601EC72 RID: 126066 RVA: 0x00A9918F File Offset: 0x00A9738F
		private BdcServiceApplication ServiceApplication
		{
			get
			{
				if (this.m_serviceApplication == null)
				{
					this.m_serviceApplication = base.UpgradableObject as BdcServiceApplication;
				}
				return this.m_serviceApplication;
			}
		}

		// Token: 0x0601EC73 RID: 126067 RVA: 0x00A991B8 File Offset: 0x00A973B8
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			base.Log.DebugTag(7729948U, "Adding BDC Database into upgrade tree");
			if (this.ServiceApplication != null && this.ServiceApplication.Database != null)
			{
				base.Log.InfoTag(7729949U, "BdcServiceApplicationSequence: Adding BDC Database to the hierarchy tree. BCS service application name: {0}.", new object[] { this.ServiceApplication.Name });
				base.HierarchyManager.AddNextLevelObject(this.ServiceApplication, this.ServiceApplication.Database);
				base.Log.DebugTag(7729950U, "Added BDC Database into upgrade tree");
				return;
			}
			base.Log.WarningTag(7729951U, "BdcServiceApplicationSequence: Unable to add BDC Database to the hierarchy.");
			base.Log.DebugTag(7729952U, "Unable to add BDC Database to the hierarchy. BCS Service Application: {0}", new object[] { (this.ServiceApplication != null) ? this.ServiceApplication.Name : "Null" });
		}

		// Token: 0x040193E2 RID: 103394
		private BdcServiceApplication m_serviceApplication;
	}
}
