using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A4 RID: 1956
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPCorruptedDocument
	{
		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x06004BFC RID: 19452 RVA: 0x0024DC02 File Offset: 0x0024BE02
		// (set) Token: 0x06004BFD RID: 19453 RVA: 0x0024DC0A File Offset: 0x0024BE0A
		public Guid SiteId { get; internal set; }

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x06004BFE RID: 19454 RVA: 0x0024DC13 File Offset: 0x0024BE13
		// (set) Token: 0x06004BFF RID: 19455 RVA: 0x0024DC1B File Offset: 0x0024BE1B
		public Guid DocId { get; internal set; }

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x06004C00 RID: 19456 RVA: 0x0024DC24 File Offset: 0x0024BE24
		// (set) Token: 0x06004C01 RID: 19457 RVA: 0x0024DC2C File Offset: 0x0024BE2C
		public int ErrorCode { get; internal set; }
	}
}
