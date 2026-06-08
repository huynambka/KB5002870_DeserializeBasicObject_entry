using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A7D RID: 2685
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebServiceInstanceCollection : SPPersistedChildCollection<SPWebServiceInstance>
	{
		// Token: 0x060072CA RID: 29386 RVA: 0x0034DB74 File Offset: 0x0034BD74
		public SPWebServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
