using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000850 RID: 2128
	[Guid("7E394E82-FBED-4529-BC8E-A17E54EFCAB7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseServiceInstanceCollection : SPPersistedChildCollection<SPDatabaseServiceInstance>
	{
		// Token: 0x0600574C RID: 22348 RVA: 0x002A1F89 File Offset: 0x002A0189
		public SPDatabaseServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
