using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009CA RID: 2506
	[Guid("b70a1bdd-14ba-4a62-bcd7-afb1b342605b")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceDsnObjectProviderCollection : SPPersistedTypeCollection<SPServiceDsnObjectProvider>
	{
		// Token: 0x060067AC RID: 26540 RVA: 0x0030E582 File Offset: 0x0030C782
		public SPServiceDsnObjectProviderCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
