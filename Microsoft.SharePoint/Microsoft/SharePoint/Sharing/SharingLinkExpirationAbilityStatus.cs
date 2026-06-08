using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E35 RID: 7733
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "1F935920-81AE-4BCC-9B37-6AAEA648F3FD", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class SharingLinkExpirationAbilityStatus : SharingAbilityStatus
	{
		// Token: 0x17005BF8 RID: 23544
		// (get) Token: 0x06013132 RID: 78130 RVA: 0x0075BDF0 File Offset: 0x00759FF0
		// (set) Token: 0x06013133 RID: 78131 RVA: 0x0075BDF8 File Offset: 0x00759FF8
		[ClientCallableProperty(Name = "defaultExpirationInDays", SetProperty = false)]
		internal int DefaultExpirationInDays { get; set; }
	}
}
