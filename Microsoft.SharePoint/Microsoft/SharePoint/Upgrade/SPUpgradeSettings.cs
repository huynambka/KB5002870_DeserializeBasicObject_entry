using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003085 RID: 12421
	[Guid("21B1343C-1AD7-44fe-B513-6863B1B994C5")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPUpgradeSettings : SPPersistedObject
	{
		// Token: 0x17009A84 RID: 39556
		// (get) Token: 0x0601E0B3 RID: 123059 RVA: 0x00A61194 File Offset: 0x00A5F394
		// (set) Token: 0x0601E0B4 RID: 123060 RVA: 0x00A6119C File Offset: 0x00A5F39C
		internal bool NeedToVisualUpgradeWebs
		{
			get
			{
				return this.m_needToVisualUpgradeWebs;
			}
			set
			{
				this.m_needToVisualUpgradeWebs = value;
			}
		}

		// Token: 0x17009A85 RID: 39557
		// (get) Token: 0x0601E0B5 RID: 123061 RVA: 0x00A611A5 File Offset: 0x00A5F3A5
		// (set) Token: 0x0601E0B6 RID: 123062 RVA: 0x00A611AD File Offset: 0x00A5F3AD
		internal bool ReghostOnUpgrade
		{
			get
			{
				return this.m_reghostOnUpgrade;
			}
			set
			{
				this.m_reghostOnUpgrade = value;
			}
		}

		// Token: 0x17009A86 RID: 39558
		// (get) Token: 0x0601E0B7 RID: 123063 RVA: 0x00A611B6 File Offset: 0x00A5F3B6
		// (set) Token: 0x0601E0B8 RID: 123064 RVA: 0x00A611BE File Offset: 0x00A5F3BE
		internal SiteLockModifier UpgradeSiteLockType
		{
			get
			{
				return this.m_upgradeSiteLockType;
			}
			set
			{
				this.m_upgradeSiteLockType = value;
			}
		}

		// Token: 0x0601E0B9 RID: 123065 RVA: 0x00A611C7 File Offset: 0x00A5F3C7
		public SPUpgradeSettings()
		{
		}

		// Token: 0x0601E0BA RID: 123066 RVA: 0x00A611D6 File Offset: 0x00A5F3D6
		internal SPUpgradeSettings(SPFarm farm)
			: base(string.Empty, farm)
		{
		}

		// Token: 0x040191A0 RID: 102816
		[Persisted]
		private bool m_needToVisualUpgradeWebs;

		// Token: 0x040191A1 RID: 102817
		[Persisted]
		private bool m_reghostOnUpgrade;

		// Token: 0x040191A2 RID: 102818
		[Persisted]
		private SiteLockModifier m_upgradeSiteLockType = SiteLockModifier.ReadOnly;
	}
}
