using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009CB RID: 2507
	[Guid("B089C872-3220-43C5-A503-833986C09275")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceInstanceCollection : SPPersistedChildCollection<SPServiceInstance>
	{
		// Token: 0x060067AD RID: 26541 RVA: 0x0030E58B File Offset: 0x0030C78B
		public SPServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
