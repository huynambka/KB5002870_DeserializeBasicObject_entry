using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009CC RID: 2508
	[Guid("B679C814-3031-4e2b-90E3-736EA3D978F7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceInstanceDependencyCollection : SPPersistedDependencyCollection<SPServiceInstance>
	{
		// Token: 0x060067AE RID: 26542 RVA: 0x0030E594 File Offset: 0x0030C794
		public SPServiceInstanceDependencyCollection(SPService service)
			: base(service)
		{
		}
	}
}
