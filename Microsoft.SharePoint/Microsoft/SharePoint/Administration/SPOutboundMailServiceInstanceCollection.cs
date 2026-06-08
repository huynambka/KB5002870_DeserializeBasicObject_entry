using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200095B RID: 2395
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPOutboundMailServiceInstanceCollection : SPPersistedChildCollection<SPOutboundMailServiceInstance>
	{
		// Token: 0x06006348 RID: 25416 RVA: 0x002EB59C File Offset: 0x002E979C
		public SPOutboundMailServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
