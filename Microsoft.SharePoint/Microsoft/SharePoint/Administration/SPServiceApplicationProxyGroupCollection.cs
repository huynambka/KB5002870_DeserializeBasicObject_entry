using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B65 RID: 2917
	[Guid("4B51341E-CF56-40C5-86E3-3A2D86BA5F81")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceApplicationProxyGroupCollection : SPPersistedChildCollection<SPServiceApplicationProxyGroup>
	{
		// Token: 0x06007C57 RID: 31831 RVA: 0x00391013 File Offset: 0x0038F213
		public SPServiceApplicationProxyGroupCollection(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06007C58 RID: 31832 RVA: 0x0039101C File Offset: 0x0038F21C
		public void Remove(SPServiceApplicationProxy serviceApplicationProxy)
		{
			foreach (SPServiceApplicationProxyGroup spserviceApplicationProxyGroup in this)
			{
				if (spserviceApplicationProxyGroup.Contains(serviceApplicationProxy))
				{
					spserviceApplicationProxyGroup.Remove(serviceApplicationProxy.Id);
					spserviceApplicationProxyGroup.Update();
				}
			}
		}
	}
}
