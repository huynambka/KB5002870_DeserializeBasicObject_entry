using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200332F RID: 13103
	[Guid("ee752d3b-b391-4260-bc8a-535014668e5c")]
	[TargetUpgradableObject(typeof(AppManagementServiceApplication))]
	internal sealed class AppManagementServiceApplicationSequence : SPSequence
	{
		// Token: 0x17009EC5 RID: 40645
		// (get) Token: 0x0601EC2B RID: 125995 RVA: 0x00A97B4C File Offset: 0x00A95D4C
		private AppManagementServiceApplication ServiceApplication
		{
			get
			{
				if (this.m_serviceApp == null)
				{
					this.m_serviceApp = base.UpgradableObject as AppManagementServiceApplication;
				}
				return this.m_serviceApp;
			}
		}

		// Token: 0x0601EC2C RID: 125996 RVA: 0x00A97B74 File Offset: 0x00A95D74
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			base.Log.DebugTag(2459550U, "Adding app management databases into upgrade tree");
			int num = 0;
			foreach (AppManagementServiceDatabase appManagementServiceDatabase in this.ServiceApplication.Databases)
			{
				base.HierarchyManager.AddNextLevelObject(this.ServiceApplication, appManagementServiceDatabase);
				num++;
			}
			base.Log.DebugTag(2459551U, "Added {0} app management databases into the upgrade tree", new object[] { num });
		}

		// Token: 0x040193D8 RID: 103384
		private AppManagementServiceApplication m_serviceApp;
	}
}
