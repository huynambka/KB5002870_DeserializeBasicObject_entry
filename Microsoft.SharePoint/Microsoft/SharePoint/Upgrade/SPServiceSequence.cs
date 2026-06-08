using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200334D RID: 13133
	[TargetUpgradableObject(typeof(SPService))]
	internal class SPServiceSequence : SPSequence
	{
		// Token: 0x17009F2B RID: 40747
		// (get) Token: 0x0601ECFA RID: 126202 RVA: 0x00A9BAB4 File Offset: 0x00A99CB4
		private SPService Service
		{
			get
			{
				if (this.m_service == null)
				{
					this.m_service = base.UpgradableObject as SPService;
				}
				return this.m_service;
			}
		}

		// Token: 0x17009F2C RID: 40748
		// (get) Token: 0x0601ECFB RID: 126203 RVA: 0x00A9BADC File Offset: 0x00A99CDC
		public override bool CanUpgrade
		{
			get
			{
				SPServer spserver = SPServer.Local;
				if (spserver == null)
				{
					foreach (SPServer spserver2 in this.Service.Farm.Servers)
					{
						if (SPServer.IsLocalAddress(spserver2.Address, true))
						{
							spserver = spserver2;
							break;
						}
					}
				}
				if (spserver == null)
				{
					return false;
				}
				List<SPServiceInstance> list = new List<SPServiceInstance>();
				foreach (SPServiceInstance spserviceInstance in this.Service.Instances)
				{
					if (spserviceInstance.Server.Id == spserver.Id)
					{
						list.Add(spserviceInstance);
					}
				}
				foreach (SPServiceInstance spserviceInstance2 in list)
				{
					if (spserviceInstance2.NeedsUpgrade)
					{
						return false;
					}
				}
				return base.CanUpgrade;
			}
		}

		// Token: 0x040195C1 RID: 103873
		private SPService m_service;
	}
}
