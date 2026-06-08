using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A82 RID: 2690
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWindowsServiceInstanceCollection : SPPersistedChildCollection<SPWindowsServiceInstance>
	{
		// Token: 0x060072DF RID: 29407 RVA: 0x0034DF0A File Offset: 0x0034C10A
		public SPWindowsServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
