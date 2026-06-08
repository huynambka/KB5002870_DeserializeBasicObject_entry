using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E2C RID: 7724
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "298F5C7C-DCD6-40EA-B0BF-86EE4E92AA26", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class ShareLinkSettings
	{
		// Token: 0x17005BD8 RID: 23512
		// (get) Token: 0x060130EF RID: 78063 RVA: 0x0075BB93 File Offset: 0x00759D93
		// (set) Token: 0x060130F0 RID: 78064 RVA: 0x0075BB9B File Offset: 0x00759D9B
		[ClientCallableProperty(Name = "shareId")]
		public Guid ShareId { get; set; }

		// Token: 0x17005BD9 RID: 23513
		// (get) Token: 0x060130F1 RID: 78065 RVA: 0x0075BBA4 File Offset: 0x00759DA4
		// (set) Token: 0x060130F2 RID: 78066 RVA: 0x0075BBAC File Offset: 0x00759DAC
		[ClientCallableProperty(Name = "linkKind")]
		public SharingLinkKind LinkKind { get; set; }

		// Token: 0x17005BDA RID: 23514
		// (get) Token: 0x060130F3 RID: 78067 RVA: 0x0075BBB5 File Offset: 0x00759DB5
		// (set) Token: 0x060130F4 RID: 78068 RVA: 0x0075BBBD File Offset: 0x00759DBD
		[ClientCallableProperty(Name = "expiration")]
		public string Expiration { get; set; }

		// Token: 0x17005BDB RID: 23515
		// (get) Token: 0x060130F5 RID: 78069 RVA: 0x0075BBC6 File Offset: 0x00759DC6
		// (set) Token: 0x060130F6 RID: 78070 RVA: 0x0075BBCE File Offset: 0x00759DCE
		[ClientCallableProperty(Name = "role")]
		public Role Role { get; set; }

		// Token: 0x17005BDC RID: 23516
		// (get) Token: 0x060130F7 RID: 78071 RVA: 0x0075BBD7 File Offset: 0x00759DD7
		// (set) Token: 0x060130F8 RID: 78072 RVA: 0x0075BBDF File Offset: 0x00759DDF
		[ClientCallableProperty(Name = "allowAnonymousAccess")]
		public bool AllowAnonymousAccess { get; set; }

		// Token: 0x17005BDD RID: 23517
		// (get) Token: 0x060130F9 RID: 78073 RVA: 0x0075BBE8 File Offset: 0x00759DE8
		// (set) Token: 0x060130FA RID: 78074 RVA: 0x0075BBF0 File Offset: 0x00759DF0
		[ClientCallableProperty(Name = "restrictShareMembership")]
		public bool RestrictShareMembership { get; set; }

		// Token: 0x17005BDE RID: 23518
		// (get) Token: 0x060130FB RID: 78075 RVA: 0x0075BBF9 File Offset: 0x00759DF9
		// (set) Token: 0x060130FC RID: 78076 RVA: 0x0075BC01 File Offset: 0x00759E01
		[ClientCallableProperty(Name = "updatePassword")]
		public bool UpdatePassword { get; set; }

		// Token: 0x17005BDF RID: 23519
		// (get) Token: 0x060130FD RID: 78077 RVA: 0x0075BC0A File Offset: 0x00759E0A
		// (set) Token: 0x060130FE RID: 78078 RVA: 0x0075BC12 File Offset: 0x00759E12
		[ClientCallableProperty(Name = "password")]
		public string Password { get; set; }

		// Token: 0x17005BE0 RID: 23520
		// (get) Token: 0x060130FF RID: 78079 RVA: 0x0075BC1B File Offset: 0x00759E1B
		// (set) Token: 0x06013100 RID: 78080 RVA: 0x0075BC23 File Offset: 0x00759E23
		[ClientCallableProperty(Name = "inviteesToRemove")]
		public List<Principal> InviteesToRemove { get; set; }
	}
}
