using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DE5 RID: 7653
	[ClientCallableType(ServerTypeId = "627C69F5-12E8-46BC-9052-BD5E46E155D3", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class RelatedItem
	{
		// Token: 0x17005B3B RID: 23355
		// (get) Token: 0x06012E67 RID: 77415 RVA: 0x007455B1 File Offset: 0x007437B1
		// (set) Token: 0x06012E68 RID: 77416 RVA: 0x007455B9 File Offset: 0x007437B9
		[ClientCallable]
		internal string ListId { get; set; }

		// Token: 0x17005B3C RID: 23356
		// (get) Token: 0x06012E69 RID: 77417 RVA: 0x007455C2 File Offset: 0x007437C2
		// (set) Token: 0x06012E6A RID: 77418 RVA: 0x007455CA File Offset: 0x007437CA
		[ClientCallable]
		internal int ItemId { get; set; }

		// Token: 0x17005B3D RID: 23357
		// (get) Token: 0x06012E6B RID: 77419 RVA: 0x007455D3 File Offset: 0x007437D3
		// (set) Token: 0x06012E6C RID: 77420 RVA: 0x007455DB File Offset: 0x007437DB
		[ClientCallable]
		internal string Url { get; set; }

		// Token: 0x17005B3E RID: 23358
		// (get) Token: 0x06012E6D RID: 77421 RVA: 0x007455E4 File Offset: 0x007437E4
		// (set) Token: 0x06012E6E RID: 77422 RVA: 0x007455EC File Offset: 0x007437EC
		[ClientCallable]
		internal string Title { get; set; }

		// Token: 0x17005B3F RID: 23359
		// (get) Token: 0x06012E6F RID: 77423 RVA: 0x007455F5 File Offset: 0x007437F5
		// (set) Token: 0x06012E70 RID: 77424 RVA: 0x007455FD File Offset: 0x007437FD
		[ClientCallable]
		internal string WebId { get; set; }

		// Token: 0x17005B40 RID: 23360
		// (get) Token: 0x06012E71 RID: 77425 RVA: 0x00745606 File Offset: 0x00743806
		// (set) Token: 0x06012E72 RID: 77426 RVA: 0x0074560E File Offset: 0x0074380E
		[ClientCallable]
		internal string IconUrl { get; set; }
	}
}
