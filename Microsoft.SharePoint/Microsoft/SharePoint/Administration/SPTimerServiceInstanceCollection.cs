using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ACB RID: 2763
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTimerServiceInstanceCollection : SPPersistedChildCollection<SPTimerServiceInstance>
	{
		// Token: 0x060074EE RID: 29934 RVA: 0x0035E9BC File Offset: 0x0035CBBC
		public SPTimerServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
