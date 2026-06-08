using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E37 RID: 7735
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "F66716BA-8B69-477C-8509-BAF98B4F60DE", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class SharingInformationRequest
	{
		// Token: 0x17005BF9 RID: 23545
		// (get) Token: 0x06013136 RID: 78134 RVA: 0x0075BE11 File Offset: 0x0075A011
		// (set) Token: 0x06013137 RID: 78135 RVA: 0x0075BE19 File Offset: 0x0075A019
		[ClientCallableProperty(Name = "maxPrincipalsToReturn")]
		public int MaxPrincipalsToReturn { get; set; }

		// Token: 0x17005BFA RID: 23546
		// (get) Token: 0x06013138 RID: 78136 RVA: 0x0075BE22 File Offset: 0x0075A022
		// (set) Token: 0x06013139 RID: 78137 RVA: 0x0075BE2A File Offset: 0x0075A02A
		[ClientCallableProperty(Name = "clientSupportedFeatures")]
		public string ClientSupportedFeatures { get; set; }
	}
}
