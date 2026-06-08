using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A1 RID: 2209
	[Guid("60DB137C-8F42-4bb1-AB4C-9CE3CEA261D5")]
	[Upgradable]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPrejoinedFarm : SPPersistedUpgradableObject
	{
		// Token: 0x06005B25 RID: 23333 RVA: 0x002B9B38 File Offset: 0x002B7D38
		public SPPrejoinedFarm()
		{
		}

		// Token: 0x06005B26 RID: 23334 RVA: 0x002B9B40 File Offset: 0x002B7D40
		public SPPrejoinedFarm(SPFarm farm)
			: base(string.Empty, farm)
		{
			this.m_farm = farm;
		}

		// Token: 0x06005B27 RID: 23335 RVA: 0x002B9B58 File Offset: 0x002B7D58
		internal static SPPrejoinedFarm CreateInstance(SPFarm farm)
		{
			SPPrejoinedFarm spprejoinedFarm = (SPPrejoinedFarm)farm.GetObject(string.Empty, farm.Id, typeof(SPPrejoinedFarm));
			if (spprejoinedFarm != null)
			{
				throw new InvalidOperationException();
			}
			spprejoinedFarm = new SPPrejoinedFarm(farm);
			spprejoinedFarm.Update();
			return spprejoinedFarm;
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x002B9BA4 File Offset: 0x002B7DA4
		internal static SPPrejoinedFarm GetInstance(SPFarm farm)
		{
			SPPrejoinedFarm spprejoinedFarm = (SPPrejoinedFarm)farm.GetObject(string.Empty, farm.Id, typeof(SPPrejoinedFarm));
			if (spprejoinedFarm == null)
			{
				spprejoinedFarm = new SPPrejoinedFarm(farm);
				spprejoinedFarm.NeedsUpgrade = true;
			}
			else
			{
				spprejoinedFarm.m_farm = farm;
			}
			return spprejoinedFarm;
		}

		// Token: 0x17001980 RID: 6528
		// (get) Token: 0x06005B29 RID: 23337 RVA: 0x002B9BF3 File Offset: 0x002B7DF3
		public new SPFarm Farm
		{
			get
			{
				return this.m_farm;
			}
		}

		// Token: 0x040036F2 RID: 14066
		private SPFarm m_farm;
	}
}
