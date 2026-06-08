using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001724 RID: 5924
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPWebProvisioningProvider
	{
		// Token: 0x0600F50B RID: 62731
		public abstract void Provision(SPWebProvisioningProperties props);
	}
}
