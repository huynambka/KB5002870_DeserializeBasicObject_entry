using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000225 RID: 549
	[ClientCallableType(Name = "ActivityClientRequest", ServerTypeId = "65927107-94A9-49B6-AD5C-ED3661B580EB", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class SPActivityRequest
	{
		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x001C7278 File Offset: 0x001C5478
		// (set) Token: 0x06001D19 RID: 7449 RVA: 0x001C7280 File Offset: 0x001C5480
		[ClientCallableProperty(Name = "id")]
		public Guid Id { get; set; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x001C7289 File Offset: 0x001C5489
		// (set) Token: 0x06001D1B RID: 7451 RVA: 0x001C7291 File Offset: 0x001C5491
		[ClientCallableProperty(Name = "created")]
		public string Created { get; set; }

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x001C729A File Offset: 0x001C549A
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x001C72A2 File Offset: 0x001C54A2
		[ClientCallableProperty(Name = "contentId")]
		public string ContentId { get; set; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x001C72AB File Offset: 0x001C54AB
		// (set) Token: 0x06001D1F RID: 7455 RVA: 0x001C72B3 File Offset: 0x001C54B3
		[ClientCallableProperty(Name = "navigationId")]
		public string NavigationId { get; set; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x001C72BC File Offset: 0x001C54BC
		// (set) Token: 0x06001D21 RID: 7457 RVA: 0x001C72C4 File Offset: 0x001C54C4
		[ClientCallableProperty(Name = "contentOrigin")]
		public string ContentOrigin { get; set; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x001C72CD File Offset: 0x001C54CD
		// (set) Token: 0x06001D23 RID: 7459 RVA: 0x001C72D5 File Offset: 0x001C54D5
		[ClientCallableProperty(Name = "comment")]
		public CommentFacet Comment { get; set; }

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x001C72DE File Offset: 0x001C54DE
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x001C72E6 File Offset: 0x001C54E6
		[ClientCallableProperty(Name = "contentAction")]
		public string ContentAction { get; set; }

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x001C72EF File Offset: 0x001C54EF
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x001C72F7 File Offset: 0x001C54F7
		[ClientCallableProperty(Name = "mention")]
		public MentionFacet Mention { get; set; }

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x001C7300 File Offset: 0x001C5500
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x001C7308 File Offset: 0x001C5508
		[ClientCallableProperty(Name = "revisionSet")]
		public RevisionSetFacet RevisionSet { get; set; }
	}
}
