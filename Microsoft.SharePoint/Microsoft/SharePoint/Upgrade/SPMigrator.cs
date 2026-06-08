using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200336B RID: 13163
	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPMigrator : SPDelegate, IMigrator
	{
		// Token: 0x17009FA9 RID: 40873
		// (get) Token: 0x0601EE06 RID: 126470 RVA: 0x00AA4670 File Offset: 0x00AA2870
		private object ToObject
		{
			get
			{
				return base.Object;
			}
		}

		// Token: 0x17009FAA RID: 40874
		// (get) Token: 0x0601EE07 RID: 126471 RVA: 0x00AA4678 File Offset: 0x00AA2878
		public override bool IsApplicable
		{
			get
			{
				return base.IsApplicable;
			}
		}

		// Token: 0x17009FAB RID: 40875
		// (get) Token: 0x0601EE08 RID: 126472 RVA: 0x00AA4680 File Offset: 0x00AA2880
		public virtual bool CanMigrate
		{
			get
			{
				bool flag = true;
				IUpgradable upgradable = this.ToObject as IUpgradable;
				if (upgradable != null)
				{
					flag = !upgradable.NeedsUpgrade;
					if (!flag)
					{
						throw new SPUpgradeException(SPResource.GetString("NoSideBySidePendingInPlaceUpgrade", new object[0]));
					}
				}
				return flag;
			}
		}

		// Token: 0x0601EE09 RID: 126473
		public abstract void Migrate();
	}
}
