using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E41 RID: 7745
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "166665BE-3D9B-4765-A29C-8A197FADF01A", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class LinkInvitation
	{
		// Token: 0x17005C31 RID: 23601
		// (get) Token: 0x060131B3 RID: 78259 RVA: 0x0075C881 File Offset: 0x0075AA81
		// (set) Token: 0x060131B4 RID: 78260 RVA: 0x0075C889 File Offset: 0x0075AA89
		[ClientCallableProperty(Name = "invitee")]
		public Principal Invitee { get; set; }

		// Token: 0x17005C32 RID: 23602
		// (get) Token: 0x060131B5 RID: 78261 RVA: 0x0075C892 File Offset: 0x0075AA92
		// (set) Token: 0x060131B6 RID: 78262 RVA: 0x0075C89A File Offset: 0x0075AA9A
		[ClientCallableProperty(Name = "invitedBy")]
		public Principal InvitedBy { get; set; }

		// Token: 0x17005C33 RID: 23603
		// (get) Token: 0x060131B7 RID: 78263 RVA: 0x0075C8A3 File Offset: 0x0075AAA3
		// (set) Token: 0x060131B8 RID: 78264 RVA: 0x0075C8AB File Offset: 0x0075AAAB
		[ClientCallableProperty(Name = "invitedOn")]
		public string InvitedOn { get; set; }
	}
}
