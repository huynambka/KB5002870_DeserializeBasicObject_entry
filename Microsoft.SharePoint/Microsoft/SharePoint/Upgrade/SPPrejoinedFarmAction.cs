using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200324D RID: 12877
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPrejoinedFarmAction : SPAction
	{
		// Token: 0x17009DD8 RID: 40408
		// (get) Token: 0x0601E902 RID: 125186 RVA: 0x00A86632 File Offset: 0x00A84832
		protected SPPrejoinedFarm PrejoinedFarm
		{
			get
			{
				return base.UpgradableObject as SPPrejoinedFarm;
			}
		}

		// Token: 0x17009DD9 RID: 40409
		// (get) Token: 0x0601E903 RID: 125187 RVA: 0x00A8663F File Offset: 0x00A8483F
		protected SPFarm Farm
		{
			get
			{
				return this.PrejoinedFarm.Farm;
			}
		}

		// Token: 0x0601E904 RID: 125188 RVA: 0x00A8664C File Offset: 0x00A8484C
		public override void Commit()
		{
		}

		// Token: 0x0601E905 RID: 125189 RVA: 0x00A8664E File Offset: 0x00A8484E
		public override void Rollback()
		{
		}
	}
}
