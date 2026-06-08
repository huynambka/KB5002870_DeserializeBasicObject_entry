using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A3 RID: 1955
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPOrphanWeb
	{
		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x06004BF5 RID: 19445 RVA: 0x0024DBC7 File Offset: 0x0024BDC7
		// (set) Token: 0x06004BF6 RID: 19446 RVA: 0x0024DBCF File Offset: 0x0024BDCF
		public Guid SiteId { get; internal set; }

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06004BF7 RID: 19447 RVA: 0x0024DBD8 File Offset: 0x0024BDD8
		// (set) Token: 0x06004BF8 RID: 19448 RVA: 0x0024DBE0 File Offset: 0x0024BDE0
		public Guid WebId { get; internal set; }

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06004BF9 RID: 19449 RVA: 0x0024DBE9 File Offset: 0x0024BDE9
		// (set) Token: 0x06004BFA RID: 19450 RVA: 0x0024DBF1 File Offset: 0x0024BDF1
		public bool Fixed { get; internal set; }
	}
}
