using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E2A RID: 7722
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "E8A89A08-8B8B-4216-8E8A-BA21911CCD85", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class ShareLinkResponse
	{
		// Token: 0x17005BD5 RID: 23509
		// (get) Token: 0x060130E7 RID: 78055 RVA: 0x0075BB50 File Offset: 0x00759D50
		// (set) Token: 0x060130E8 RID: 78056 RVA: 0x0075BB58 File Offset: 0x00759D58
		[ClientCallableProperty(Name = "sharingLinkInfo", SetProperty = false)]
		public SharingLinkInfo SharingLinkInfo { get; set; }
	}
}
