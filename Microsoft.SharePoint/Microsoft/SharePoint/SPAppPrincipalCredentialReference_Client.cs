using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001275 RID: 4725
	[ClientCallableType(Name = "AppPrincipalCredentialReference", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ValueObject = true, ServerTypeId = "{aaf308b2-ebdd-4a5b-be65-01bb0ec8c5be}")]
	internal sealed class SPAppPrincipalCredentialReference_Client
	{
		// Token: 0x170037EE RID: 14318
		// (get) Token: 0x0600BB2D RID: 47917 RVA: 0x004BEDC6 File Offset: 0x004BCFC6
		// (set) Token: 0x0600BB2E RID: 47918 RVA: 0x004BEDCE File Offset: 0x004BCFCE
		[ClientCallable]
		internal string NameIdentifier { get; set; }

		// Token: 0x170037EF RID: 14319
		// (get) Token: 0x0600BB2F RID: 47919 RVA: 0x004BEDD7 File Offset: 0x004BCFD7
		// (set) Token: 0x0600BB30 RID: 47920 RVA: 0x004BEDDF File Offset: 0x004BCFDF
		[ClientCallable]
		public Guid Id { get; set; }

		// Token: 0x170037F0 RID: 14320
		// (get) Token: 0x0600BB31 RID: 47921 RVA: 0x004BEDE8 File Offset: 0x004BCFE8
		// (set) Token: 0x0600BB32 RID: 47922 RVA: 0x004BEDF0 File Offset: 0x004BCFF0
		[ClientCallable]
		public DateTime NotBefore { get; set; }

		// Token: 0x170037F1 RID: 14321
		// (get) Token: 0x0600BB33 RID: 47923 RVA: 0x004BEDF9 File Offset: 0x004BCFF9
		// (set) Token: 0x0600BB34 RID: 47924 RVA: 0x004BEE01 File Offset: 0x004BD001
		[ClientCallable]
		public DateTime NotAfter { get; set; }
	}
}
