using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A09 RID: 2569
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal abstract class SPSolutionReceiver
	{
		// Token: 0x06006BC8 RID: 27592
		public abstract void SolutionDeploying(SPSolutionReceiverProperties properties);
	}
}
