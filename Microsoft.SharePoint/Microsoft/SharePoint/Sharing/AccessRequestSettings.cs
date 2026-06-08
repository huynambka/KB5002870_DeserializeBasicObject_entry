using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E40 RID: 7744
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "CBA89C6C-1469-4AC8-A582-6E199FBCF925", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class AccessRequestSettings
	{
		// Token: 0x17005C2E RID: 23598
		// (get) Token: 0x060131AC RID: 78252 RVA: 0x0075C846 File Offset: 0x0075AA46
		// (set) Token: 0x060131AD RID: 78253 RVA: 0x0075C84E File Offset: 0x0075AA4E
		[ClientCallableProperty(Name = "requiresAccessApproval")]
		public bool RequiresAccessApproval { get; set; }

		// Token: 0x17005C2F RID: 23599
		// (get) Token: 0x060131AE RID: 78254 RVA: 0x0075C857 File Offset: 0x0075AA57
		// (set) Token: 0x060131AF RID: 78255 RVA: 0x0075C85F File Offset: 0x0075AA5F
		[ClientCallableProperty(Name = "hasPendingAccessRequests")]
		public bool HasPendingAccessRequests { get; set; }

		// Token: 0x17005C30 RID: 23600
		// (get) Token: 0x060131B0 RID: 78256 RVA: 0x0075C868 File Offset: 0x0075AA68
		// (set) Token: 0x060131B1 RID: 78257 RVA: 0x0075C870 File Offset: 0x0075AA70
		[ClientCallableProperty(Name = "pendingAccessRequestsLink")]
		public string PendingAccessRequestsLink { get; set; }
	}
}
