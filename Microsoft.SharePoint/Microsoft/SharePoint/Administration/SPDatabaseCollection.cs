using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200082D RID: 2093
	[Guid("B8AAC2DE-4DD1-49fa-8D6C-B369ED1B906E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseCollection : SPPersistedChildCollection<SPDatabase>
	{
		// Token: 0x060055FE RID: 22014 RVA: 0x00299B3A File Offset: 0x00297D3A
		public SPDatabaseCollection(SPDatabaseServiceInstance service)
			: base(service)
		{
		}
	}
}
