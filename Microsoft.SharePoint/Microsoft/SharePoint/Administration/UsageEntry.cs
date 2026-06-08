using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB4 RID: 2996
	[ClientCallableType(Name = "UsageEntry", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{6DFA6EB7-93AF-4625-95EA-508B84BE1751}")]
	internal sealed class UsageEntry
	{
		// Token: 0x170024EF RID: 9455
		// (get) Token: 0x06007ECD RID: 32461 RVA: 0x0039C81C File Offset: 0x0039AA1C
		// (set) Token: 0x06007ECE RID: 32462 RVA: 0x0039C824 File Offset: 0x0039AA24
		[ClientCallable]
		public int EventTypeId { get; set; }

		// Token: 0x170024F0 RID: 9456
		// (get) Token: 0x06007ECF RID: 32463 RVA: 0x0039C82D File Offset: 0x0039AA2D
		// (set) Token: 0x06007ED0 RID: 32464 RVA: 0x0039C835 File Offset: 0x0039AA35
		[ClientCallable]
		public string ItemId { get; set; }

		// Token: 0x170024F1 RID: 9457
		// (get) Token: 0x06007ED1 RID: 32465 RVA: 0x0039C83E File Offset: 0x0039AA3E
		// (set) Token: 0x06007ED2 RID: 32466 RVA: 0x0039C846 File Offset: 0x0039AA46
		[ClientCallable]
		public Guid Site { get; set; }

		// Token: 0x170024F2 RID: 9458
		// (get) Token: 0x06007ED3 RID: 32467 RVA: 0x0039C84F File Offset: 0x0039AA4F
		// (set) Token: 0x06007ED4 RID: 32468 RVA: 0x0039C857 File Offset: 0x0039AA57
		[ClientCallable]
		public Guid ScopeId { get; set; }

		// Token: 0x170024F3 RID: 9459
		// (get) Token: 0x06007ED5 RID: 32469 RVA: 0x0039C860 File Offset: 0x0039AA60
		// (set) Token: 0x06007ED6 RID: 32470 RVA: 0x0039C868 File Offset: 0x0039AA68
		[ClientCallable]
		public string User { get; set; }

		// Token: 0x06007ED7 RID: 32471 RVA: 0x0039C871 File Offset: 0x0039AA71
		[ClientCallable]
		public UsageEntry()
		{
			this.EventTypeId = -1;
			this.ItemId = null;
			this.Site = Guid.Empty;
			this.ScopeId = Guid.Empty;
			this.User = null;
		}
	}
}
