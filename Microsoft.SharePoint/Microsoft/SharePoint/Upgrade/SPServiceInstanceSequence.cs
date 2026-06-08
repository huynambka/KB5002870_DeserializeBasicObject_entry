using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200334E RID: 13134
	[TargetUpgradableObject(typeof(SPServiceInstance))]
	internal sealed class SPServiceInstanceSequence : SPSequence
	{
		// Token: 0x17009F2D RID: 40749
		// (get) Token: 0x0601ECFD RID: 126205 RVA: 0x00A9BC18 File Offset: 0x00A99E18
		private SPServiceInstance ServiceInstance
		{
			get
			{
				if (this.m_serviceInstance == null)
				{
					this.m_serviceInstance = base.UpgradableObject as SPServiceInstance;
				}
				return this.m_serviceInstance;
			}
		}

		// Token: 0x17009F2E RID: 40750
		// (get) Token: 0x0601ECFE RID: 126206 RVA: 0x00A9BC3F File Offset: 0x00A99E3F
		public override bool CanUpgrade
		{
			get
			{
				return !this.ServiceInstance.Server.NeedsUpgrade && base.CanUpgrade;
			}
		}

		// Token: 0x0601ECFF RID: 126207 RVA: 0x00A9BC5B File Offset: 0x00A99E5B
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			base.HierarchyManager.AddNextLevelObject(this.ServiceInstance, this.ServiceInstance.Service);
		}

		// Token: 0x040195C2 RID: 103874
		private SPServiceInstance m_serviceInstance;
	}
}
