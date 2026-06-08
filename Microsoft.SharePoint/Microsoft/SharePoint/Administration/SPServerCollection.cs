using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B7 RID: 2487
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServerCollection : SPPersistedChildCollection<SPServer>
	{
		// Token: 0x06006713 RID: 26387 RVA: 0x00308788 File Offset: 0x00306988
		public SPServerCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
