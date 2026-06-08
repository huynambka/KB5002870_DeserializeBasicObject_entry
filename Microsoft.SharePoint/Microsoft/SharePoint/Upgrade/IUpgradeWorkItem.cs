using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003087 RID: 12423
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IUpgradeWorkItem
	{
		// Token: 0x0601E119 RID: 123161
		void PerformUpgrade(SPWeb web, string data);
	}
}
