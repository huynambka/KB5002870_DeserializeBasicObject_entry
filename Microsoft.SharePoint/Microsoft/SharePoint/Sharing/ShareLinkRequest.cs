using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E29 RID: 7721
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "3FE76F3E-CABD-4AA2-8091-D0345E2EAC74", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class ShareLinkRequest
	{
		// Token: 0x17005BCF RID: 23503
		// (get) Token: 0x060130DA RID: 78042 RVA: 0x0075BAE2 File Offset: 0x00759CE2
		// (set) Token: 0x060130DB RID: 78043 RVA: 0x0075BAEA File Offset: 0x00759CEA
		[ClientCallableProperty(Name = "peoplePickerInput")]
		public string PeoplePickerInput { get; set; }

		// Token: 0x17005BD0 RID: 23504
		// (get) Token: 0x060130DC RID: 78044 RVA: 0x0075BAF3 File Offset: 0x00759CF3
		// (set) Token: 0x060130DD RID: 78045 RVA: 0x0075BAFB File Offset: 0x00759CFB
		[ClientCallableProperty(Name = "linkKind")]
		public SharingLinkKind LinkKind { get; set; }

		// Token: 0x17005BD1 RID: 23505
		// (get) Token: 0x060130DE RID: 78046 RVA: 0x0075BB04 File Offset: 0x00759D04
		// (set) Token: 0x060130DF RID: 78047 RVA: 0x0075BB0C File Offset: 0x00759D0C
		[ClientCallableProperty(Name = "createLink")]
		public bool CreateLink { get; set; }

		// Token: 0x17005BD2 RID: 23506
		// (get) Token: 0x060130E0 RID: 78048 RVA: 0x0075BB15 File Offset: 0x00759D15
		// (set) Token: 0x060130E1 RID: 78049 RVA: 0x0075BB1D File Offset: 0x00759D1D
		[ClientCallableProperty(Name = "emailData")]
		public EmailData EmailData { get; set; }

		// Token: 0x17005BD3 RID: 23507
		// (get) Token: 0x060130E2 RID: 78050 RVA: 0x0075BB26 File Offset: 0x00759D26
		// (set) Token: 0x060130E3 RID: 78051 RVA: 0x0075BB2E File Offset: 0x00759D2E
		[ClientCallableProperty(Name = "expiration")]
		public string Expiration { get; set; }

		// Token: 0x17005BD4 RID: 23508
		// (get) Token: 0x060130E4 RID: 78052 RVA: 0x0075BB37 File Offset: 0x00759D37
		// (set) Token: 0x060130E5 RID: 78053 RVA: 0x0075BB3F File Offset: 0x00759D3F
		[ClientCallableProperty(Name = "settings")]
		public ShareLinkSettings Settings { get; set; }
	}
}
