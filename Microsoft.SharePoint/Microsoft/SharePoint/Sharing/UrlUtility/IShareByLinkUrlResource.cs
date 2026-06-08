using System;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E0D RID: 7693
	internal interface IShareByLinkUrlResource
	{
		// Token: 0x17005B65 RID: 23397
		// (get) Token: 0x06012F61 RID: 77665
		string TenantHostName { get; }

		// Token: 0x17005B66 RID: 23398
		// (get) Token: 0x06012F62 RID: 77666
		bool IsValidUrl { get; }
	}
}
