using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200335B RID: 13147
	[ActionBaseType(typeof(SPPrejoinedFarmAction))]
	[Guid("0D4B40AE-EC2E-405e-9254-4C8127D6A511")]
	[TargetUpgradableObject(typeof(SPPrejoinedFarm))]
	[TargetSchemaVersion("15.0.1.0")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPPrejoinedFarmSequence : SPPersistedObjectSequence
	{
		// Token: 0x17009F53 RID: 40787
		// (get) Token: 0x0601ED47 RID: 126279 RVA: 0x00A9D2A4 File Offset: 0x00A9B4A4
		protected SPPrejoinedFarm PrejoinedFarm
		{
			get
			{
				return base.UpgradableObject as SPPrejoinedFarm;
			}
		}

		// Token: 0x17009F54 RID: 40788
		// (get) Token: 0x0601ED48 RID: 126280 RVA: 0x00A9D2B1 File Offset: 0x00A9B4B1
		protected SPFarm Farm
		{
			get
			{
				return this.PrejoinedFarm.Farm;
			}
		}
	}
}
