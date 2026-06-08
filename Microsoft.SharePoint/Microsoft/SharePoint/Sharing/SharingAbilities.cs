using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E31 RID: 7729
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "BAE25567-A77A-4B28-B922-A0B70D1D2211", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class SharingAbilities
	{
		// Token: 0x17005BE8 RID: 23528
		// (get) Token: 0x0601310E RID: 78094 RVA: 0x0075BCC0 File Offset: 0x00759EC0
		// (set) Token: 0x0601310F RID: 78095 RVA: 0x0075BCC8 File Offset: 0x00759EC8
		[ClientCallableProperty(Name = "directSharingAbilities", SetProperty = false)]
		internal DirectSharingAbilities DirectSharingAbilities { get; set; }

		// Token: 0x17005BE9 RID: 23529
		// (get) Token: 0x06013110 RID: 78096 RVA: 0x0075BCD1 File Offset: 0x00759ED1
		// (set) Token: 0x06013111 RID: 78097 RVA: 0x0075BCD9 File Offset: 0x00759ED9
		[ClientCallableProperty(Name = "anonymousLinkAbilities", SetProperty = false)]
		internal SharingLinkAbilities AnonymousLinkAbilities { get; set; }

		// Token: 0x17005BEA RID: 23530
		// (get) Token: 0x06013112 RID: 78098 RVA: 0x0075BCE2 File Offset: 0x00759EE2
		// (set) Token: 0x06013113 RID: 78099 RVA: 0x0075BCEA File Offset: 0x00759EEA
		[ClientCallableProperty(Name = "organizationLinkAbilities", SetProperty = false)]
		internal SharingLinkAbilities OrganizationLinkAbilities { get; set; }

		// Token: 0x17005BEB RID: 23531
		// (get) Token: 0x06013114 RID: 78100 RVA: 0x0075BCF3 File Offset: 0x00759EF3
		// (set) Token: 0x06013115 RID: 78101 RVA: 0x0075BCFB File Offset: 0x00759EFB
		[ClientCallableProperty(Name = "peopleSharingLinkAbilities", SetProperty = false)]
		internal SharingLinkAbilities PeopleSharingLinkAbilities { get; set; }
	}
}
